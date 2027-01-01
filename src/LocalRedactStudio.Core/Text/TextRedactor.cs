using System.Globalization;
using System.Text;

namespace LocalRedactStudio.Core.Text;

/// <param name="Placeholders">Where the placeholders are in <paramref name="Text"/>.</param>
/// <param name="RemainingValues">
/// How many of the redacted values still appear elsewhere in the text, because the user left them there.
/// </param>
public sealed record RedactedText(string Text, IReadOnlyList<TextRange> Placeholders, int RemainingValues)
{
    /// <summary>What was replaced, as places in the original: one for each placeholder, in the same order.</summary>
    public IReadOnlyList<TextFinding> Redactions { get; init; } = [];

    /// <summary>UTF-8 without a byte order mark, whatever the source was.</summary>
    public byte[] ToBytes() => new UTF8Encoding(false).GetBytes(Text);
}

/// <summary>An encoded export that has passed the check of <see cref="TextRedactor.Export"/>.</summary>
public sealed record ExportedText(byte[] Bytes, RedactedText Content);

/// <summary>Builds a new text from the parts to keep and fixed placeholders. Lengths and values are not hinted at.</summary>
public static class TextRedactor
{
    private const int MinRemainingLength = 4;

    /// <param name="numberValues">
    /// Gives equal values the same number, as in [REDACTED:IP-2], so that a log can still be followed. This
    /// reveals which redacted values are equal.
    /// </param>
    public static RedactedText Apply(string text, IEnumerable<TextFinding> findings, bool numberValues = false)
    {
        var result = new StringBuilder(text.Length);
        var placeholders = new List<TextRange>();
        var redactions = TextDetector.Join(findings.Select(f => f with { Range = WholeCharacters(text, f.Range) }).Where(f => f.Range.Length > 0));
        var values = new HashSet<string>(StringComparer.Ordinal);
        var numbers = new Dictionary<(string Label, string Value), int>();
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var position = 0;
        foreach (var finding in redactions)
        {
            var value = text.Substring(finding.Range.Start, finding.Range.Length);
            values.Add(value);
            result.Append(text, position, finding.Range.Start - position);
            var placeholder = $"[REDACTED:{finding.Label}{(numberValues ? "-" + Number(finding.Label, value).ToString(CultureInfo.InvariantCulture) : "")}]";
            placeholders.Add(new TextRange(result.Length, placeholder.Length));
            result.Append(placeholder);
            position = finding.Range.End;
        }

        result.Append(text, position, text.Length - position);
        var redacted = result.ToString();
        return new RedactedText(redacted, placeholders, CountRemaining(redacted, placeholders, values)) { Redactions = redactions };

        int Number(string label, string value)
        {
            if (!numbers.TryGetValue((label, value), out var number))
            {
                number = counts.GetValueOrDefault(label) + 1;
                counts[label] = number;
                numbers.Add((label, value), number);
            }

            return number;
        }
    }

    /// <summary>Encodes the redacted text and reads the finished bytes back. Nothing is returned unless they pass.</summary>
    /// <param name="accepted">What the user wants to have redacted in <paramref name="original"/>.</param>
    public static ExportedText Export(string original, IEnumerable<TextFinding> accepted, RedactedText redacted)
    {
        var bytes = redacted.ToBytes();
        Verify(original, accepted, redacted, bytes);
        return new ExportedText(bytes, redacted);
    }

    /// <summary>
    /// Goes through the finished bytes next to the original. In place of every accepted finding there must be a placeholder
    /// and nothing of the original value, everything else must be unchanged, and the whole must be what the user was shown.
    /// This tells nothing about values that were not found or that the user left in the text.
    /// </summary>
    internal static void Verify(string original, IEnumerable<TextFinding> accepted, RedactedText redacted, byte[] bytes)
    {
        string written;
        try
        {
            written = new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(bytes);
        }
        catch (DecoderFallbackException e)
        {
            throw new RedactionException(Messages.FailedTextCheck, e);
        }

        var (source, target) = (0, 0);
        foreach (var (range, _, label) in redacted.Redactions)
        {
            if (range.Start < source || range.End > original.Length)
            {
                throw Failed();
            }

            var kept = original.AsSpan(source, range.Start - source);
            if (!written.AsSpan(target).StartsWith(kept, StringComparison.Ordinal))
            {
                throw Failed();
            }

            target += kept.Length;
            target += PlaceholderLength(written.AsSpan(target), label);
            source = range.End;
        }

        if (!original.AsSpan(source).SequenceEqual(written.AsSpan(target)) || written != redacted.Text)
        {
            throw Failed();
        }

        var index = 0;
        foreach (var range in accepted.Select(f => WholeCharacters(original, f.Range)).Where(r => r.Length > 0).OrderBy(r => r.Start))
        {
            while (index < redacted.Redactions.Count && redacted.Redactions[index].Range.End <= range.Start)
            {
                index++;
            }

            if (index == redacted.Redactions.Count || redacted.Redactions[index].Range.Start > range.Start || redacted.Redactions[index].Range.End < range.End)
            {
                throw Failed();
            }
        }
    }

    /// <summary>The length of "[REDACTED:LABEL]" or "[REDACTED:LABEL-7]" at the start. Anything else fails the check.</summary>
    private static int PlaceholderLength(ReadOnlySpan<char> text, string label)
    {
        var start = $"[REDACTED:{label}";
        var end = text.IndexOf(']');
        if (!text.StartsWith(start, StringComparison.Ordinal) || end < start.Length)
        {
            throw Failed();
        }

        var number = text[start.Length..end];
        if (number.Length > 0 && (number.Length == 1 || number[0] != '-' || number[1..].ContainsAnyExceptInRange('0', '9')))
        {
            throw Failed();
        }

        return end + 1;
    }

    private static RedactionException Failed() => new(Messages.FailedTextCheck);

    /// <summary>Cuts to the text and never splits a character that takes two UTF-16 units.</summary>
    internal static TextRange WholeCharacters(string text, TextRange range)
    {
        var start = Math.Clamp(range.Start, 0, text.Length);
        var end = Math.Clamp(range.End, start, text.Length);
        if (start == end)
        {
            return new TextRange(start, 0);
        }

        if (start > 0 && char.IsLowSurrogate(text[start]) && char.IsHighSurrogate(text[start - 1]))
        {
            start--;
        }

        if (end < text.Length && char.IsHighSurrogate(text[end - 1]) && char.IsLowSurrogate(text[end]))
        {
            end++;
        }

        return new TextRange(start, end - start);
    }

    private static int CountRemaining(string redacted, List<TextRange> placeholders, HashSet<string> values)
    {
        var remaining = new HashSet<string>(StringComparer.Ordinal);
        var index = 0;
        foreach (var range in TextDetector.FindValues(redacted, [.. values.Where(v => v.Length >= MinRemainingLength)]))
        {
            while (index < placeholders.Count && placeholders[index].End <= range.Start)
            {
                index++;
            }

            if (index >= placeholders.Count || !placeholders[index].Overlaps(range))
            {
                remaining.Add(redacted.Substring(range.Start, range.Length));
            }
        }

        return remaining.Count;
    }
}
