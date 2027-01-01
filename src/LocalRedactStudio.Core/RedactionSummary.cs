using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using LocalRedactStudio.Core.Files;
using LocalRedactStudio.Core.Images;
using LocalRedactStudio.Core.Text;

namespace LocalRedactStudio.Core;

/// <summary>
/// What may be told about a redacted copy: kinds, counts and the results of checks. The members are the whole list of
/// what a summary can hold. File names, values, search terms, positions, sizes and hashes have no place here, and every
/// string is a constant of the application. The format is described in docs/redaction-summary.md.
/// </summary>
public sealed record RedactionSummary
{
    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private RedactionSummary()
    {
    }

    public string Format { get; } = "redaction-summary";

    public int Version { get; } = 1;

    public SummaryTool Tool { get; } = new();

    /// <summary>The day on which the copy was saved.</summary>
    public required DateOnly ProcessedOn { get; init; }

    public required SummaryFile File { get; init; }

    public SummaryReview Review { get; private init; } = new(Confirmed: false);

    public required SummaryRedactions Redactions { get; init; }

    public required SummaryOutput Output { get; init; }

    public string Notice { get; } = "This summary does not prove that all sensitive information was found or removed.";

    /// <summary>An export exists only after <see cref="ImageExporter"/> has checked it.</summary>
    public static RedactionSummary ForImage(ExportedImage copy, FileKind format, DateOnly savedOn) => new()
    {
        ProcessedOn = savedOn,
        File = new SummaryFile(format == FileKind.Jpeg ? "jpeg" : "png"),
        Redactions = new SummaryRedactions(copy.CoveredAreas.Count, copy.CoveredAreas.Count, 0, []),
        Output = new SummaryOutput(Verified: true) { MetadataRemoved = true },
    };

    /// <summary>An export exists only after <see cref="TextRedactor.Export"/> has checked it.</summary>
    /// <param name="rejected">The proposals that the person did not accept.</param>
    public static RedactionSummary ForText(ExportedText copy, IReadOnlyCollection<TextFinding> rejected, int unfinishedSearches, DateOnly savedOn)
    {
        var replaced = copy.Content.Redactions;
        var rules = DetectionRules.All.Select(r => r.Id).Append(TextFinding.RepeatRule)
            .Select(id => new SummaryRule(id, replaced.Count(f => IsFrom(f, id)), rejected.Count(f => IsFrom(f, id))))
            .Where(r => r.Accepted + r.Rejected > 0);
        return new RedactionSummary
        {
            ProcessedOn = savedOn,
            File = new SummaryFile("text"),
            Redactions = new SummaryRedactions(
                replaced.Count,
                replaced.Count(f => f.HasManualMark),
                replaced.Count(f => IsFrom(f, TextFinding.CustomRule)),
                [.. rules]),
            Output = new SummaryOutput(Verified: true) { RemainingValues = copy.Content.RemainingValues, TimedOutSearches = unfinishedSearches },
        };
    }

    /// <summary>To be called only when the person has said that they went through the saved copy.</summary>
    public RedactionSummary Confirm() => this with { Review = new SummaryReview(Confirmed: true) };

    public string ToJson() =>
        Review.Confirmed ? JsonSerializer.Serialize(this, Json) + "\n" : throw new InvalidOperationException("The copy has not been reviewed.");

    /// <summary>Each place counts once. One that the person marked counts as their mark, whatever else was found there.</summary>
    private static bool IsFrom(TextFinding finding, string rule) => finding.RuleId == rule && !finding.HasManualMark;
}

public sealed record SummaryTool
{
    public string Name { get; } = "Local Redact Studio";

    public string Version { get; } =
        typeof(SummaryTool).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;
}

/// <param name="Type">The type of the redacted copy: png, jpeg or text.</param>
public sealed record SummaryFile(string Type);

public sealed record SummaryReview(bool Confirmed);

/// <param name="Total">Replaced places: the sum of the others.</param>
/// <param name="Manual">Areas of an image, and places in a text that hold a mark made by the person.</param>
/// <param name="Custom">Places found with the person's own search terms. The terms are never included.</param>
public sealed record SummaryRedactions(int Total, int Manual, int Custom, IReadOnlyList<SummaryRule> ByRule);

public sealed record SummaryRule(string Rule, int Accepted, int Rejected);

/// <summary>What does not apply to the type of the file is null and left out.</summary>
public sealed record SummaryOutput(bool Verified)
{
    public bool? MetadataRemoved { get; init; }

    public int? RemainingValues { get; init; }

    public int? TimedOutSearches { get; init; }
}
