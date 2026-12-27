using System.Text;

namespace LocalRedactStudio.Core.Text;

/// <summary>The decoded characters of a text file.</summary>
/// <param name="Note">Something the user should know about how the file was read, or null.</param>
public sealed record LoadedText(string Text, string EncodingName, string? Note)
{
    private static readonly Encoding StrictUtf8 = new UTF8Encoding(false, throwOnInvalidBytes: true);

    public static LoadedText Load(byte[] bytes)
    {
        var (text, name, note) = Decode(bytes);
        if (text.Contains('\0', StringComparison.Ordinal))
        {
            throw new RedactionException(Messages.NotText);
        }

        return new LoadedText(text, name, note);
    }

    private static (string Text, string Name, string? Note) Decode(byte[] bytes)
    {
        if (bytes.AsSpan().StartsWith((ReadOnlySpan<byte>)[0xFF, 0xFE]))
        {
            return (DecodeUtf16(bytes, bigEndian: false), "UTF-16 LE", null);
        }

        if (bytes.AsSpan().StartsWith((ReadOnlySpan<byte>)[0xFE, 0xFF]))
        {
            return (DecodeUtf16(bytes, bigEndian: true), "UTF-16 BE", null);
        }

        var body = bytes.AsSpan().StartsWith((ReadOnlySpan<byte>)[0xEF, 0xBB, 0xBF]) ? bytes.AsSpan(3) : bytes;
        try
        {
            return (StrictUtf8.GetString(body), "UTF-8", null);
        }
        catch (DecoderFallbackException)
        {
            // Older Windows logs. Every byte maps to one character, so nothing is lost or hidden.
            var windows1252 = CodePagesEncodingProvider.Instance.GetEncoding(1252)!;
            return (windows1252.GetString(body), "Windows-1252", Messages.ReadAsWindows1252);
        }
    }

    private static string DecodeUtf16(byte[] bytes, bool bigEndian)
    {
        try
        {
            return new UnicodeEncoding(bigEndian, byteOrderMark: false, throwOnInvalidBytes: true).GetString(bytes, 2, bytes.Length - 2);
        }
        catch (DecoderFallbackException e)
        {
            throw new RedactionException(Messages.DamagedUtf16, e);
        }
    }
}
