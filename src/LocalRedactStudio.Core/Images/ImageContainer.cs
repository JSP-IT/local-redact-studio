using System.Buffers.Binary;
using System.Text;
using LocalRedactStudio.Core.Files;

namespace LocalRedactStudio.Core.Images;

/// <summary>One chunk (PNG) or segment (JPEG), or the data after the end of the image.</summary>
/// <param name="Description">What the part is, in words, for parts that are not needed to show the pixels.</param>
public sealed record ContainerPart(string Name, int Offset, int Length, Message? Description)
{
    /// <summary>True when the part is needed to decode the pixels.</summary>
    public bool IsEssential => Description is null;
}

/// <summary>
/// Reads the outer structure of PNG and JPEG files: to tell the user what the original carries besides
/// pixels, and to remove everything but pixels from exports. Parts are allowed by name; unknown ones go.
/// </summary>
public static class ImageContainer
{
    private const int PngSignatureLength = 8;

    public static IReadOnlyList<ContainerPart> Read(ReadOnlySpan<byte> bytes, FileKind kind) => kind switch
    {
        FileKind.Png => ReadPng(bytes),
        FileKind.Jpeg => ReadJpeg(bytes),
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    /// <summary>Copies only the parts needed to decode the pixels.</summary>
    public static byte[] KeepEssential(ReadOnlySpan<byte> bytes, FileKind kind)
    {
        using var output = new MemoryStream(bytes.Length);
        if (kind == FileKind.Png)
        {
            output.Write(bytes[..PngSignatureLength]);
        }

        foreach (var part in Read(bytes, kind))
        {
            if (part.IsEssential)
            {
                output.Write(bytes.Slice(part.Offset, part.Length));
            }
        }

        return output.ToArray();
    }

    /// <summary>The size of one JPEG block group in stored pixels, or 32 when the header is unusual.</summary>
    public static (int Width, int Height) ReadJpegBlockSize(ReadOnlySpan<byte> bytes)
    {
        foreach (var part in ReadJpeg(bytes))
        {
            if (!part.Name.StartsWith("SOF", StringComparison.Ordinal) || part.Length < 10)
            {
                continue;
            }

            var segment = bytes.Slice(part.Offset, part.Length);
            int components = segment[9];
            if (components == 0 || segment.Length < 10 + (3 * components))
            {
                break;
            }

            var horizontal = 1;
            var vertical = 1;
            for (var i = 0; i < components; i++)
            {
                var sampling = segment[11 + (3 * i)];
                horizontal = Math.Max(horizontal, sampling >> 4);
                vertical = Math.Max(vertical, sampling & 15);
            }

            return (8 * Math.Min(horizontal, 4), 8 * Math.Min(vertical, 4));
        }

        return (32, 32);
    }

    private static List<ContainerPart> ReadPng(ReadOnlySpan<byte> bytes)
    {
        var parts = new List<ContainerPart>();
        var position = PngSignatureLength;
        while (position < bytes.Length)
        {
            if (bytes.Length - position < 12)
            {
                throw Damaged("PNG");
            }

            var dataLength = BinaryPrimitives.ReadUInt32BigEndian(bytes[position..]);
            if (dataLength > (uint)(bytes.Length - position - 12))
            {
                throw Damaged("PNG");
            }

            var name = Printable(bytes.Slice(position + 4, 4));
            var length = (int)dataLength + 12;
            parts.Add(new ContainerPart(name, position, length, DescribePng(name)));
            position += length;
            if (name == "IEND")
            {
                AddTrailing(parts, position, bytes.Length);
                return parts;
            }
        }

        throw Damaged("PNG");
    }

    private static Message? DescribePng(string name) => name switch
    {
        "IHDR" or "PLTE" or "tRNS" or "IDAT" or "IEND" => null,
        "tEXt" or "zTXt" or "iTXt" => Messages.TextPart,
        "eXIf" => Messages.PngExifPart,
        "tIME" => Messages.TimePart,
        "iCCP" or "sRGB" or "gAMA" or "cHRM" or "cICP" => Messages.ColourProfilePart,
        "pHYs" => Messages.ResolutionPart,
        "sBIT" => Messages.ColourPrecisionPart,
        "acTL" or "fcTL" or "fdAT" => Messages.AnimationPart,
        _ => new Message(Messages.OtherPart, name),
    };

    private static List<ContainerPart> ReadJpeg(ReadOnlySpan<byte> bytes)
    {
        var parts = new List<ContainerPart>();
        var position = 0;
        while (position < bytes.Length)
        {
            if (bytes[position] != 0xFF)
            {
                throw Damaged("JPEG");
            }

            // Any number of 0xFF fill bytes may precede a marker.
            while (position < bytes.Length && bytes[position] == 0xFF)
            {
                position++;
            }

            if (position >= bytes.Length)
            {
                throw Damaged("JPEG");
            }

            var start = position - 1;
            var marker = bytes[position++];
            switch (marker)
            {
                case 0xD8:
                    parts.Add(new ContainerPart("SOI", start, 2, null));
                    continue;
                case 0xD9:
                    parts.Add(new ContainerPart("EOI", start, 2, null));
                    AddTrailing(parts, position, bytes.Length);
                    return parts;
                case 0x01 or (>= 0xD0 and <= 0xD7):
                    parts.Add(new ContainerPart("RST", start, 2, Messages.StrayMarkerPart));
                    continue;
            }

            if (bytes.Length - position < 2)
            {
                throw Damaged("JPEG");
            }

            var length = BinaryPrimitives.ReadUInt16BigEndian(bytes[position..]);
            if (length < 2 || length > bytes.Length - position)
            {
                throw Damaged("JPEG");
            }

            var body = bytes.Slice(position + 2, length - 2);
            position += length;
            if (marker == 0xDA)
            {
                position = EndOfScan(bytes, position);
            }

            var (name, description) = DescribeJpeg(marker, body);
            parts.Add(new ContainerPart(name, start, position - start, description));
        }

        throw Damaged("JPEG");
    }

    /// <summary>Compressed data runs until a marker that is neither an escaped 0xFF nor a restart marker.</summary>
    private static int EndOfScan(ReadOnlySpan<byte> bytes, int position)
    {
        while (position + 1 < bytes.Length)
        {
            if (bytes[position] == 0xFF && bytes[position + 1] is not (0x00 or 0xFF or (>= 0xD0 and <= 0xD7)))
            {
                return position;
            }

            position++;
        }

        throw Damaged("JPEG");
    }

    private static (string Name, Message? Description) DescribeJpeg(byte marker, ReadOnlySpan<byte> body) => marker switch
    {
        0xC4 => ("DHT", null),
        0xCC => ("DAC", null),
        >= 0xC0 and <= 0xCF => ($"SOF{marker - 0xC0}", null),
        0xDA => ("SOS", null),
        0xDB => ("DQT", null),
        0xDD => ("DRI", null),
        // Exactly 14 bytes: a longer header carries a thumbnail.
        0xE0 when body.Length == 14 && body.StartsWith("JFIF\0"u8) => ("APP0", null),
        0xE0 => ("APP0", Messages.HeaderPart),
        0xE1 when body.StartsWith("Exif"u8) => ("APP1", Messages.JpegExifPart),
        0xE1 when body.StartsWith("http://ns.adobe.com/"u8) => ("APP1", Messages.XmpPart),
        0xE2 when body.StartsWith("ICC_PROFILE"u8) => ("APP2", Messages.ColourProfilePart),
        0xED => ("APP13", Messages.PhotoshopPart),
        0xEE => ("APP14", Messages.AdobePart),
        >= 0xE0 and <= 0xEF => ($"APP{marker - 0xE0}", new Message(Messages.ApplicationPart, $"APP{marker - 0xE0}")),
        0xFE => ("COM", Messages.CommentPart),
        _ => ($"0x{marker:X2}", new Message(Messages.OtherPart, $"0x{marker:X2}")),
    };

    private static void AddTrailing(List<ContainerPart> parts, int position, int length)
    {
        if (position < length)
        {
            parts.Add(new ContainerPart("(end)", position, length - position, Messages.TrailingPart));
        }
    }

    private static string Printable(ReadOnlySpan<byte> name)
    {
        var text = new StringBuilder(4);
        foreach (var b in name)
        {
            text.Append(char.IsAsciiLetterOrDigit((char)b) ? (char)b : '?');
        }

        return text.ToString();
    }

    private static RedactionException Damaged(string format) => new(new Message(Messages.DamagedFile, format));
}
