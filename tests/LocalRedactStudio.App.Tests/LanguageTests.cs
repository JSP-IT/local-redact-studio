using System.Reflection;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LocalRedactStudio.App.Localisation;
using LocalRedactStudio.App.ViewModels;
using LocalRedactStudio.App.Views;
using LocalRedactStudio.Core;
using LocalRedactStudio.Core.Files;
using LocalRedactStudio.Core.Images;
using LocalRedactStudio.Core.Text;
using LocalRedactStudio.Tests;
using PixelRect = LocalRedactStudio.Core.Images.PixelRect;

namespace LocalRedactStudio.App.Tests;

[Collection("one window at a time")]
public sealed partial class LanguageTests : IDisposable
{
    private const string Log = "login ada@example.com\npassword=hunter22\nhunter22 seen\n";

    private readonly TemporaryFolder _folder = new();

    public void Dispose()
    {
        Localiser.Current.Language = Language.English;
        _folder.Dispose();
    }

    [Theory]
    [InlineData("fi_FI.UTF-8", null, null, null, Language.Finnish)]
    [InlineData("en_US.UTF-8", null, null, null, Language.English)]
    [InlineData("fi", null, null, null, Language.Finnish)]
    [InlineData("fil_PH.UTF-8", null, null, null, Language.English)]
    [InlineData("sv_FI.UTF-8", null, null, null, Language.English)]
    [InlineData(null, null, null, null, Language.English)]
    [InlineData("", "", "", "", Language.English)]
    // The more specific variable wins.
    [InlineData("en_US.UTF-8", "fi_FI.UTF-8", null, null, Language.Finnish)]
    [InlineData("fi_FI.UTF-8", "fi_FI.UTF-8", "en_GB.UTF-8", null, Language.English)]
    // LANGUAGE is a list of wishes, and the first one the application knows is used.
    [InlineData("en_US.UTF-8", null, null, "sv:fi:en", Language.Finnish)]
    [InlineData("fi_FI.UTF-8", null, null, "en_GB:fi", Language.English)]
    [InlineData("fi_FI.UTF-8", null, null, "sv", Language.Finnish)]
    [InlineData("C.UTF-8", null, null, "fi", Language.English)]
    public void TheFirstLanguageFollowsTheLocale(string? lang, string? messages, string? all, string? language, Language expected)
    {
        var variables = new Dictionary<string, string?> { ["LANG"] = lang, ["LC_MESSAGES"] = messages, ["LC_ALL"] = all, ["LANGUAGE"] = language };
        Assert.Equal(expected, SystemLanguage.FromEnvironment(variables.GetValueOrDefault));
    }

    [Theory]
    [InlineData(0x040B, Language.Finnish)]
    [InlineData(0x0409, Language.English)]
    [InlineData(0x081D, Language.English)] // Swedish in Finland
    [InlineData(0x0464, Language.English)] // Filipino
    public void TheFirstLanguageFollowsWindows(int languageId, Language expected) =>
        Assert.Equal(expected, SystemLanguage.FromWindows((ushort)languageId));

    [Fact]
    public void EveryTextExistsInBothLanguages()
    {
        foreach (var property in typeof(Texts).GetProperties().Where(p => p.PropertyType == typeof(string)))
        {
            var english = (string?)property.GetValue(Texts.English);
            var finnish = (string?)property.GetValue(Texts.Finnish);
            Assert.False(string.IsNullOrWhiteSpace(english), property.Name);
            Assert.False(string.IsNullOrWhiteSpace(finnish), property.Name);
            Assert.False(english == finnish, $"{property.Name} is the same in both languages");
            // The spaces that join a text to a number, and "…" on what opens a dialog.
            Assert.Equal((english![0] == ' ', english[^1] == ' ', english[^1] == '…'), (finnish![0] == ' ', finnish[^1] == ' ', finnish[^1] == '…'));
        }
    }

