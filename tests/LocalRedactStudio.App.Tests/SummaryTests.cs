using System.Text;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LocalRedactStudio.App.Localisation;
using LocalRedactStudio.App.ViewModels;
using LocalRedactStudio.App.Views;
using LocalRedactStudio.Core.Files;
using LocalRedactStudio.Core.Images;
using LocalRedactStudio.Core.Text;
using LocalRedactStudio.Tests;
using PixelRect = LocalRedactStudio.Core.Images.PixelRect;

namespace LocalRedactStudio.App.Tests;

[Collection("one window at a time")]
public sealed class SummaryTests : IDisposable
{
    private readonly TemporaryFolder _folder = new();
    private readonly FakeDialogs _dialogs = new();
    private readonly MainWindowViewModel _vm;
    private readonly MainWindow _window;

    public SummaryTests()
    {
        Localiser.Current.Language = Language.English;
        _vm = new MainWindowViewModel(_dialogs);
        _window = new MainWindow { DataContext = _vm, Width = 1280, Height = 820 };
        _window.Show();
    }

    private bool PanelIsShown => Find<Border>("SummaryPanel").IsVisible;

    private bool CanSave => Find<Button>("SaveSummaryButton").IsEffectivelyEnabled;

    public void Dispose()
    {
        _window.Close();
        Localiser.Current.Language = Language.English;
        _folder.Dispose();
    }

    [AvaloniaFact]
    public async Task ASummaryOfATextIsSavedOnlyAfterTheReview()
    {
        var text = await OpenText("app.log", "ada@example.com 192.0.2.17\npassword=hunter22\nhunter22 Ada\n");
        Assert.False(PanelIsShown);
        Assert.False(_vm.SaveSummaryCommand.CanExecute(null));

        text.Findings[1].IsAccepted = false;
        text.AddManual([new TextRange(text.Text.IndexOf("Ada", StringComparison.Ordinal), 3)]);
        await SaveCopy("copy.log");
        Assert.True(PanelIsShown);
        Assert.False(CanSave);
        // Nothing is written by itself.
        Assert.Equal(["app.log", "copy.log"], FileNames());

        Find<CheckBox>("ReviewedBox").IsChecked = true;
        Pump();
        Assert.True(CanSave);
        Assert.Equal(["app.log", "copy.log"], FileNames());

        using var summary = await SaveSummary();
        Assert.Equal("redaction-summary.json", _dialogs.SuggestedName);
        Assert.StartsWith("Saved summary.json.", _vm.StatusText, StringComparison.Ordinal);
        var root = summary.RootElement;
        Assert.Equal("text", root.GetProperty("file").GetProperty("type").GetString());
        Assert.True(root.GetProperty("review").GetProperty("confirmed").GetBoolean());
        Assert.InRange(DateTime.Today - root.GetProperty("processedOn").GetDateTime(), TimeSpan.Zero, TimeSpan.FromDays(1));
        Assert.Equal(
            """{"total":4,"manual":1,"custom":0,"byRule":[{"rule":"named-secret","accepted":1,"rejected":0},{"rule":"email","accepted":1,"rejected":0},{"rule":"ipv4","accepted":0,"rejected":1},{"rule":"repeat","accepted":1,"rejected":0}]}""",
            JsonSerializer.Serialize(root.GetProperty("redactions")));
        Assert.Equal("""{"verified":true,"remainingValues":0,"timedOutSearches":0}""", JsonSerializer.Serialize(root.GetProperty("output")));
    }

