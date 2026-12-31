using FitISO.Maui.Drawables;

namespace FitISO.Maui.Views
{
    public class LiquidProgressView : GraphicsView
    {
        const double DefaultWaveHeight = 10;
        static readonly TimeSpan FastFrame = TimeSpan.FromSeconds(1.0 / 60);
        static readonly TimeSpan IdleFrame = TimeSpan.FromSeconds(1.0 / 30);

        public static readonly BindableProperty ProgressProperty = BindableProperty.Create(
            nameof(Progress), typeof(double), typeof(LiquidProgressView), 0.0,
            propertyChanged: (b, _, _) => ((LiquidProgressView)b).Refresh());

        public static readonly BindableProperty IsAnimatingProperty = BindableProperty.Create(
            nameof(IsAnimating), typeof(bool), typeof(LiquidProgressView), false,
            propertyChanged: (b, _, _) => ((LiquidProgressView)b).Refresh());

        public static readonly BindableProperty LiquidColorProperty = BindableProperty.Create(
            nameof(LiquidColor), typeof(Color), typeof(LiquidProgressView), Colors.Gray,
            propertyChanged: (b, _, value) =>
            {
                var view = (LiquidProgressView)b;
                view.liquid.Color = (Color)value;
                view.Invalidate();
            });

        public static readonly BindableProperty CompleteColorProperty = BindableProperty.Create(
            nameof(CompleteColor), typeof(Color), typeof(LiquidProgressView), null,
            propertyChanged: (b, _, value) =>
            {
                var view = (LiquidProgressView)b;
                view.liquid.CompleteColor = (Color)value;
                view.Invalidate();
            });

        public static readonly BindableProperty WaveHeightProperty = BindableProperty.Create(
            nameof(WaveHeight), typeof(double), typeof(LiquidProgressView), DefaultWaveHeight,
            propertyChanged: (b, _, value) =>
            {
                var view = (LiquidProgressView)b;
                view.liquid.WaveHeight = (float)(double)value;
                view.Invalidate();
            });

        public static readonly BindableProperty IdleEnergyProperty = BindableProperty.Create(
            nameof(IdleEnergy), typeof(double), typeof(LiquidProgressView), 0.25,
            propertyChanged: (b, _, _) => ((LiquidProgressView)b).Refresh());

        public static readonly BindableProperty IdleSpeedProperty = BindableProperty.Create(
            nameof(IdleSpeed), typeof(double), typeof(LiquidProgressView), 3.0,
            propertyChanged: (b, _, _) => ((LiquidProgressView)b).Refresh());

        static readonly BindablePropertyKey IsCompletePropertyKey = BindableProperty.CreateReadOnly(
            nameof(IsComplete), typeof(bool), typeof(LiquidProgressView), false);

        public static readonly BindableProperty IsCompleteProperty = IsCompletePropertyKey.BindableProperty;

        readonly LiquidDrawable liquid = new() { WaveHeight = (float)DefaultWaveHeight };
        IDispatcherTimer timer;
        Window window;
        bool inForeground = true;
        bool powerSaving;
        int ticks;

        public double Progress
        {
            get => (double)GetValue(ProgressProperty);
            set => SetValue(ProgressProperty, value);
        }

        public bool IsAnimating
        {
            get => (bool)GetValue(IsAnimatingProperty);
            set => SetValue(IsAnimatingProperty, value);
        }

        public Color LiquidColor
        {
            get => (Color)GetValue(LiquidColorProperty);
            set => SetValue(LiquidColorProperty, value);
        }

        public Color CompleteColor
        {
            get => (Color)GetValue(CompleteColorProperty);
            set => SetValue(CompleteColorProperty, value);
        }

        public double WaveHeight
        {
            get => (double)GetValue(WaveHeightProperty);
            set => SetValue(WaveHeightProperty, value);
        }

        public double IdleEnergy
        {
            get => (double)GetValue(IdleEnergyProperty);
            set => SetValue(IdleEnergyProperty, value);
        }

        public double IdleSpeed
        {
            get => (double)GetValue(IdleSpeedProperty);
            set => SetValue(IdleSpeedProperty, value);
        }

        public bool IsComplete => (bool)GetValue(IsCompleteProperty);

        double RestingEnergy => Progress > 0 && Progress < 1 && !powerSaving ? IdleEnergy : 0;

        public LiquidProgressView()
        {
            Drawable = liquid;
            InputTransparent = true;
            Loaded += OnViewLoaded;
            Unloaded += OnViewUnloaded;
        }

        void OnViewLoaded(object sender, EventArgs e)
        {
            window = Window;
            if (window is not null)
            {
                window.Stopped += OnWindowStopped;
                window.Resumed += OnWindowResumed;
            }

            inForeground = true;
            Refresh();
        }

        void OnViewUnloaded(object sender, EventArgs e)
        {
            timer?.Stop();

            if (window is null) return;

            window.Stopped -= OnWindowStopped;
            window.Resumed -= OnWindowResumed;
            window = null;
        }

        void OnWindowStopped(object sender, EventArgs e)
        {
            inForeground = false;
            Refresh();
        }

        void OnWindowResumed(object sender, EventArgs e)
        {
            inForeground = true;
            Refresh();
        }

        void Refresh()
        {
            powerSaving = IsPowerSaving();

            if (!IsLoaded || !IsAnimating || !inForeground)
            {
                timer?.Stop();
                liquid.Level = Progress;
                liquid.Velocity = 0;
                liquid.Energy = RestingEnergy;
                Redraw();
                return;
            }

            if (timer is null)
            {
                timer = Dispatcher.CreateTimer();
                timer.Tick += OnTick;
            }

            timer.Interval = FastFrame;
            timer.Start();
        }

        void Redraw()
        {
            liquid.IsComplete = Progress >= 1 && liquid.Level >= 0.99;
            SetValue(IsCompletePropertyKey, liquid.IsComplete);
            Invalidate();
        }

        void OnTick(object sender, EventArgs e)
        {
            if (++ticks % 60 == 0)
                powerSaving = IsPowerSaving();

            if (!IsShown())
            {
                timer.Interval = IdleFrame;
                return;
            }

            var step = timer.Interval.TotalSeconds;
            var distance = Progress - liquid.Level;

            liquid.Velocity += (distance * 60 - liquid.Velocity * 7) * step;
            liquid.Level += liquid.Velocity * step;

            var push = Math.Min(1, Math.Abs(liquid.Velocity) * 3);
            var resting = RestingEnergy;

            liquid.Energy = Math.Max(Math.Max(liquid.Energy * Math.Pow(0.97, step * 60), push), resting);
            liquid.Phase += (IdleSpeed + 6 * push) * step;

            var settled = Math.Abs(distance) < 0.001
                && Math.Abs(liquid.Velocity) < 0.005
                && liquid.Energy <= resting + 0.02;

            if (settled)
            {
                liquid.Level = Progress;
                liquid.Velocity = 0;
                liquid.Energy = resting;

                if (resting == 0)
                    timer.Stop();
            }

            timer.Interval = settled ? IdleFrame : FastFrame;
            Redraw();
        }

        bool IsShown()
        {
            for (Element element = this; element is VisualElement visual; element = element.Parent)
            {
                if (!visual.IsVisible)
                    return false;
            }

            return true;
        }

        static bool IsPowerSaving()
        {
#if ANDROID
            var power = global::Android.App.Application.Context
                .GetSystemService(global::Android.Content.Context.PowerService) as global::Android.OS.PowerManager;
            return power?.IsPowerSaveMode == true;
#else
            return false;
#endif
        }
    }
}