using FitISO.Maui.Drawables;

namespace FitISO.Maui.Views
{
    public class InfinityProgressView : GraphicsView
    {
        public static readonly BindableProperty ThicknessProperty = Create(nameof(Thickness), typeof(double), 10d);
        public static readonly BindableProperty LapSecondsProperty = Create(nameof(LapSeconds), typeof(double), 4d);
        public static readonly BindableProperty ProgressProperty = Create(nameof(Progress), typeof(double), 0d);
        public static readonly BindableProperty IsAnimatingProperty = Create(nameof(IsAnimating), typeof(bool), false);
        public static readonly BindableProperty TrackColorProperty = Create(nameof(TrackColor), typeof(Color), Colors.DimGray);
        public static readonly BindableProperty FillColorProperty = Create(nameof(FillColor), typeof(Color), Colors.LightGray);
        public static readonly BindableProperty CompleteColorProperty = Create(nameof(CompleteColor), typeof(Color), Colors.White);

        static BindableProperty Create(string name, Type type, object value) =>
            BindableProperty.Create(name, type, typeof(InfinityProgressView), value,
                propertyChanged: (b, _, _) => ((InfinityProgressView)b).Refresh());

        public double Thickness { get => (double)GetValue(ThicknessProperty); set => SetValue(ThicknessProperty, value); }
        public double LapSeconds { get => (double)GetValue(LapSecondsProperty); set => SetValue(LapSecondsProperty, value); }
        public double Progress { get => (double)GetValue(ProgressProperty); set => SetValue(ProgressProperty, value); }
        public bool IsAnimating { get => (bool)GetValue(IsAnimatingProperty); set => SetValue(IsAnimatingProperty, value); }
        public Color TrackColor { get => (Color)GetValue(TrackColorProperty); set => SetValue(TrackColorProperty, value); }
        public Color FillColor { get => (Color)GetValue(FillColorProperty); set => SetValue(FillColorProperty, value); }
        public Color CompleteColor { get => (Color)GetValue(CompleteColorProperty); set => SetValue(CompleteColorProperty, value); }

        readonly InfinityDrawable drawable = new();
        IDispatcherTimer? timer;
        Window? window;
        bool inForeground = true;
        double shown, phase;

        public InfinityProgressView()
        {
            Drawable = drawable;
            InputTransparent = true;
            Loaded += (_, _) =>
            {
                window = Window;
                if (window is not null)
                {
                    window.Stopped += OnStopped;
                    window.Resumed += OnResumed;
                }
                inForeground = true;
                Refresh();
            };
            Unloaded += (_, _) =>
            {
                timer?.Stop();
                if (window is null) return;
                window.Stopped -= OnStopped;
                window.Resumed -= OnResumed;
                window = null;
            };
        }

        void OnStopped(object? sender, EventArgs e) { inForeground = false; Refresh(); }
        void OnResumed(object? sender, EventArgs e) { inForeground = true; Refresh(); }

        protected override void OnPropertyChanged(string? propertyName = null)
        {
            base.OnPropertyChanged(propertyName);
            if (propertyName == nameof(IsVisible)) Refresh();
        }

        void Refresh()
        {
            bool run = IsLoaded && IsAnimating && IsVisible && inForeground && (Progress > 0 || shown > 0.001);
            if (!run)
            {
                timer?.Stop();
                shown = Progress;
            }
            else
            {
                if (timer is null)
                {
                    timer = Dispatcher.CreateTimer();
                    timer.Interval = TimeSpan.FromSeconds(1.0 / 30);
                    timer.Tick += (_, _) => Tick();
                }
                timer.Start();
            }
            Redraw();
        }

        void Tick()
        {
            double step = timer!.Interval.TotalSeconds;
            shown += (Progress - shown) * Math.Min(1, step * 8);
            if (LapSeconds > 0) phase = (phase + step / LapSeconds) % 1;
            if (Progress <= 0 && shown <= 0.001) Refresh();
            else Redraw();
        }

        void Redraw()
        {
            drawable.Level = shown;
            drawable.Phase = phase;
            drawable.IsComplete = Progress >= 1 && shown > 0.99;
            drawable.Thickness = (float)Thickness;
            drawable.TrackColor = TrackColor;
            drawable.FillColor = FillColor;
            drawable.CompleteColor = CompleteColor;
            Invalidate();
        }
    }
}