    [AvaloniaFact]
    public async Task AnyChangeToATextClearsTheConfirmation()
    {
        var text = await OpenText("app.log", "ada@example.com 192.0.2.17 Ada\n");
        Action[] changes =
        [
            () => text.Findings[0].IsAccepted = false,
            () => text.AcceptAllCommand.Execute(null),
            () => text.RejectAllCommand.Execute(null),
            () => text.AddManual([new TextRange(27, 3)]),
            () => text.NumberValues = true,
            () => text.FindRepeats = false,
            () => text.Rules.First(r => r.Id == "ipv4").IsEnabled = false,
            () =>
            {
                text.NewPattern = "ada";
                text.AddPatternCommand.Execute(null);
            },
            () => text.RemovePatternCommand.Execute(text.CustomPatterns[0]),
        ];
        foreach (var change in changes)
        {
            await SaveCopyAndReview("copy.log");
            change();
            await text.WhenIdleAsync();
            AssertNothingIsConfirmed();
        }

        // Another copy has to be gone through again, also when nothing changed.
        await SaveCopyAndReview("copy.log");
        await SaveCopy("copy.log");
        Assert.True(PanelIsShown);
        Assert.False(_vm.Document!.IsReviewed);
        Assert.False(CanSave);

        // Looking at the result and changing the language change nothing in the copy.
        Find<CheckBox>("ReviewedBox").IsChecked = true;
        text.ShowResult = true;
        _vm.LanguageIndex = 1;
        Pump();
        Assert.True(CanSave);
        Assert.Equal("Olen käynyt läpi koko tallennetun kopion", Find<CheckBox>("ReviewedBox").Content);

        await OpenText("other.log", "x");
        AssertNothingIsConfirmed();
    }

    [AvaloniaFact]
    public async Task AnyChangeToAnImageClearsTheConfirmation()
    {
        var image = await OpenImage("shot.png");
        image.Add(new PixelRect(5, 6, 20, 10));
        Action[] changes =
        [
            () => image.Add(new PixelRect(40, 6, 20, 10)),
            () => image.X = 41,
            () => image.UndoCommand.Execute(null),
            () => image.RedoCommand.Execute(null),
            () => image.Fill = FillColour.Grey,
            () => image.FormatIndex = 1,
            () => image.JpegQuality = 80,
            () =>
            {
                image.SelectedIndex = 1;
                image.DeleteCommand.Execute(null);
            },
            () => image.DeleteAllCommand.Execute(null),
        ];
        foreach (var change in changes)
        {
            await SaveCopyAndReview("copy");
            change();
            AssertNothingIsConfirmed();
        }

        image.Add(new PixelRect(5, 6, 20, 10));
        await SaveCopyAndReview("copy");
        image.SelectedIndex = -1;
        Pump();
        Assert.True(CanSave);

        // The type is that of the copy.
        using var summary = await SaveSummary();
        Assert.Equal("jpeg", summary.RootElement.GetProperty("file").GetProperty("type").GetString());
    }

    [AvaloniaFact]
    public async Task AChangeWhileTheCopyIsWrittenIsNoticed()
    {
        var text = await OpenText("app.log", string.Concat(Enumerable.Repeat("ada@example.com 192.0.2.17 Ada\n", 20_000)));
        _dialogs.Target = _folder["copy.log"];
        var saving = _vm.ExportCommand.ExecuteAsync(null);
        text.NumberValues = true;
        await saving;
        await text.WhenIdleAsync();
        // Whichever came first, a confirmation is only possible if the copy has the change.
        var written = await File.ReadAllTextAsync(_folder["copy.log"], TestContext.Current.CancellationToken);
        Assert.Equal(written == text.Result.Text, text.HasSavedCopy);

        await SaveCopyAndReview("copy.log");
        _dialogs.Target = _folder["app.log"];
        await _vm.SaveSummaryCommand.ExecuteAsync(null);
        Assert.True(_vm.StatusIsError);
        Assert.Contains("never overwritten", _vm.StatusText, StringComparison.Ordinal);
    }

