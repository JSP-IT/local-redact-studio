namespace LocalRedactStudio.Core.Files;

public enum FileKind
{
    Text,
    Png,
    Jpeg,
}

/// <summary>An input file, read once into memory. The file itself is only ever opened for reading.</summary>
public sealed record SourceFile(string FullPath, FileKind Kind, byte[] Bytes)
{
    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private static readonly Message Bitmap = new(Messages.UnsupportedImage, "BMP");

    private static readonly (Message Problem, byte[] Signature)[] Unsupported =
    [
        (new Message(Messages.UnsupportedImage, "GIF"), "GIF8"u8.ToArray()),
        (Bitmap, [0x42, 0x4D, .. "\0"u8]),
        (new Message(Messages.UnsupportedImage, "TIFF"), [0x49, 0x49, 0x2A, 0x00]),
        (new Message(Messages.UnsupportedImage, "TIFF"), [0x4D, 0x4D, 0x00, 0x2A]),
        (Messages.UnsupportedPdf, "%PDF-"u8.ToArray()),
        (Messages.UnsupportedZip, [0x50, 0x4B, 0x03, 0x04]),
        (Messages.UnsupportedGzip, [0x1F, 0x8B]),
    ];

    public string Name => Path.GetFileName(FullPath);

    public static SourceFile Read(string path)
    {
        var fullPath = Path.GetFullPath(path);
        try
        {
            if (Directory.Exists(fullPath))
            {
                throw new RedactionException(Messages.SourceIsFolder);
            }

            using var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            var bytes = ReadBounded(stream, Limits.MaxImageBytes);
            var kind = Identify(bytes);
            if (kind == FileKind.Text && bytes.Length > Limits.MaxTextBytes)
            {
                throw TooLarge(Messages.TextFileTooLarge, Limits.MaxTextBytes);
            }

            return new SourceFile(fullPath, kind, bytes);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            var reason = e switch
            {
                FileNotFoundException or DirectoryNotFoundException => Messages.SourceIsMissing,
                UnauthorizedAccessException => Messages.NoPermission,
                _ => Messages.CannotRead,
            };
            throw new RedactionException(reason, e);
        }
    }

    /// <summary>Decides by content; a file extension says nothing reliable.</summary>
    public static FileKind Identify(ReadOnlySpan<byte> bytes)
    {
        if (bytes.IsEmpty)
        {
            throw new RedactionException(Messages.EmptyFile);
        }

        if (bytes.StartsWith(PngSignature))
        {
            return FileKind.Png;
        }

        if (bytes.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]))
        {
            return FileKind.Jpeg;
        }

        if (bytes.Length > 12 && bytes.StartsWith("RIFF"u8) && bytes[8..].StartsWith("WEBP"u8))
        {
            throw new RedactionException(new Message(Messages.UnsupportedImage, "WebP"));
        }

        foreach (var (problem, signature) in Unsupported)
        {
            // "BM" alone also starts ordinary text, so a bitmap additionally needs a NUL among its size bytes.
            var matches = problem == Bitmap
                ? bytes.StartsWith("BM"u8) && bytes[..Math.Min(bytes.Length, 10)].Contains((byte)0)
                : bytes.StartsWith(signature);
            if (matches)
            {
                throw new RedactionException(problem);
            }
        }

        return FileKind.Text;
    }

    private static byte[] ReadBounded(Stream stream, int limit)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[81920];
        int read;
        while ((read = stream.Read(chunk)) > 0)
        {
            if (buffer.Length + read > limit)
            {
                throw TooLarge(Messages.ImageFileTooLarge, limit);
            }

            buffer.Write(chunk, 0, read);
        }

        return buffer.ToArray();
    }

    private static RedactionException TooLarge(string format, int limit) =>
        new(new Message(format, limit / (1024 * 1024)));
}
