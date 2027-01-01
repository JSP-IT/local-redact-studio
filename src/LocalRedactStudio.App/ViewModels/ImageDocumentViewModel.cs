using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LocalRedactStudio.App.Localisation;
using LocalRedactStudio.Core;
using LocalRedactStudio.Core.Files;
using LocalRedactStudio.Core.Images;

namespace LocalRedactStudio.App.ViewModels;

public sealed partial class ImageDocumentViewModel : DocumentViewModel
{
    private readonly Stack<PixelRect[]> _undo = new();
    private readonly Stack<PixelRect[]> _redo = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelection), nameof(X), nameof(Y), nameof(Width), nameof(Height))]
    [NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
    private int _selectedIndex = -1;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FillIndex))]
    private FillColour _fill = FillColour.Black;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsJpeg))]
    private int _formatIndex;

    [ObservableProperty]
    private int _jpegQuality = 92;

    public ImageDocumentViewModel(SourceFile source, LoadedImage image)
        : base(source)
    {
        Image = image;
        _formatIndex = image.Format == FileKind.Jpeg ? 1 : 0;
    }

    /// <summary>Raised when the rectangles or their colour change, so that the picture is drawn again.</summary>
    public event EventHandler? Changed;

    public LoadedImage Image { get; }

    public ObservableCollection<PixelRect> Rectangles { get; } = [];

    public IReadOnlyList<string> Removed
    {
        get
        {
            var parts = Image.ExtraData.Select(p => Texts.Say(p.Description!)).Distinct();
            return [.. Image.HadTransparency ? parts.Append(Texts.Transparency) : parts];
        }
    }

    public bool HasRemoved => Image.HadTransparency || Image.ExtraData.Count > 0;

    public bool IsJpegSource => Image.Format == FileKind.Jpeg;

    public bool IsJpeg => FormatIndex == 1;

    public bool HasSelection => SelectedIndex >= 0;

    public bool HasRectangles => Rectangles.Count > 0;

    public static IReadOnlyList<Choice> Formats { get; } = [new(t => t.FormatPng), new(t => t.FormatJpeg)];

    /// <summary>In the order of <see cref="FillColour"/>.</summary>
    public static IReadOnlyList<Choice> Fills { get; } = [new(t => t.Black), new(t => t.White), new(t => t.Grey)];

    public int FillIndex
    {
        get => (int)Fill;
        set
        {
            if (value >= 0 && value < Fills.Count)
            {
                Fill = (FillColour)value;
            }
        }
    }

    public override string Details => $"{Texts.PixelSize(Image.Width, Image.Height)}, {(IsJpegSource ? "JPEG" : "PNG")}";

    public override SaveKind SaveKind => IsJpeg ? SaveKind.Jpeg : SaveKind.Png;

    public override string SuggestedName => SafeFileWriter.SuggestName(SourcePath, IsJpeg ? ".jpg" : ".png");

    public decimal X
    {
        get => Selected.X;
        set => Resize(Selected with { X = Whole(value) });
    }

    public decimal Y
    {
        get => Selected.Y;
        set => Resize(Selected with { Y = Whole(value) });
    }

    public decimal Width
    {
        get => Selected.Width;
        set => Resize(Selected with { Width = Whole(value) });
    }

    public decimal Height
    {
        get => Selected.Height;
        set => Resize(Selected with { Height = Whole(value) });
    }

    private PixelRect Selected => HasSelection && SelectedIndex < Rectangles.Count ? Rectangles[SelectedIndex] : default;

    /// <summary>What the export will cover, which for JPEG sources is a little more than what was drawn.</summary>
    public IReadOnlyList<PixelRect> CoveredAreas() => ImageExporter.CoveredAreas(Image, Rectangles);

    /// <summary>Adds a rectangle and selects it. Empty ones, from a click without dragging, are ignored.</summary>
    public void Add(PixelRect rect)
    {
        rect = rect.CutTo(Image.Width, Image.Height);
        if (!rect.IsEmpty)
        {
            Apply([.. Rectangles, rect], Rectangles.Count);
        }
    }

    /// <summary>Gives the selected rectangle a new position or size.</summary>
    public void Resize(PixelRect rect)
    {
        rect = rect.CutTo(Image.Width, Image.Height);
        if (!HasSelection || rect.IsEmpty || rect == Selected)
        {
            NotifySelected();
            return;
        }

        PixelRect[] next = [.. Rectangles];
        next[SelectedIndex] = rect;
        Apply(next, SelectedIndex);
    }

    public override async Task<Func<Texts, string>> ExportAsync(string targetPath)
    {
        PixelRect[] rectangles = [.. Rectangles];
        var options = new ImageExportOptions(IsJpeg ? FileKind.Jpeg : FileKind.Png, Fill, JpegQuality);
        var changes = Changes;
        var copy = await Task.Run(() =>
        {
            var exported = ImageExporter.Export(Image, rectangles, options);
            SafeFileWriter.Write(targetPath, exported.Bytes, SourcePath, replaceExisting: true);
            return exported;
        });
        OnCopySaved(changes, RedactionSummary.ForImage(copy, options.Format, DateOnly.FromDateTime(DateTime.Now)));
        var name = Path.GetFileName(targetPath);
        return texts => texts.SavedImage(name, rectangles.Length);
    }

    public override void OnLanguageChanged()
    {
        base.OnLanguageChanged();
        OnPropertyChanged(nameof(Removed));
    }

    protected override void Dispose(bool disposing) => Image.Dispose();

    [RelayCommand]
    private void AddInMiddle() => Add(new PixelRect(Image.Width * 3 / 8, Image.Height * 3 / 8, Math.Max(1, Image.Width / 4), Math.Max(1, Image.Height / 4)));

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void Delete()
    {
        var index = SelectedIndex;
        Apply([.. Rectangles.Where((_, i) => i != index)], Math.Min(index, Rectangles.Count - 2));
    }

    [RelayCommand(CanExecute = nameof(HasRectangles))]
    private void DeleteAll() => Apply([], -1);

    private bool CanUndo => _undo.Count > 0;

    [RelayCommand(CanExecute = nameof(CanUndo))]
    private void Undo()
    {
        _redo.Push([.. Rectangles]);
        Show(_undo.Pop(), -1);
    }

    private bool CanRedo => _redo.Count > 0;

    [RelayCommand(CanExecute = nameof(CanRedo))]
    private void Redo()
    {
        _undo.Push([.. Rectangles]);
        Show(_redo.Pop(), -1);
    }

    private void Apply(PixelRect[] next, int selected)
    {
        _undo.Push([.. Rectangles]);
        _redo.Clear();
        Show(next, selected);
    }

    private void Show(PixelRect[] next, int selected)
    {
        Rectangles.Clear();
        foreach (var rect in next)
        {
            Rectangles.Add(rect);
        }

        OnRedactionsChanged();
        SelectedIndex = selected;
        NotifySelected();
        OnPropertyChanged(nameof(HasRectangles));
        UndoCommand.NotifyCanExecuteChanged();
        RedoCommand.NotifyCanExecuteChanged();
        DeleteAllCommand.NotifyCanExecuteChanged();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void NotifySelected()
    {
        OnPropertyChanged(nameof(X));
        OnPropertyChanged(nameof(Y));
        OnPropertyChanged(nameof(Width));
        OnPropertyChanged(nameof(Height));
    }

    partial void OnFillChanged(FillColour value)
    {
        OnRedactionsChanged();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    partial void OnFormatIndexChanged(int value) => OnRedactionsChanged();

    partial void OnJpegQualityChanged(int value) => OnRedactionsChanged();

    partial void OnSelectedIndexChanged(int value) => Changed?.Invoke(this, EventArgs.Empty);

    private static int Whole(decimal value) => (int)Math.Clamp(value, 0, 1_000_000);
}
