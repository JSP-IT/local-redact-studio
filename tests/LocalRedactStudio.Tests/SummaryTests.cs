using System.Text;
using System.Text.Json;
using LocalRedactStudio.Core;
using LocalRedactStudio.Core.Files;
using LocalRedactStudio.Core.Images;
using LocalRedactStudio.Core.Text;

namespace LocalRedactStudio.Tests;

public class SummaryTests
{
    private static readonly DateOnly Day = new(2027, 1, 1);

    private static string Version => typeof(RedactionSummary).Assembly.GetName().Version!.ToString(3);

    private static DetectionResult Detect(string text, params CustomPattern[] patterns) =>
        TextDetector.Detect(text, new DetectionSettings { CustomPatterns = patterns }, TestContext.Current.CancellationToken);

    private static RedactionSummary Summarise(string text, IEnumerable<TextFinding> accepted, params TextFinding[] rejected)
    {
        TextFinding[] all = [.. accepted];
        return RedactionSummary.ForText(TextRedactor.Export(text, all, TextRedactor.Apply(text, all)), rejected, 0, Day);
    }

    [Fact]
    public void TheSummaryOfATextHasExactlyTheAgreedFormat()
    {
        const string Text = "ada@example.com bo@example.com cy@example.com Acme Oy note password=hunter22 and hunter22 left ada@example.com";
        var found = TextDetector.Join([new TextFinding(new(Text.IndexOf("note", StringComparison.Ordinal), 4), TextFinding.ManualRule, "MANUAL"), .. Detect(Text, new CustomPattern("Acme Oy", false)).Findings]);
        var summary = Summarise(Text, found.Take(found.Count - 1), found[^1]);
        Assert.Equal(
            $$"""
            {
              "format": "redaction-summary",
              "version": 1,
              "tool": {
                "name": "Local Redact Studio",
                "version": "{{Version}}"
              },
              "processedOn": "2027-01-01",
              "file": {
                "type": "text"
              },
              "review": {
                "confirmed": true
              },
              "redactions": {
                "total": 7,
                "manual": 1,
                "custom": 1,
                "byRule": [
                  {
                    "rule": "named-secret",
                    "accepted": 1,
                    "rejected": 0
                  },
                  {
                    "rule": "email",
                    "accepted": 3,
                    "rejected": 1
                  },
                  {
                    "rule": "repeat",
                    "accepted": 1,
                    "rejected": 0
                  }
                ]
              },
              "output": {
                "verified": true,
                "remainingValues": 1,
                "timedOutSearches": 0
              },
              "notice": "This summary does not prove that all sensitive information was found or removed."
            }

            """.ReplaceLineEndings("\n"),
            summary.Confirm().ToJson().ReplaceLineEndings("\n"));
    }

    [Theory]
    [InlineData(FileKind.Png, "png")]
    [InlineData(FileKind.Jpeg, "jpeg")]
    public void TheSummaryOfAnImageHasOnlyWhatAppliesToImages(FileKind format, string type)
    {
        using var noise = Pictures.Noise(64, 48);
        using var image = LoadedImage.Load(Pictures.Encode(noise, FileKind.Png), FileKind.Png);
        var copy = ImageExporter.Export(image, [new PixelRect(7, 11, 13, 17), new PixelRect(31, 5, 9, 9)], new ImageExportOptions(format));
        using var json = JsonDocument.Parse(RedactionSummary.ForImage(copy, format, Day).Confirm().ToJson());
        var root = json.RootElement;
        Assert.Equal(type, root.GetProperty("file").GetProperty("type").GetString());
        Assert.Equal("""{"total":2,"manual":2,"custom":0,"byRule":[]}""", Compact(root.GetProperty("redactions")));
        Assert.Equal("""{"verified":true,"metadataRemoved":true}""", Compact(root.GetProperty("output")));

        static string Compact(JsonElement element) => JsonSerializer.Serialize(element);
    }

    [Fact]
    public void ACopyThatNobodyReviewedHasNoSummary()
    {
        var summary = Summarise("abc", []);
        Assert.Throws<InvalidOperationException>(summary.ToJson);
        Assert.Contains("\"confirmed\": true", summary.Confirm().ToJson(), StringComparison.Ordinal);
    }

    /// <summary>A mark can be shorter than the proposal it touches, which then gives the joined place its label.</summary>
    [Fact]
    public void AMarkMadeByHandIsCountedAlsoWhenItTouchesAProposal()
    {
        const string Text = "mail ada@example.com now, or call Ada at 192.0.2.17";
        TextFinding[] marks =
        [
            new(new(5, 3), TextFinding.ManualRule, "MANUAL"), // inside the email address
            new(new(Text.IndexOf("Ada at", StringComparison.Ordinal), 17), TextFinding.ManualRule, "MANUAL"), // around the IP address
            new(new(0, 4), TextFinding.ManualRule, "MANUAL"),
            new(new(2, 2), TextFinding.ManualRule, "MANUAL"), // in the one before
        ];
        var found = TextDetector.Join([.. marks, .. Detect(Text).Findings]);
        Assert.Equal(["manual", "email", "manual"], found.Select(f => f.RuleId));

        var redactions = Summarise(Text, found).Redactions;
        Assert.Equal((3, 3, 0), (redactions.Total, redactions.Manual, redactions.Custom));
        Assert.Empty(redactions.ByRule);
    }