    [Fact]
    public void EveryMessageOfTheLibraryExistsInBothLanguages()
    {
        var english = typeof(Messages).GetFields(BindingFlags.Public | BindingFlags.Static).Select(f => (string)f.GetRawConstantValue()!)
            .Concat(DetectionRules.All.SelectMany(r => (string[])[r.Name, r.Description]))
            .ToList();
        Assert.Empty(english.Except(CoreTexts.Finnish.Keys));
        Assert.Empty(CoreTexts.Finnish.Keys.Except(english));
        foreach (var text in english)
        {
            Assert.NotEqual(text, CoreTexts.Finnish[text]);
            Assert.Equal(Placeholders(text), Placeholders(CoreTexts.Finnish[text]));
        }

        static IEnumerable<string> Placeholders(string text) => Placeholder().Matches(text).Select(m => m.Value).Order(StringComparer.Ordinal);
    }

    [Fact]
    public void NumbersAndPluralsAreWrittenAsFinnish()
    {
        var texts = Texts.Finnish;
        Assert.Equal("12\u00A0345 riviä", texts.Lines(12_345));
        Assert.Equal("1 rivi", texts.Lines(1));
        Assert.Equal("a.log on tallennettu. Yksi kohta peitettiin. Lue tiedosto läpi, ennen kuin jaat sen: automaattinen haku ei löydä kaikkea.", texts.SavedText("a.log", 1, ""));
        Assert.Contains("2 aluetta", texts.SavedImage("a.png", 2), StringComparison.Ordinal);
        Assert.Equal(
            "Haku ”Sähköpostiosoitteet” kesti liian kauan ja jäi kesken. Sen tulokset puuttuvat.",
            texts.Say(new Message(Messages.RuleTimedOut, new Message("Email addresses"))));
        Assert.Contains("500\u00A0000", texts.Say(new Message(Messages.SearchStopped, 500_000)), StringComparison.Ordinal);
    }

    [AvaloniaFact]
    public async Task TheLanguageChangesAndTheOpenTextStays()
    {
        var (window, vm) = Open();
        await File.WriteAllTextAsync(_folder["app.log"], Log, TestContext.Current.CancellationToken);
        await vm.OpenAsync(_folder["app.log"]);
        var text = vm.Text!;
        text.Findings[2].IsAccepted = false;
        text.NewPattern = "seen";
        text.AddPatternCommand.Execute(null);
        text.NewPatternIsRegex = true;
        text.NewPattern = "(";
        text.AddPatternCommand.Execute(null);
        await text.WhenIdleAsync();
        var (findings, result) = (text.Findings, text.Result);
        Pump();
        Assert.Equal("3 of 4 will be redacted", Find<TextBlock>(window, "Summary").Text);

        Find<ComboBox>(window, "LanguageBox").SelectedIndex = 1;
        Pump();
        Assert.Equal(Language.Finnish, Localiser.Current.Language);
        Assert.Same(text, vm.Document);
        Assert.Same(findings, text.Findings);
        Assert.Same(result, text.Result);
        Assert.Equal([true, true, false, true], findings.Select(f => f.IsAccepted));
        Assert.Equal("(", text.NewPattern);
        Assert.Single(text.CustomPatterns);
        Assert.Equal("Ehdotuksista peitetään 3 / 4", Find<TextBlock>(window, "Summary").Text);
        Assert.Equal("Yksi peitetty arvo näkyy vielä muualla tekstissä.", Find<TextBlock>(window, "RemainingLine").Text);
        Assert.Equal("Tiedosto on avattu. Alkuperäistä vain luetaan, sitä ei muuteta koskaan.", Find<TextBlock>(window, "StatusLine").Text);
        Assert.Equal("Oma hakuehto ei ole kelvollinen säännöllinen lauseke.", text.PatternError);
        Assert.Equal(["Sähköpostiosoitteet", "Salasanat ja muut salaiset asetukset", "Toistuva arvo", "Oma hakuehto"], findings.Select(f => f.Source));
        AssertNoEnglish(window);
        Find<TabControl>(window, "Tabs").SelectedIndex = 1;
        Pump();
        AssertNoEnglish(window);

        // A redacted copy does not depend on the language.
        Assert.Contains("[REDACTED:EMAIL]", text.Result.Text, StringComparison.Ordinal);
        Assert.Equal("app-redacted.log", text.SuggestedName);

        Find<ComboBox>(window, "LanguageBox").SelectedIndex = 0;
        Pump();
        Assert.Equal("Email addresses", text.Rules.First(r => r.Id == "email").Name);
        Assert.Equal("Opened. The original file is only read, never changed.", Find<TextBlock>(window, "StatusLine").Text);
        window.Close();
    }

