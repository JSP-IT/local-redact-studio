using System.Globalization;
using LocalRedactStudio.Core;

namespace LocalRedactStudio.App.Localisation;

/// <summary>
/// Everything the application says, in one language. All members are required, so a text cannot be missing from a
/// language. The messages of the core library are in <see cref="CoreTexts"/>.
/// </summary>
public sealed partial class Texts
{
    public static Texts In(Language language) => language == Language.Finnish ? Finnish : English;

    // The main window.
    public required string LanguageLabel { get; init; }
    public required string Open { get; init; }
    public required string PreviewResult { get; init; }
    public required string PreviewResultTip { get; init; }
    public required string SaveCopy { get; init; }
    public required string WelcomeIntroduction { get; init; }
    public required string WelcomeImages { get; init; }
    public required string WelcomeLogs { get; init; }
    public required string WelcomeResult { get; init; }
    public required string WelcomeNotice { get; init; }
    public required string StatusStart { get; init; }
    public required string StatusOpened { get; init; }
    public required string NotEnoughMemory { get; init; }

    // The summary of a saved copy.
    public required string Reviewed { get; init; }
    public required string SummaryHelp { get; init; }
    public required string SaveSummary { get; init; }
    public required Func<string, string> SavedSummary { get; init; }

    // Images.
    public required string AreasToCover { get; init; }
    public required string AreasHelp { get; init; }
    public required string Add { get; init; }
    public required string Delete { get; init; }
    public required string DeleteAll { get; init; }
    public required string Undo { get; init; }
    public required string Redo { get; init; }

    /// <summary>Between the size and the position of an area, with its spaces.</summary>
    public required string At { get; init; }

    public required string Left { get; init; }
    public required string Top { get; init; }
    public required string Width { get; init; }
    public required string Height { get; init; }
    public required string BlocksNotice { get; init; }
    public required string RedactedCopy { get; init; }
    public required string CoverWith { get; init; }
    public required string Black { get; init; }
    public required string White { get; init; }
    public required string Grey { get; init; }
    public required string Format { get; init; }
    public required string FormatPng { get; init; }
    public required string FormatJpeg { get; init; }
    public required string Quality { get; init; }
    public required string JpegQuality { get; init; }
    public required string LeftOut { get; init; }
    public required string NoMetadata { get; init; }
    public required string Transparency { get; init; }
    public required string ZoomIn { get; init; }
    public required string ZoomOut { get; init; }
    public required string ZoomFit { get; init; }
    public required string ImagesAreNotSearched { get; init; }
    public required string Image { get; init; }
    public required Func<int, int, string> PixelSize { get; init; }
    public required Func<string, int, string> SavedImage { get; init; }

    // Texts.
    public required string Proposals { get; init; }
    public required string WhatToLookFor { get; init; }
    public required string AcceptAll { get; init; }
    public required string RejectAll { get; init; }
    public required string RedactSelection { get; init; }
    public required string RedactSelectionTip { get; init; }
    public required string NumberValues { get; init; }
    public required string NumberValuesTip { get; init; }
    public required string ProposedRedactions { get; init; }

    /// <summary>Before a line number, with its space.</summary>
    public required string Line { get; init; }

    public required string FindRepeats { get; init; }
    public required string YourPatterns { get; init; }
    public required string YourPattern { get; init; }
    public required string PatternsHelp { get; init; }
    public required string PatternPlaceholder { get; init; }
    public required string RegularExpression { get; init; }
    public required string Remove { get; init; }
    public required string SettingsFile { get; init; }
    public required string SettingsHelp { get; init; }
    public required string LoadSettings { get; init; }
    public required string SaveSettings { get; init; }
    public required string SearchNotice { get; init; }
    public required string OriginalText { get; init; }
    public required string RedactedText { get; init; }
    public required string MarkedByYou { get; init; }
    public required string RepeatedValue { get; init; }
    public required string CustomPattern { get; init; }
    public required string NothingFound { get; init; }
    public required Func<int, int, string> Accepted { get; init; }
    public required Func<int, string> Lines { get; init; }
    public required Func<int, string> Remaining { get; init; }

    /// <summary>File name, number of places, and the text of <see cref="Remaining"/> or an empty one.</summary>
    public required Func<string, int, string, string> SavedText { get; init; }

    // The system's file dialogs.
    public required string OpenTitle { get; init; }
    public required string SaveCopyTitle { get; init; }
    public required string LoadSettingsTitle { get; init; }
    public required string SaveSettingsTitle { get; init; }
    public required string SaveSummaryTitle { get; init; }
    public required string ImagesAndTextFiles { get; init; }
    public required string PngImage { get; init; }
    public required string JpegImage { get; init; }
    public required string TextFile { get; init; }
    public required string DetectionSettings { get; init; }
    public required string RedactionSummary { get; init; }
    public required string AllFiles { get; init; }

    /// <summary>Translates what the core library says.</summary>
    public required Func<Message, string> Say { get; init; }

    /// <summary>The words of Avalonia's own controls by resource key. Avalonia has them in English.</summary>
    public required IReadOnlyDictionary<string, string> Controls { get; init; }

    private static string Join(params string[] sentences) => string.Join(' ', sentences.Where(s => s.Length > 0));

    private static string Number(int value, CultureInfo culture) => value.ToString("N0", culture);
}
