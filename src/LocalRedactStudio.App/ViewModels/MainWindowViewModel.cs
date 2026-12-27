using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LocalRedactStudio.App.Localisation;
using LocalRedactStudio.Core;
using LocalRedactStudio.Core.Files;
using LocalRedactStudio.Core.Images;
using LocalRedactStudio.Core.Text;

namespace LocalRedactStudio.App.ViewModels;

public sealed partial class MainWindowViewModel(IFileDialogs dialogs) : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasDocument), nameof(Image), nameof(Text))]
    [NotifyCanExecuteChangedFor(nameof(ExportCommand))]
    private DocumentViewModel? _document;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OpenCommand), nameof(ExportCommand))]
    private bool _isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusText))]
    private Func<Texts, string> _status = texts => texts.StatusStart;

    [ObservableProperty]
    private bool _statusIsError;

    /// <summary>In the order of <see cref="Language"/>, each in its own language.</summary>
    public static IReadOnlyList<string> Languages { get; } = ["English", "Suomi"];

    /// <summary>The language of the whole application. The open document stays as it is.</summary>
    public int LanguageIndex
    {
        get => (int)Localiser.Current.Language;
        set
        {
            if (value != LanguageIndex && value >= 0 && value < Languages.Count)
            {
                Localiser.Current.Language = (Language)value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusText));
                Document?.OnLanguageChanged();
            }
        }
    }

    public string StatusText => Status(Localiser.Current.Texts);

    public bool HasDocument => Document is not null;

    public ImageDocumentViewModel? Image => Document as ImageDocumentViewModel;

    public TextDocumentViewModel? Text => Document as TextDocumentViewModel;

    private bool CanOpen => !IsBusy;

    private bool CanExport => !IsBusy && Document is not null;

    [RelayCommand(CanExecute = nameof(CanOpen))]
    private async Task Open()
    {
        if (await dialogs.PickSourceAsync() is { } path)
        {
            await OpenAsync(path);
        }
    }

    public Task OpenAsync(string path) => RunAsync(async () =>
    {
        var source = await Task.Run(() => SourceFile.Read(path));
        DocumentViewModel next;
        if (source.Kind == FileKind.Text)
        {
            var text = new TextDocumentViewModel(source, await Task.Run(() => LoadedText.Load(source.Bytes)), dialogs);
            await text.WhenIdleAsync();
            next = text;
        }
        else
        {
            next = new ImageDocumentViewModel(source, await Task.Run(() => LoadedImage.Load(source.Bytes, source.Kind)));
        }

        var previous = Document;
        Document = next;
        previous?.Dispose();
        return texts => texts.StatusOpened;
    });

    [RelayCommand(CanExecute = nameof(CanExport))]
    private async Task Export()
    {
        if (Document is { } document && await dialogs.PickTargetAsync(document.SuggestedName, document.SaveKind) is { } path)
        {
            await RunAsync(() => document.ExportAsync(path));
        }
    }

    private async Task RunAsync(Func<Task<Func<Texts, string>>> action)
    {
        IsBusy = true;
        try
        {
            Status = await action();
            StatusIsError = false;
        }
        catch (RedactionException e)
        {
            Status = texts => texts.Say(e.Text);
            StatusIsError = true;
        }
        catch (Exception e) when (e is OutOfMemoryException or InsufficientMemoryException)
        {
            Status = texts => texts.NotEnoughMemory;
            StatusIsError = true;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