    [AvaloniaFact]
    public async Task TheLanguageChangesAndTheOpenImageStays()
    {
        var (window, vm) = Open();
        using var noise = Pictures.Noise(80, 40);
        await File.WriteAllBytesAsync(_folder["shot.png"], [.. Pictures.Encode(noise, FileKind.Png), 1, 2, 3], TestContext.Current.CancellationToken);
        await vm.OpenAsync(_folder["shot.png"]);
        var image = vm.Image!;
        image.Add(new PixelRect(5, 6, 20, 10));
        image.Fill = FillColour.Grey;
        image.FormatIndex = 1;
        Pump();
        Assert.Contains("Grey", VisibleTexts(window));

        Find<ComboBox>(window, "LanguageBox").SelectedIndex = 1;
        Pump();
        Assert.Same(image, vm.Document);
        Assert.Equal(new PixelRect(5, 6, 20, 10), Assert.Single(image.Rectangles));
        Assert.Equal((0, FillColour.Grey, 1), (image.SelectedIndex, image.Fill, image.FormatIndex));
        Assert.Contains("Harmaa", VisibleTexts(window));
        Assert.Contains("JPEG (pienempi)", VisibleTexts(window));
        Assert.Contains("• Kuvan lopun jälkeiset tiedot (voi sisältää kuvan aiemman version)", VisibleTexts(window));
        Assert.Equal("80 × 40 kuvapistettä, PNG", image.Details);
        AssertNoEnglish(window);
        image.UndoCommand.Execute(null);
        Assert.Empty(image.Rectangles);
        window.Close();
    }

    [AvaloniaFact]
    public async Task ProblemsAndAvaloniasOwnMenusFollowTheLanguage()
    {
        var (window, vm) = Open();
        AssertNoFinnish(window);
        Localiser.Current.Language = Language.Finnish;
        await vm.OpenAsync(_folder["missing.png"]);
        Pump();
        Assert.True(vm.StatusIsError);
        Assert.Equal("Tiedostoa ei ole.", Find<TextBlock>(window, "StatusLine").Text);
        AssertNoEnglish(window);
        foreach (var (key, finnish) in Texts.Finnish.Controls)
        {
            Assert.Equal(finnish, Application.Current!.FindResource(key));
        }

        vm.LanguageIndex = 0;
        Assert.Equal("The file does not exist.", vm.StatusText);
        foreach (var (key, finnish) in Texts.Finnish.Controls)
        {
            // Avalonia still has the text under this name, in English.
            var english = Assert.IsType<string>(Application.Current!.FindResource(key));
            Assert.True(english != finnish || finnish == "OK", key);
        }

        window.Close();
    }

    private static (MainWindow Window, MainWindowViewModel Vm) Open()
    {
        Localiser.Current.Language = Language.English;
        var vm = new MainWindowViewModel(new FakeDialogs());
        var window = new MainWindow { DataContext = vm, Width = 1280, Height = 820 };
        window.Show();
        Pump();
        return (window, vm);
    }

    private static void Pump() => Dispatcher.UIThread.RunJobs();

    private static T Find<T>(Window window, string name) where T : Control =>
        window.GetVisualDescendants().OfType<T>().First(c => c.Name == name);

    private static List<string> VisibleTexts(Window window) =>
        [.. window.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible).Select(t => t.Text ?? "").Where(t => t.Length > 0)];

    private static void AssertNoEnglish(Window window) => Assert.Empty(VisibleTexts(window).Intersect(All(Texts.English)));

    private static void AssertNoFinnish(Window window) => Assert.Empty(VisibleTexts(window).Intersect(All(Texts.Finnish)));

    private static IEnumerable<string> All(Texts texts) =>
        typeof(Texts).GetProperties().Where(p => p.PropertyType == typeof(string)).Select(p => (string)p.GetValue(texts)!)
            .Concat(DetectionRules.All.Select(r => texts.Say(r.Name)));

    [GeneratedRegex(@"\{[^}]*\}")]
    private static partial Regex Placeholder();
}
