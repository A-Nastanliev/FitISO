using FitISO.Maui.Rendering;
using FitISO.Maui.ViewModels;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using System.ComponentModel;

namespace FitISO.Maui.Views
{
    public partial class FlyoutHeaderView : ContentView
    {
        const string SwapAnimationName = "FlyoutHeaderSwap";
        const double FullSwapDuration = 260;
        const double SlideDistance = 10;

        public static readonly BindableProperty WorkoutColorProperty = BindableProperty.Create(
            nameof(WorkoutColor), typeof(Color), typeof(FlyoutHeaderView), Colors.Transparent,
            propertyChanged: OnCanvasColorChanged);

        public static readonly BindableProperty RestColorProperty = BindableProperty.Create(
            nameof(RestColor), typeof(Color), typeof(FlyoutHeaderView), Colors.Transparent,
            propertyChanged: OnCanvasColorChanged);

        public Color WorkoutColor
        {
            get => (Color)GetValue(WorkoutColorProperty);
            set => SetValue(WorkoutColorProperty, value);
        }

        public Color RestColor
        {
            get => (Color)GetValue(RestColorProperty);
            set => SetValue(RestColorProperty, value);
        }

        static void OnCanvasColorChanged(BindableObject bindable, object oldValue, object newValue)
            => ((FlyoutHeaderView)bindable).MiniHeatmapCanvas?.InvalidateSurface();

        FlyoutHeaderViewModel? viewModel;

        double heatmapAmount;
        double measuredWidth;
        double lastWorkoutHeight;
        double heatmapHeight;

        double Target => viewModel?.ShowHeatmap == true ? 1 : 0;

        public FlyoutHeaderView()
        {
            InitializeComponent();

            Apply(0);

            SwapHost.SizeChanged += OnSwapHostSizeChanged;
        }

        public void OnFlyoutPresentedChanged(bool presented)
        {
            if (presented)
            {
                MiniHeatmapCanvas.InvalidateSurface();
                _ = viewModel?.RefreshAsync();
            }
            else
            {
                this.AbortAnimation(SwapAnimationName);
                Apply(Target);
            }
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            if (viewModel is not null)
                viewModel.PropertyChanged -= OnViewModelPropertyChanged;

            viewModel = BindingContext as FlyoutHeaderViewModel;

            if (viewModel is not null)
                viewModel.PropertyChanged += OnViewModelPropertyChanged;

            MeasurePanels();
            Apply(Target);
            MiniHeatmapCanvas.InvalidateSurface();
        }

        void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(FlyoutHeaderViewModel.ShowHeatmap):
                    AnimateTo(Target);
                    break;

                case nameof(FlyoutHeaderViewModel.WorkoutDays):
                case nameof(FlyoutHeaderViewModel.Today):
                case nameof(FlyoutHeaderViewModel.DaysInMonth):
                case nameof(FlyoutHeaderViewModel.FirstDayOfWeek):
                case nameof(FlyoutHeaderViewModel.WeekStartDay):
                case nameof(FlyoutHeaderViewModel.UseGitHubStyleLayout):
                    MiniHeatmapCanvas.InvalidateSurface();
                    break;
            }
        }

        void OnPaintSurface(object? sender, SKPaintSurfaceEventArgs e)
        {
            var canvas = e.Surface.Canvas;
            canvas.Clear(SKColors.Transparent);

            if (viewModel is null)
                return;

            var workout = WorkoutColor.ToSKColor();
            var rest = RestColor.ToSKColor();

            HeatmapChartDrawer.Draw(canvas, viewModel.WorkoutDays, viewModel.Today, viewModel.DaysInMonth,
                viewModel.FirstDayOfWeek, viewModel.WeekStartDay, viewModel.UseGitHubStyleLayout,
                workout, rest, rest.WithAlpha(110),
                e.Info.Width, e.Info.Height);
        }

        void OnSwapHostSizeChanged(object? sender, EventArgs e)
        {
            if (SwapHost.Width <= 0 || Math.Abs(SwapHost.Width - measuredWidth) < 0.5)
                return;

            measuredWidth = SwapHost.Width;
            MeasurePanels();
            Apply(heatmapAmount);
        }

        void AnimateTo(double target)
        {
            this.AbortAnimation(SwapAnimationName);
            MeasurePanels();

            var start = heatmapAmount;
            if (Math.Abs(target - start) < 0.001)
            {
                Apply(target);
                return;
            }

            var duration = (uint)Math.Max(1, FullSwapDuration * Math.Abs(target - start));

            new Animation(value => Apply(value), start, target, Easing.CubicOut)
                .Commit(this, SwapAnimationName, 16, duration, finished: (_, _) => Apply(target));
        }

        void Apply(double amount)
        {
            heatmapAmount = amount;
            var inverse = 1 - amount;

            LastWorkoutPanel.Opacity = inverse;
            LastWorkoutPanel.TranslationY = -SlideDistance * amount;

            HeatmapPanel.Opacity = amount;
            HeatmapPanel.TranslationY = SlideDistance * inverse;

            if (measuredWidth > 0)
                SwapHost.HeightRequest = lastWorkoutHeight + (heatmapHeight - lastWorkoutHeight) * amount;
        }

        void MeasurePanels()
        {
            if (measuredWidth <= 0)
                return;

            lastWorkoutHeight = ((IView)LastWorkoutPanel).Measure(measuredWidth, double.PositiveInfinity).Height;
            heatmapHeight = ((IView)HeatmapPanel).Measure(measuredWidth, double.PositiveInfinity).Height;
        }
    }
}