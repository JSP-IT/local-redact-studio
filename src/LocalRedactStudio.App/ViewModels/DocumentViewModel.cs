using CommunityToolkit.Mvvm.ComponentModel;
using LocalRedactStudio.App.Localisation;
using LocalRedactStudio.Core;
using LocalRedactStudio.Core.Files;

namespace LocalRedactStudio.App.ViewModels;

/// <summary>An open file that can be exported as a redacted copy.</summary>
public abstract partial class DocumentViewModel(SourceFile source) : ObservableObject, IDisposable
{
    /// <summary>False shows the original with the proposed redactions marked; true shows the result.</summary>
    [ObservableProperty]
    private bool _showResult;

    /// <summary>The user has said that they went through the copy that was saved last.</summary>
    [ObservableProperty]
    private bool _isReviewed;

    private RedactionSummary? _savedCopy;

    public string SourcePath => source.FullPath;

    public string FileName => source.Name;

    public abstract string Details { get; }

    public abstract SaveKind SaveKind { get; }

    public abstract string SuggestedName { get; }

    /// <summary>True while the redactions are still those of the copy that was saved last.</summary>
    public bool HasSavedCopy => _savedCopy is not null;

    /// <summary>The summary of the saved copy, or null unless the user has gone through that copy.</summary>
    public RedactionSummary? ReviewedSummary => IsReviewed ? _savedCopy?.Confirm() : null;

    /// <summary>Counts the changes, so that one made while a copy is being written is noticed.</summary>
    protected int Changes { get; private set; }

    protected static Texts Texts => Localiser.Current.Texts;

    /// <summary>Writes the redacted copy and returns what to tell the user, in any language.</summary>
    public abstract Task<Func<Texts, string>> ExportAsync(string targetPath);

    /// <summary>Shows the texts that this object makes in the new language. Nothing else changes.</summary>
    public virtual void OnLanguageChanged() => OnPropertyChanged(nameof(Details));

    /// <summary>After any change the saved copy is no longer what is shown, so nothing is confirmed about it.</summary>
    protected void OnRedactionsChanged()
    {
        Changes++;
        SetSavedCopy(null);
    }

    /// <param name="changes">The value of <see cref="Changes"/> when the content of the copy was taken.</param>
    protected void OnCopySaved(int changes, RedactionSummary summary) => SetSavedCopy(changes == Changes ? summary : null);

    private void SetSavedCopy(RedactionSummary? summary)
    {
        _savedCopy = summary;
        IsReviewed = false;
        OnPropertyChanged(nameof(HasSavedCopy));
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
    }
}
