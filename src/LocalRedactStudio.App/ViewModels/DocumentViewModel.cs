using CommunityToolkit.Mvvm.ComponentModel;
using LocalRedactStudio.App.Localisation;
using LocalRedactStudio.Core.Files;

namespace LocalRedactStudio.App.ViewModels;

/// <summary>An open file that can be exported as a redacted copy.</summary>
public abstract partial class DocumentViewModel(SourceFile source) : ObservableObject, IDisposable
{
    /// <summary>False shows the original with the proposed redactions marked; true shows the result.</summary>
    [ObservableProperty]
    private bool _showResult;

    public string SourcePath => source.FullPath;

    public string FileName => source.Name;

    public abstract string Details { get; }

    public abstract SaveKind SaveKind { get; }

    public abstract string SuggestedName { get; }

    protected static Texts Texts => Localiser.Current.Texts;

    /// <summary>Writes the redacted copy and returns what to tell the user, in any language.</summary>
    public abstract Task<Func<Texts, string>> ExportAsync(string targetPath);

    /// <summary>Shows the texts that this object makes in the new language. Nothing else changes.</summary>
    public virtual void OnLanguageChanged() => OnPropertyChanged(nameof(Details));

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
    }
}
