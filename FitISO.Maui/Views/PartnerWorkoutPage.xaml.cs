using FitISO.Maui.ViewModels;
using System.ComponentModel;

namespace FitISO.Maui.Views
{
    public partial class PartnerWorkoutPage : ContentPage
    {
        readonly TrainTogetherViewModel trainTogether;
        readonly PartnerWorkoutViewModel partnerWorkout;

        public PartnerWorkoutPage()
        {
            InitializeComponent();

            var services = IPlatformApplication.Current?.Services;
            trainTogether = services?.GetService<TrainTogetherViewModel>();
            partnerWorkout = services?.GetService<PartnerWorkoutViewModel>();
            var restStopwatch = services?.GetService<RestStopwatchViewModel>();

            if (partnerWorkout is not null)
                BindingContext = partnerWorkout;

            if (restStopwatch is not null)
            {
                Classic.SetRestStopwatch(restStopwatch);
                WorkoutRing.SetRestStopwatch(restStopwatch);
                CompactBar.SetRestStopwatch(restStopwatch);
                Segmented.SetRestStopwatch(restStopwatch);
                Liquid.SetRestStopwatch(restStopwatch);
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            Liquid.SetPageActive(true);
            partnerWorkout?.Activate();

            if (trainTogether is not null)
                trainTogether.PropertyChanged += OnTrainTogetherChanged;
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            Liquid.SetPageActive(false);
            partnerWorkout?.Deactivate();

            if (trainTogether is not null)
                trainTogether.PropertyChanged -= OnTrainTogetherChanged;
        }

        void OnTrainTogetherChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(TrainTogetherViewModel.Status)) return;

            if (trainTogether?.Status is TrainTogetherStatus.PartnerEnded
                or TrainTogetherStatus.Off
                or TrainTogetherStatus.ConnectionLost)
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await Shell.Current.GoToAsync("..");
                });
            }
        }
    }
}