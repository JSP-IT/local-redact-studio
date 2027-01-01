namespace LocalRedactStudio.Core;

/// <summary>Everything this library says to the user. A test checks that each constant has a translation.</summary>
public static class Messages
{
    public const string OriginalIsNeverOverwritten = "The original file is never overwritten. Choose another file name.";
    public const string TargetIsFolder = "That is a folder. Choose a file name.";
    public const string TargetExists = "A file with that name already exists. Choose another file name.";
    public const string CannotSave = "The file could not be saved. Check that the folder exists and is writable.";

    public const string SourceIsFolder = "That is a folder. Choose a PNG, JPEG or text file.";
    public const string SourceIsMissing = "The file does not exist.";
    public const string NoPermission = "You do not have permission to read the file.";
    public const string CannotRead = "The file could not be read.";
    public const string EmptyFile = "The file is empty.";
    public const string ImageFileTooLarge = "The file is too large. The limit for images is {0} MB.";
    public const string TextFileTooLarge = "The file is too large. The limit for text files is {0} MB.";
    public const string UnsupportedImage = "This looks like a {0} image. Only PNG, JPEG and plain text files are supported.";
    public const string UnsupportedPdf = "This looks like a PDF document. Only PNG, JPEG and plain text files are supported.";
    public const string UnsupportedZip = "This looks like a ZIP archive or Office document. Only PNG, JPEG and plain text files are supported.";
    public const string UnsupportedGzip = "This looks like a gzip archive. Only PNG, JPEG and plain text files are supported.";

    public const string NotText = "This does not look like a text file: it contains binary data.";
    public const string DamagedUtf16 = "The file is marked as UTF-16 but is damaged.";
    public const string ReadAsWindows1252 = "The file is not valid UTF-8, so it was read as Windows-1252. Check that letters such as ä and é look right.";

    public const string PatternIsEmpty = "A custom pattern is empty.";
    public const string PatternIsTooLong = "A custom pattern is longer than {0} characters.";
    public const string PatternIsNotAvailable = "Look-around, backreferences and atomic groups are not available in custom patterns, because they can make a search run for hours.";
    public const string PatternIsInvalid = "A custom pattern is not a valid regular expression.";
    public const string TooManyPatterns = "There can be at most {0} custom patterns.";
    public const string SettingsAreInvalid = "This is not a valid detection settings file.";
    public const string SettingsVersion = "The settings file has version {0}, but this application reads version {1}.";
    public const string SearchStopped = "The search stopped after {0:N0} findings. The rest of the text was not checked.";
    public const string RuleTimedOut = "“{0}” took too long and did not finish. Its results are missing.";
    public const string PatternTimedOut = "“Custom pattern {0}” took too long and did not finish. Its results are missing.";

    public const string NoMemoryToOpen = "There is not enough memory to open the image.";
    public const string NoMemoryToRedact = "There is not enough memory to redact the image.";
    public const string TooManyPixels = "The image is too large ({0} × {1} pixels). The limit is {2} megapixels and {3} pixels per side.";
    public const string DamagedImage = "The image is damaged or incomplete, so it cannot be opened safely.";
    public const string DamagedFile = "The {0} file is damaged or incomplete.";
    public const string CannotEncode = "The image could not be encoded.";
    public const string FailedCheck = "The finished image did not pass the safety check, so it was not saved.";
    public const string FailedTextCheck = "The finished text did not pass the check, so it was not saved.";

    public const string TextPart = "Text (can hold titles, authors, software and prompts)";
    public const string PngExifPart = "EXIF (can hold location, device and time)";
    public const string JpegExifPart = "EXIF (can hold location, device, time and a thumbnail)";
    public const string XmpPart = "XMP (can hold authors and editing history)";
    public const string PhotoshopPart = "Photoshop and IPTC data (can hold captions and authors)";
    public const string AdobePart = "Adobe colour information";
    public const string TimePart = "Time of last change";
    public const string ColourProfilePart = "Colour profile";
    public const string ColourPrecisionPart = "Colour precision";
    public const string ResolutionPart = "Print resolution";
    public const string AnimationPart = "Animation frames";
    public const string HeaderPart = "Thumbnail or other header data";
    public const string CommentPart = "Comment";
    public const string StrayMarkerPart = "Stray marker";
    public const string ApplicationPart = "Application data ({0})";
    public const string OtherPart = "Other data ({0})";
    public const string TrailingPart = "Data after the end of the image (can hold an earlier version of it)";
}
