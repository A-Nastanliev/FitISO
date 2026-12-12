using CommunityToolkit.Maui.Core;
using System.Diagnostics;
using System.Windows.Input;

namespace FitISO.Maui.Views;

public partial class ActionTile : ContentView
{
    const string MorphAnimation = "TileMorph";
    const double PillRadius = 28, ActiveRadius = 16;
    const double DiscCircleRadius = 20, DiscActiveRadius = 12;
    const double DisabledOpacity = 0.38;
    const string HoldAnimation = "TileHold";
    const int HoldGraceMs = 300;
    bool _longPressFired;
    readonly Stopwatch _hold = new();
    bool HasLongPress => LongPressEnabled && LongPressCommand is not null;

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
        BindableProperty.Create(nameof(LongPressCommand), typeof(ICommand), typeof(ActionTile),
            propertyChanged: (b, _, _) => ((ActionTile)b).OnPropertyChanged(nameof(EffectiveLongPressCommand)));

    public static readonly BindableProperty LongPressCommandParameterProperty =
        BindableProperty.Create(nameof(LongPressCommandParameter), typeof(object), typeof(ActionTile));

    public static readonly BindableProperty LongPressEnabledProperty =
        BindableProperty.Create(nameof(LongPressEnabled), typeof(bool), typeof(ActionTile), true,
            propertyChanged: (b, _, _) => ((ActionTile)b).OnPropertyChanged(nameof(EffectiveLongPressCommand)));

    public static readonly BindableProperty LongPressDurationProperty =
        BindableProperty.Create(nameof(LongPressDuration), typeof(int), typeof(ActionTile), 1500);

    public string Glyph 
    { 
        get => (string)GetValue(GlyphProperty); 
        set => SetValue(GlyphProperty, value);
    }

    public string Text 
    { 
        get => (string)GetValue(TextProperty); 
        set => SetValue(TextProperty, value); 
    }

    public string? SubText 
    { 
        get => (string?)GetValue(SubTextProperty); 
        set => SetValue(SubTextProperty, value); 
    }

    public bool IsActive 
    { 
        get => (bool)GetValue(IsActiveProperty); 
        set => SetValue(IsActiveProperty, value); 
    }

    public ICommand? Command 
    { 
        get => (ICommand?)GetValue(CommandProperty); 
        set => SetValue(CommandProperty, value);
    }

    public object? CommandParameter 
    { 
        get => GetValue(CommandParameterProperty); 
        set => SetValue(CommandParameterProperty, value); 
    }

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

    public ICommand? EffectiveLongPressCommand => HasLongPress ? LongPressCommand : null;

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
        TileBorder.SetDynamicResource(VisualElement.BackgroundColorProperty, active ? "Gray100" : "Gray800");
        Disc.SetDynamicResource(VisualElement.BackgroundColorProperty, active ? "Gray900" : "Gray600");
        Icon.SetDynamicResource(Label.TextColorProperty, "White");
        TitleLabel.SetDynamicResource(Label.TextColorProperty, active ? "Gray950" : "White");
        SubLabel.SetDynamicResource(Label.TextColorProperty, active ? "Gray700" : "Gray300");

        double tileFrom = TileShape.CornerRadius.TopLeft;
        double tileTo = active ? ActiveRadius : PillRadius;
        double discFrom = DiscShape.CornerRadius.TopLeft;
        double discTo = active ? DiscActiveRadius : DiscCircleRadius;

        HoldFill.Color = active ? Colors.Black : Colors.White;

        this.AbortAnimation(MorphAnimation);
        if (!animate || !IsLoaded)
        {
            TileShape.CornerRadius = new CornerRadius(tileTo);
            DiscShape.CornerRadius = new CornerRadius(discTo);
            return;
        }

        var morph = new Animation();
        morph.Add(0, 1, new Animation(v => TileShape.CornerRadius = new CornerRadius(v), tileFrom, tileTo, Easing.CubicOut));
        morph.Add(0, 1, new Animation(v => DiscShape.CornerRadius = new CornerRadius(v), discFrom, discTo, Easing.CubicOut));
        morph.Commit(this, MorphAnimation, 16, 220);
    }

    void OnTouchStatusChanged(object? sender, TouchStatusChangedEventArgs e)
    {
        switch (e.Status)
        {
            case TouchStatus.Started: BeginHold(); break;
            case TouchStatus.Completed: EndHold(completed: true); break;
            default: EndHold(completed: false); break;
        }
    }

    void BeginHold()
    {
        _longPressFired = false;
        _hold.Restart();
        HapticFeedback.Default.Perform(HapticFeedbackType.Click);

        if (!HasLongPress) return;

        HoldFill.CancelAnimations();
        HoldFill.Opacity = 0.12;
        HoldFill.ScaleX = 0;

        double start = Math.Min(HoldGraceMs / (double)LongPressDuration, 0.95);
        var fill = new Animation();
        fill.Add(start, 1, new Animation(v => HoldFill.ScaleX = v, 0, 1, Easing.Linear));
        fill.Commit(this, HoldAnimation, 16, (uint)LongPressDuration);
    }

    void OnLongPressCompleted(object? sender, EventArgs e)
    {
        if (!HasLongPress) return;
        _longPressFired = true;
        this.AbortAnimation(HoldAnimation);
        HoldFill.ScaleX = 1;
        HapticFeedback.Default.Perform(HapticFeedbackType.LongPress);
    }

    void EndHold(bool completed)
    {
        this.AbortAnimation(HoldAnimation);
        long heldMs = _hold.ElapsedMilliseconds;
        _hold.Reset();

        if (_longPressFired)
        {
            _ = HoldFill.FadeToAsync(0, 200);
            return;
        }

        _ = HoldFill.ScaleXToAsync(0, 150, Easing.CubicOut);

        if (!completed) return;
        if (LongPressCommand is not null && heldMs > HoldGraceMs) return;

        if (IsEnabled && Command?.CanExecute(CommandParameter) == true)
            Command.Execute(CommandParameter);
    }
}