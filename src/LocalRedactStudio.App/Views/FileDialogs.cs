using Avalonia.Controls;
using Avalonia.Platform.Storage;
using LocalRedactStudio.App.Localisation;
using LocalRedactStudio.App.ViewModels;

namespace LocalRedactStudio.App.Views;

/// <summary>The system's open and save dialogs.</summary>
internal sealed class FileDialogs(TopLevel owner) : IFileDialogs
{
    private static FilePickerFileType Png => new(Texts.PngImage) { Patterns = ["*.png"] };
    private static FilePickerFileType Jpeg => new(Texts.JpegImage) { Patterns = ["*.jpg", "*.jpeg"] };
    private static FilePickerFileType Text => new(Texts.TextFile) { Patterns = ["*.log", "*.txt", "*.json", "*.xml", "*.yaml", "*.yml", "*.csv", "*.ini", "*.conf", "*.env"] };
    private static FilePickerFileType Settings => new(Texts.DetectionSettings) { Patterns = ["*.json"] };
    private static FilePickerFileType Summary => new(Texts.RedactionSummary) { Patterns = ["*.json"] };

    private static FilePickerFileType AllFiles => new(Texts.AllFiles) { Patterns = FilePickerFileTypes.All.Patterns, MimeTypes = FilePickerFileTypes.All.MimeTypes };

    private static Texts Texts => Localiser.Current.Texts;

    public Task<string?> PickSourceAsync() => OpenAsync(
        Texts.OpenTitle,
        new FilePickerFileType(Texts.ImagesAndTextFiles) { Patterns = [.. Png.Patterns!, .. Jpeg.Patterns!, .. Text.Patterns!] },
        AllFiles);

    public Task<string?> PickSettingsAsync() => OpenAsync(Texts.LoadSettingsTitle, Settings);

    public async Task<string?> PickTargetAsync(string suggestedName, SaveKind kind)
    {
        var type = kind switch
        {
            SaveKind.Png => Png,
            SaveKind.Jpeg => Jpeg,
            SaveKind.Settings => Settings,
            SaveKind.Summary => Summary,
            _ => Text,
        };
        var file = await owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = kind switch
            {
                SaveKind.Settings => Texts.SaveSettingsTitle,
                SaveKind.Summary => Texts.SaveSummaryTitle,
                _ => Texts.SaveCopyTitle,
            },
            SuggestedFileName = suggestedName,
            DefaultExtension = Path.GetExtension(suggestedName).TrimStart('.'),
            ShowOverwritePrompt = true,
            FileTypeChoices = [type, AllFiles],
        });
        return file?.TryGetLocalPath();
    }

    private async Task<string?> OpenAsync(string title, params FilePickerFileType[] types)
    {
        var files = await owner.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = title, AllowMultiple = false, FileTypeFilter = types });
        return files.Count > 0 ? files[0].TryGetLocalPath() : null;
    }
}
