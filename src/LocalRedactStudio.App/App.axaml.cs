using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using LocalRedactStudio.App.Localisation;
using LocalRedactStudio.App.ViewModels;
using LocalRedactStudio.App.Views;

namespace LocalRedactStudio.App;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        Localiser.Current.PropertyChanged += (_, _) => TranslateControls();
        TranslateControls();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow();
            var viewModel = new MainWindowViewModel(new FileDialogs(window));
            window.DataContext = viewModel;
            desktop.MainWindow = window;
            if (desktop.Args is [var path, ..] && !string.IsNullOrWhiteSpace(path))
            {
                _ = viewModel.OpenAsync(path);
            }
        }

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>Gives Avalonia's own menus and dialogs their words, or takes them away to show the built-in English.</summary>
    private void TranslateControls()
    {
        foreach (var key in Texts.Finnish.Controls.Keys)
        {
            if (Localiser.Current.Texts.Controls.TryGetValue(key, out var text))
            {
                Resources[key] = text;
            }
            else
            {
                Resources.Remove(key);
            }
        }
    }
}
