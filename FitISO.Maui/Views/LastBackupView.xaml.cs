using FitISO.Maui.Converters;
using System.Globalization;
using static Java.Util.Jar.Attributes;

namespace FitISO.Maui.Views;

public partial class LastBackupView : ContentView
{
    static readonly UtcToLocalDateConverter DateConverter = new();

    public static readonly BindableProperty LastBackupUtcProperty = BindableProperty.Create(
        nameof(LastBackupUtc), typeof(DateTime?), typeof(LastBackupView), null,
        propertyChanged: OnAnyPropertyChanged);

    public static readonly BindableProperty ShowIconProperty = BindableProperty.Create(
        nameof(ShowIcon), typeof(bool), typeof(LastBackupView), true,
        propertyChanged: OnAnyPropertyChanged);

    public static readonly BindableProperty OneLineProperty = BindableProperty.Create(
        nameof(OneLine), typeof(bool), typeof(LastBackupView), false,
        propertyChanged: OnAnyPropertyChanged);

    public DateTime? LastBackupUtc
    {
        get => (DateTime?)GetValue(LastBackupUtcProperty);
        set => SetValue(LastBackupUtcProperty, value);
    }

    public bool ShowIcon
    {
        get => (bool)GetValue(ShowIconProperty);
        set => SetValue(ShowIconProperty, value);
    }

    public bool OneLine
    {
        get => (bool)GetValue(OneLineProperty);
        set => SetValue(OneLineProperty, value);
    }

    static readonly FontSizeConverter FontSizeConverter = new();

    static readonly double SmallFontSize = (double)FontSizeConverter.ConvertFromInvariantString("Small")!;
    static readonly double MicroFontSize = (double)FontSizeConverter.ConvertFromInvariantString("Micro")!;

    public LastBackupView()
    {
        InitializeComponent();
        Refresh();
    }

    static void OnAnyPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        => ((LastBackupView)bindable).Refresh();

    void Refresh()
    {
        var hasBackup = LastBackupUtc is not null;

        BackupIcon.IsVisible = ShowIcon && hasBackup;
        NoBackupIcon.IsVisible = ShowIcon && !hasBackup;

        TextStack.Orientation = OneLine ? StackOrientation.Horizontal : StackOrientation.Vertical;
        TextStack.Spacing = OneLine ? 6 : 0;

        CaptionLabel.Text = OneLine ? "Last backup:" : "Last backup";
        CaptionLabel.FontSize = OneLine ? SmallFontSize : MicroFontSize;
        CaptionLabel.IsVisible = hasBackup;

        ValueLabel.Text = hasBackup
            ? DateConverter.Convert(LastBackupUtc!.Value, typeof(string), null, CultureInfo.CurrentCulture)?.ToString()
            : "No backup yet";
    }
}