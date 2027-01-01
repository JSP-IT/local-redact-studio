using System.Globalization;
using System.Text.RegularExpressions;

namespace LocalRedactStudio.Core.Text;

/// <summary>Telephone numbers and Finnish personal identity codes.</summary>
public static partial class DetectionRules
{
    private const string Hyphens = @"\-\u2010-\u2013\u2212";

    /// <summary>Between the groups of a telephone number. Dots are left out: they belong to dates, versions and addresses.</summary>
    private const string Gap = "[ \u202F" + Hyphens + "]";

    /// <summary>The usual ways to group the 6 to 8 digits after the prefix of a mobile number.</summary>
    private const string MobileGroups =
        $"[0-9]{{2}}{Gap}[0-9]{{2}}{Gap}[0-9]{{2}}{Gap}[0-9]{{2}}"
        + $"|[0-9]{{2}}{Gap}[0-9]{{2}}{Gap}[0-9]{{2,3}}"
        + $"|[0-9]{{2}}{Gap}[0-9]{{3}}{Gap}[0-9]{{2}}"
        + $"|[0-9]{{2}}{Gap}[0-9]{{5}}"
        + $"|[0-9]{{3}}{Gap}[0-9]{{2}}{Gap}[0-9]{{2}}|[0-9]{{3,4}}{Gap}[0-9]{{3,5}}|[0-9]{{6,7}}";

    /// <summary>At least three digits first, so that "05 12 2026" stays a date, and no zero at the start.</summary>
    private const string LandlineGroups =
        $"[1-9][0-9]{{2}}{Gap}[0-9]{{2}}{Gap}[0-9]{{2}}|[1-9][0-9]{{2,3}}{Gap}[0-9]{{3,5}}|[1-9][0-9]{{5,6}}";

    private const string MobilePrefix = "0400|0457|0500|04[0-9]|050";

    private const string LandlinePrefix = "0[235689]|01[3-9]|010[0-9]?|02[09][0-9]?|030|07[135]|0[678]00";

    private static readonly Regex IdentityCode = Create(
        $@"\b[0-9]{{6}}[+{Hyphens}YXWVUyxwvuA-Fa-f][0-9]{{3}}[0-9A-FHJ-NPR-Ya-fhj-npr-y]\b");

    private static readonly Regex NationalPhone = Create(
        @"\b(?:(?:04[0-9]|050)[0-9]{6,7}|0457[0-9]{7}"
        + $"|(?:{MobilePrefix}){Gap}(?:{MobileGroups})"
        + $"|(?:{LandlinePrefix}){Gap}(?:{LandlineGroups})"
        + $@"|0[678]00{Gap}[0-9]{{5}})\b"
        + $@"|\((?:(?:{MobilePrefix})\){Gap}?(?:{MobileGroups})|(?:{LandlinePrefix})\){Gap}?(?:{LandlineGroups}))\b");

    /// <summary>A Finnish number first. Anything else after + is taken if it has the length of a telephone number.</summary>
    private static readonly Regex InternationalPhone = Create(
        $@"(?:\+|%2[Bb]|\b00)358{Gap}?(?:(?:\(0\)|0){Gap}?)?(?:[1-9][0-9]{{5,10}}|[1-9][0-9]{{0,2}}{Gap}?(?:{MobileGroups}|[0-9]{{5,8}}))\b"
        + $@"|(?:\+|%2[Bb])[1-9](?:[0-9]{{8,14}}|[0-9]{{0,2}}{Gap}(?:\([0-9]{{1,4}}\){Gap}?|[0-9]{{1,4}}{Gap})?(?:[0-9]{{2,5}}{Gap}){{0,3}}[0-9]{{2,8}})\b");

    private static IEnumerable<TextRange> FindIdentityCodes(string text) =>
        Matches(IdentityCode, text).Where(r => IsIdentityCode(text.AsSpan(r.Start, r.Length)));

