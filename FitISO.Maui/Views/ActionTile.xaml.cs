using System.Windows.Input;

namespace FitISO.Maui.Views;

public partial class ActionTile : ContentView
{
    const string MorphAnimation = "TileMorph";
    const double PillRadius = 28, ActiveRadius = 16;
    const double DisabledOpacity = 0.38;

    public static readonly BindableProperty GlyphProperty =
        BindableProperty.Create(nameof(Glyph), typeof(string), typeof(ActionTile), string.Empty);
    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(ActionTile), string.Empty);
    public static readonly BindableProperty SubTextProperty =
        BindableProperty.Create(nameof(SubText), typeof(string), typeof(ActionTile), null,
            propertyChanged: (b, _, n) => ((ActionTile)b).SubLabel.IsVisible = !string.IsNullOrEmpty(n as string));
    public static readonly BindableProperty IsActiveProperty =
        BindableProperty.Create(nameof(IsActive), typeof(bool), typeof(ActionTile), false,
            propertyChanged: (b, _, n) => ((ActionTile)b).ApplyState((bool)n, animate: true));
    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(ActionTile),
            propertyChanged: (b, o, n) => ((ActionTile)b).OnCommandChanged(o as ICommand, n as ICommand));
    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(ActionTile),
            propertyChanged: (b, _, _) => ((ActionTile)b).UpdateEnabledVisual());
    public static readonly BindableProperty LongPressCommandProperty =
    BindableProperty.Create(nameof(LongPressCommand), typeof(ICommand), typeof(ActionTile));

    public static readonly BindableProperty LongPressCommandParameterProperty =
        BindableProperty.Create(nameof(LongPressCommandParameter), typeof(object), typeof(ActionTile));

    public static readonly BindableProperty LongPressEnabledProperty =
        BindableProperty.Create(nameof(LongPressEnabled), typeof(bool), typeof(ActionTile), true);

    public static readonly BindableProperty LongPressDurationProperty =
        BindableProperty.Create(nameof(LongPressDuration), typeof(int), typeof(ActionTile), 1500);

    public string Glyph { get => (string)GetValue(GlyphProperty); set => SetValue(GlyphProperty, value); }
    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public string? SubText { get => (string?)GetValue(SubTextProperty); set => SetValue(SubTextProperty, value); }
    public bool IsActive { get => (bool)GetValue(IsActiveProperty); set => SetValue(IsActiveProperty, value); }
    public ICommand? Command { get => (ICommand?)GetValue(CommandProperty); set => SetValue(CommandProperty, value); }
    public object? CommandParameter { get => GetValue(CommandParameterProperty); set => SetValue(CommandParameterProperty, value); }

    public ICommand? LongPressCommand
    {
        get => (ICommand?)GetValue(LongPressCommandProperty);
        set => SetValue(LongPressCommandProperty, value);
    }

    public object? LongPressCommandParameter
    {
        get => GetValue(LongPressCommandParameterProperty);
        set => SetValue(LongPressCommandParameterProperty, value);
    }

    public bool LongPressEnabled
    {
        get => (bool)GetValue(LongPressEnabledProperty);
        set => SetValue(LongPressEnabledProperty, value);
    }

    public int LongPressDuration
    {
        get => (int)GetValue(LongPressDurationProperty);
        set => SetValue(LongPressDurationProperty, value);
    }

    public ActionTile()
    {
        InitializeComponent();
        ApplyState(IsActive, animate: false);
    }

    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (propertyName == nameof(IsEnabled))
            UpdateEnabledVisual();
    }

    void OnCommandChanged(ICommand? oldCommand, ICommand? newCommand)
    {
        if (oldCommand is not null) oldCommand.CanExecuteChanged -= OnCanExecuteChanged;
        if (newCommand is not null) newCommand.CanExecuteChanged += OnCanExecuteChanged;
        UpdateEnabledVisual();
    }

    void OnCanExecuteChanged(object? sender, EventArgs e)
    {
        if (Dispatcher.IsDispatchRequired) Dispatcher.Dispatch(UpdateEnabledVisual);
        else UpdateEnabledVisual();
    }

    void UpdateEnabledVisual() =>
        Opacity = IsEnabled && (Command?.CanExecute(CommandParameter) ?? true) ? 1 : DisabledOpacity;

    void ApplyState(bool active, bool animate)
    {
        TileBorder.SetDynamicResource(VisualElement.BackgroundColorProperty, active ? "Gray100" : "Gray600");
        Disc.SetDynamicResource(VisualElement.BackgroundColorProperty, active ? "Gray900" : "Gray500");
        Icon.SetDynamicResource(Label.TextColorProperty, active ? "Gray100" : "White");
        TitleLabel.SetDynamicResource(Label.TextColorProperty, active ? "Gray900" : "White");
        SubLabel.SetDynamicResource(Label.TextColorProperty, active ? "Gray700" : "Gray100");

        double from = TileShape.CornerRadius.TopLeft;
        double to = active ? ActiveRadius : PillRadius;

        this.AbortAnimation(MorphAnimation);
        if (!animate || !IsLoaded)
        {
            TileShape.CornerRadius = new CornerRadius(to);
            return;
        }

        new Animation(v => TileShape.CornerRadius = new CornerRadius(v), from, to, Easing.CubicOut)
            .Commit(this, MorphAnimation, 16, 220);
    }


}