    [Fact]
    public void EveryPlaceIsCountedOnce()
    {
        // The search term is a part of the address, so this is one place. The longest finding names it.
        const string Text = "ada@example.com, ada, 🔑";
        var found = Detect(Text, new CustomPattern("ada", false)).Findings;
        var key = Text.IndexOf("🔑", StringComparison.Ordinal);
        // Two marks that each hold half of a character become one place.
        var redactions = Summarise(Text, [.. found, new(new(key, 1), "manual", "MANUAL"), new(new(key + 1, 1), "manual", "MANUAL")]).Redactions;
        Assert.Equal((3, 1, 1), (redactions.Total, redactions.Manual, redactions.Custom));
        Assert.Equal([new SummaryRule("email", 1, 0)], redactions.ByRule);
        Assert.Equal(redactions.Total, redactions.Manual + redactions.Custom + redactions.ByRule.Sum(r => r.Accepted));
    }

    [Fact]
    public void SearchesThatStoppedEarlyAreCounted()
    {
        Assert.Equal(0, Detect("ada@example.com").UnfinishedSearches);
        // More findings than the limit: both patterns stop, and the built-in rules have nothing to find.
        var result = Detect(new string('a', Limits.MaxFindings + 1), new CustomPattern("a", false), new CustomPattern("aa", false));
        Assert.Equal(2, result.UnfinishedSearches);
        Assert.Single(result.Warnings);
    }

    [Fact]
    public void TheFinishedTextIsCheckedAgainstTheOriginal()
    {
        const string Text = "käyttäjä ada@example.com from 192.0.2.17 🔑 end";
        var found = Detect(Text).Findings;
        foreach (var number in (bool[])[false, true])
        {
            var good = TextRedactor.Apply(Text, found, number);
            Assert.Equal(good.Text, Encoding.UTF8.GetString(TextRedactor.Export(Text, found, good).Bytes));
        }

        var redacted = TextRedactor.Apply(Text, found);
        foreach (var wrong in (string[])
            [
                Text, // nothing was replaced
                redacted.Text.Replace("[REDACTED:EMAIL]", "ada@example.com", StringComparison.Ordinal),
                redacted.Text.Replace("[REDACTED:EMAIL]", "[REDACTED:ada@example.com]", StringComparison.Ordinal),
                redacted.Text.Replace("[REDACTED:EMAIL]", "[REDACTED:EMAIL-ada]", StringComparison.Ordinal),
                redacted.Text.Replace("[REDACTED:EMAIL]", "[REDACTED:EMAIL-]", StringComparison.Ordinal),
                redacted.Text.Replace("[REDACTED:EMAIL]", "[REDACTED:EMAIL", StringComparison.Ordinal),
                redacted.Text.Replace("from", "form", StringComparison.Ordinal),
                redacted.Text + "ada@example.com",
                redacted.Text[..^1],
                "",
            ])
        {
            AssertRefused(found, redacted with { Text = wrong });
            AssertRefused(found, redacted, Encoding.UTF8.GetBytes(wrong));
        }

        AssertRefused(found, redacted, [.. redacted.ToBytes(), 0xFF]);
        AssertRefused(found, redacted, Encoding.Unicode.GetBytes(redacted.Text));

        // An accepted finding that the text was built without, completely or in part.
        AssertRefused(found, TextRedactor.Apply(Text, found.Take(1)));
        AssertRefused([.. found, new(new(0, 3), "manual", "MANUAL")], redacted);
        AssertRefused([new(new(found[0].Range.Start, found[0].Range.Length + 1), "manual", "MANUAL")], redacted);

        static void AssertRefused(IEnumerable<TextFinding> accepted, RedactedText content, byte[]? bytes = null) =>
            Assert.Equal(
                Messages.FailedTextCheck,
                Assert.Throws<RedactionException>(() => TextRedactor.Verify(Text, accepted, content, bytes ?? content.ToBytes())).Text.Format);
    }

    /// <summary>A text that has been redacted before can be redacted again.</summary>
    [Fact]
    public void APlaceholderInTheOriginalDoesNotFailTheCheck()
    {
        const string Text = "a [REDACTED:MANUAL] [ b";
        TextFinding[] marks = [new(new(2, 17), "manual", "MANUAL"), new(new(20, 1), "manual", "MANUAL")];
        Assert.Equal("a [REDACTED:MANUAL] [REDACTED:MANUAL] b", Encoding.UTF8.GetString(TextRedactor.Export(Text, marks, TextRedactor.Apply(Text, marks)).Bytes));
    }

    [Fact]
    public void RandomTextsPassTheCheck()
    {
        var random = new Random(5);
        string[] pieces = ["ada@example.com", "192.0.2.1", "password=", "hunter22", "🔑", "ä", "\u200b", "\u001b[1m", "]", "[REDACTED:", "-", "1", " ", "\n", "040 1234567"];
        for (var round = 0; round < 1000; round++)
        {
            var text = string.Concat(Enumerable.Range(0, random.Next(1, 20)).Select(_ => pieces[random.Next(pieces.Length)]));
            TextFinding[] accepted =
            [
                .. Detect(text).Findings.Where(_ => random.Next(3) > 0),
                new(new(random.Next(text.Length), random.Next(4)), TextFinding.ManualRule, "MANUAL"),
            ];
            var copy = TextRedactor.Export(text, accepted, TextRedactor.Apply(text, accepted, random.Next(2) == 0));
            var summary = RedactionSummary.ForText(copy, [], 0, Day).Redactions;
            Assert.Equal(copy.Content.Placeholders.Count, summary.Total);
            Assert.Equal(summary.Total, summary.Manual + summary.Custom + summary.ByRule.Sum(r => r.Accepted));
        }
    }
}
