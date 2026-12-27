using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace LocalRedactStudio.Core.Text;

/// <summary>A pattern the user added, for example a customer name or an internal host name format.</summary>
public sealed record CustomPattern(string Pattern, bool IsRegex, bool MatchCase = false)
{
    /// <summary>Compiles the pattern, or explains in words why it cannot be used.</summary>
    internal Regex Compile()
    {
        if (string.IsNullOrWhiteSpace(Pattern))
        {
            throw new RedactionException(Messages.PatternIsEmpty);
        }

        if (Pattern.Length > Limits.MaxPatternLength)
        {
            throw new RedactionException(new Message(Messages.PatternIsTooLong, Limits.MaxPatternLength));
        }

        try
        {
            return DetectionRules.Create(IsRegex ? Pattern : Regex.Escape(Pattern), MatchCase ? RegexOptions.None : RegexOptions.IgnoreCase);
        }
        catch (NotSupportedException e)
        {
            throw new RedactionException(Messages.PatternIsNotAvailable, e);
        }
        catch (ArgumentException e)
        {
            throw new RedactionException(Messages.PatternIsInvalid, e);
        }
    }

    public void Validate() => Compile();
}

/// <summary>What to look for. Saved to a file only when the user asks for it.</summary>
public sealed record DetectionSettings
{
    public const int CurrentVersion = 1;

    private const int MaxFileLength = 1024 * 1024;

    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    public int Version { get; init; } = CurrentVersion;

    /// <summary>Ids of built-in rules that are switched off. New rules in later versions are therefore on.</summary>
    public IReadOnlyList<string> DisabledRules { get; init; } = [];

    public IReadOnlyList<CustomPattern> CustomPatterns { get; init; } = [];

    /// <summary>Also propose other places where a detected secret appears without a recognisable name.</summary>
    public bool FindRepeats { get; init; } = true;

    public string ToJson() => JsonSerializer.Serialize(this, Json) + "\n";

    public static DetectionSettings FromJson(string json)
    {
        if (json.Length > MaxFileLength)
        {
            throw Invalid();
        }

        try
        {
            var settings = JsonSerializer.Deserialize<DetectionSettings>(json, Json) ?? throw Invalid();
            if (settings.Version != CurrentVersion)
            {
                throw new RedactionException(new Message(Messages.SettingsVersion, settings.Version, CurrentVersion));
            }

            if (settings.DisabledRules is null || settings.CustomPatterns is null
                || settings.DisabledRules.Any(r => r is null) || settings.CustomPatterns.Any(p => p?.Pattern is null))
            {
                throw Invalid();
            }

            if (settings.CustomPatterns.Count > Limits.MaxCustomPatterns)
            {
                throw new RedactionException(new Message(Messages.TooManyPatterns, Limits.MaxCustomPatterns));
            }

            foreach (var pattern in settings.CustomPatterns)
            {
                pattern.Validate();
            }

            return settings;
        }
        catch (JsonException e)
        {
            throw new RedactionException(Messages.SettingsAreInvalid, e);
        }
    }

    private static RedactionException Invalid() => new(Messages.SettingsAreInvalid);
}
