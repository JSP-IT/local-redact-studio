using CommunityToolkit.Mvvm.ComponentModel;
using LocalRedactStudio.App.Localisation;

namespace LocalRedactStudio.App.ViewModels;

/// <summary>
/// A row of a drop-down list. Only its name changes with the language, so that the list keeps its selection. The rows
/// live as long as the application.
/// </summary>
public sealed class Choice : ObservableObject
{
    private readonly Func<Texts, string> _name;

    public Choice(Func<Texts, string> name)
    {
        _name = name;
        Localiser.Current.PropertyChanged += (_, _) => OnPropertyChanged(nameof(Name));
    }

    public string Name => _name(Localiser.Current.Texts);
}
