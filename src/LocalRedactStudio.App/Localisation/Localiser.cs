using CommunityToolkit.Mvvm.ComponentModel;

namespace LocalRedactStudio.App.Localisation;

/// <summary>
/// The language in use. The views bind to <see cref="Texts"/>, so a change shows at once. The application stores
/// nothing: it starts in the language of the system, and another choice lasts until it is closed.
/// </summary>
public sealed partial class Localiser : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Texts))]
    private Language _language = SystemLanguage.Detect();

    private Localiser()
    {
    }

    public static Localiser Current { get; } = new();

    public Texts Texts => Texts.In(Language);
}