    /// <summary>Distinctive words in everything that could leak: none of them may be in the summary.</summary>
    [AvaloniaFact]
    public async Task NothingOfTheSourceIsInTheSummary()
    {
        var text = await OpenText(
            "MARKERNAME.log",
            "markermail@example.com 040 7654321 010190-900P password=MARKERSECRET1 MARKERSECRET1 MARKERTERM MARKERMANUAL MARKERKEPT 192.0.2.17\n");
        text.NewPattern = "MARKERTERM";
        text.AddPatternCommand.Execute(null);
        text.AddManual([new TextRange(text.Text.IndexOf("MARKERMANUAL", StringComparison.Ordinal), 12)]);
        await text.WhenIdleAsync();
        Assert.Equal(8, text.Findings.Count);
        text.Findings[^1].IsAccepted = false;
        var summary = await ReviewedSummaryText("MARKERCOPY.log");
        string[] markers =
        [
            "marker", "example.com", "7654321", "040", "010190", "900P", "192.0", "[REDACTED", "hash", "sha", "path", "pattern",
            "log", Path.GetFileName(_folder.FullName),
        ];
        AssertHasNone(summary, markers);
        foreach (var finding in text.Findings)
        {
            Assert.DoesNotContain(finding.Value, summary, StringComparison.OrdinalIgnoreCase);
        }

        using var noise = Pictures.Noise(311, 173);
        var png = Pictures.WithPngChunk(Pictures.Encode(noise, FileKind.Png), "tEXt", "Author\0MARKERMETA"u8.ToArray());
        await File.WriteAllBytesAsync(_folder["MARKERNAME.png"], [.. png, .. Encoding.ASCII.GetBytes("MARKERTAIL")], TestContext.Current.CancellationToken);
        await _vm.OpenAsync(_folder["MARKERNAME.png"]);
        Assert.True(_vm.Image!.HasRemoved);
        _vm.Image.Add(new PixelRect(43, 57, 61, 79));
        AssertHasNone(
            await ReviewedSummaryText("MARKERCOPY.png"),
            [.. markers.Where(m => m != "040"), "author", "311", "173", "43", "57", "61", "79", "width", "black"]);

        static void AssertHasNone(string summary, IEnumerable<string> markers)
        {
            foreach (var marker in markers)
            {
                Assert.DoesNotContain(marker, summary, StringComparison.OrdinalIgnoreCase);
            }
        }
    }

    private static void Pump() => Dispatcher.UIThread.RunJobs();

    private T Find<T>(string name) where T : Control => _window.GetVisualDescendants().OfType<T>().First(c => c.Name == name);

    private string[] FileNames() => [.. Directory.GetFiles(_folder.FullName).Select(f => Path.GetFileName(f)).Order(StringComparer.Ordinal)];

    private async Task<TextDocumentViewModel> OpenText(string name, string content)
    {
        await File.WriteAllTextAsync(_folder[name], content, TestContext.Current.CancellationToken);
        await _vm.OpenAsync(_folder[name]);
        Pump();
        return _vm.Text!;
    }

    private async Task<ImageDocumentViewModel> OpenImage(string name)
    {
        using var noise = Pictures.Noise(80, 40);
        await File.WriteAllBytesAsync(_folder[name], Pictures.Encode(noise, FileKind.Png), TestContext.Current.CancellationToken);
        await _vm.OpenAsync(_folder[name]);
        Pump();
        return _vm.Image!;
    }

    private async Task SaveCopy(string name)
    {
        _dialogs.Target = _folder[name];
        await _vm.ExportCommand.ExecuteAsync(null);
        Assert.False(_vm.StatusIsError, _vm.StatusText);
        Pump();
    }

    private async Task SaveCopyAndReview(string name)
    {
        await SaveCopy(name);
        Find<CheckBox>("ReviewedBox").IsChecked = true;
        Pump();
        Assert.True(CanSave);
    }

    private async Task<JsonDocument> SaveSummary()
    {
        _dialogs.Target = _folder["summary.json"];
        await _vm.SaveSummaryCommand.ExecuteAsync(null);
        Assert.False(_vm.StatusIsError, _vm.StatusText);
        return JsonDocument.Parse(await File.ReadAllTextAsync(_folder["summary.json"], TestContext.Current.CancellationToken));
    }

    private async Task<string> ReviewedSummaryText(string copyName)
    {
        await SaveCopyAndReview(copyName);
        using var summary = await SaveSummary();
        return await File.ReadAllTextAsync(_folder["summary.json"], TestContext.Current.CancellationToken);
    }

    private void AssertNothingIsConfirmed()
    {
        Pump();
        Assert.False(PanelIsShown);
        Assert.False(_vm.Document!.IsReviewed);
        Assert.Null(_vm.Document.ReviewedSummary);
        Assert.False(_vm.SaveSummaryCommand.CanExecute(null));
    }
}
