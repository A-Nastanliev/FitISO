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

            if (partnerWorkout is not null)
            {
                BindingContext = partnerWorkout;

                Classic.SetRestStopwatch(partnerWorkout.RestStopwatch);
                WorkoutRing.SetRestStopwatch(partnerWorkout.RestStopwatch);
                CompactBar.SetRestStopwatch(partnerWorkout.RestStopwatch);
                Segmented.SetRestStopwatch(partnerWorkout.RestStopwatch);
                Liquid.SetRestStopwatch(partnerWorkout.RestStopwatch);
                Infinity.SetRestStopwatch(partnerWorkout.RestStopwatch);
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            Liquid.SetPageActive(true);
            Infinity.SetPageActive(true);
            partnerWorkout?.Activate();

            if (trainTogether is not null)
                trainTogether.PropertyChanged += OnTrainTogetherChanged;
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            Liquid.SetPageActive(false);
            Infinity.SetPageActive(false);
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