    private static bool IsIdentityCode(ReadOnlySpan<char> code)
    {
        const string CheckCharacters = "0123456789ABCDEFHJKLMNPRSTUVWXY";
        var century = char.ToUpperInvariant(code[6]) switch
        {
            '+' => 1800,
            >= 'A' and <= 'F' => 2000,
            _ => 1900,
        };
        var (day, month, year) = (Number(code[..2]), Number(code[2..4]), century + Number(code[4..6]));
        if (month is < 1 or > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
        {
            return false;
        }

        var number = (Number(code[..6]) * 1000) + Number(code[7..10]);
        return CheckCharacters[number % CheckCharacters.Length] == char.ToUpperInvariant(code[10]);

        static int Number(ReadOnlySpan<char> digits) => int.Parse(digits, NumberStyles.None, CultureInfo.InvariantCulture);
    }

    private static IEnumerable<TextRange> FindPhones(string text)
    {
        foreach (var range in Matches(InternationalPhone, text))
        {
            // Base64 has + in the middle of letters and digits.
            if (text[range.Start] != '+' || range.Start == 0 || !IsWord(text[range.Start - 1]))
            {
                var length = PhoneLength(text.AsSpan(range.Start, range.Length));
                if (length > 0)
                {
                    yield return range with { Length = length };
                }
            }
        }

        // The next search starts inside the match: in "2027-01-02 040 1234567" the "02" looks like an area code.
        for (var match = NationalPhone.Match(text); match.Success; match = NationalPhone.Match(text, match.Index + 1))
        {
            var range = new TextRange(match.Index, match.Length);
            if (text.AsSpan(range.Start, range.Length).ContainsAnyInRange('2', '9') && !IsPartOfAnotherNumber(text, range))
            {
                yield return range;
            }
        }
    }

    /// <summary>A number after + has 9 to 15 digits. What follows it after a space may have matched as well.</summary>
    private static int PhoneLength(ReadOnlySpan<char> number)
    {
        var escaped = number[0] == '%' ? 3 : 0; // "%2B" is an encoded +
        int digits;
        while ((digits = CountDigits(number[escaped..])) > 15)
        {
            number = number[..(number.LastIndexOfAnyExceptInRange('0', '9') + 1)];
            number = number[..(number.LastIndexOfAnyInRange('0', '9') + 1)];
        }

        return digits >= 9 ? number.Length : 0;
    }

    private static int CountDigits(ReadOnlySpan<char> text)
    {
        var count = 0;
        foreach (var c in text)
        {
            count += char.IsAsciiDigit(c) ? 1 : 0;
        }

        return count;
    }

    /// <summary>"INV-040 123 4567", "10:05 123 456", "1 050 123 456" and the groups of an IBAN.</summary>
    private static bool IsPartOfAnotherNumber(string text, TextRange range)
    {
        var (before, beforeThat) = (At(range.Start - 1), At(range.Start - 2));
        var (after, afterThat) = (At(range.End), At(range.End + 1));
        if ((IsHyphen(before) && IsWord(beforeThat)) || (before is '.' or ':' or '/' && char.IsAsciiDigit(beforeThat))
            || (IsHyphen(after) && IsWord(afterThat)) || (after is '.' or ':' or '/' && char.IsAsciiDigit(afterThat)))
        {
            return true;
        }

        if (range.Start == 0 || before is not (' ' or '\u202F'))
        {
            return false;
        }

        var start = range.Start - 1;
        while (start > 0 && range.Start - start <= 5 && char.IsAsciiLetterOrDigit(text[start - 1]))
        {
            start--;
        }

        var previous = text.AsSpan(start, range.Start - 1 - start);
        return previous.Length switch
        {
            >= 1 and <= 3 => !previous.ContainsAnyExceptInRange('0', '9') && At(start - 1) is not ('.' or ':' or '/' or '-' or ',') && AllGroupsHave(3),
            4 => char.IsAsciiDigit(previous[3]) && AllGroupsHave(4),
            _ => false,
        };

        char At(int index) => index >= 0 && index < text.Length ? text[index] : ' ';

        bool AllGroupsHave(int length)
        {
            for (var i = 0; i < range.Length; i++)
            {
                if (char.IsAsciiDigit(text[range.Start + i]) != (i % (length + 1) < length))
                {
                    return false;
                }
            }

            return true;
        }
    }

    private static bool IsHyphen(char c) => c is '-' or (>= '\u2010' and <= '\u2013') or '\u2212';

    private static bool IsWord(char c) => char.IsLetterOrDigit(c) || c == '_';
}
