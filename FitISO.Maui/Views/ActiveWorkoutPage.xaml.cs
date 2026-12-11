using System.ComponentModel;
using FitISO.Maui.ViewModels;

namespace FitISO.Maui.Views;

public partial class ActiveWorkoutPage : ContentPage
{
    readonly ActiveWorkoutViewModel viewModel;
    readonly VoiceLoggingViewModel voiceLogging;
    readonly TrainTogetherViewModel? trainTogether;

    public ActiveWorkoutPage(ActiveWorkoutViewModel activeWorkoutViewModel, VoiceLoggingViewModel voiceLoggingViewModel,
        RestStopwatchViewModel restStopwatchViewModel)
    {
        InitializeComponent();
        BindingContext = activeWorkoutViewModel;
        viewModel = activeWorkoutViewModel;

        voiceLogging = voiceLoggingViewModel;
        VoiceTile.BindingContext = voiceLogging;

        Classic.SetRestStopwatch(restStopwatchViewModel);
        PipRest.BindingContext = restStopwatchViewModel;
        WorkoutRing.SetRestStopwatch(restStopwatchViewModel);
        CompactBar.SetRestStopwatch(restStopwatchViewModel);
        Segmented.SetRestStopwatch(restStopwatchViewModel);

        trainTogether = IPlatformApplication.Current?.Services.GetService<TrainTogetherViewModel>();
        if (trainTogether is not null)
            PairTile.BindingContext = trainTogether;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        viewModel.EnsureTimerRunning();
        ActiveWorkoutState.Instance.IsActiveWorkoutPageVisible = true;

        if (trainTogether is not null)
        {
            trainTogether.PropertyChanged += OnTrainTogetherPropertyChanged;
            viewModel.HasExtraTopCard = trainTogether.IsCardVisible;
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        viewModel.Stop();
        voiceLogging.Cancel();
        ActiveWorkoutState.Instance.IsActiveWorkoutPageVisible = false;

        if (trainTogether is not null)
            trainTogether.PropertyChanged -= OnTrainTogetherPropertyChanged;
    }

    void OnTrainTogetherPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(TrainTogetherViewModel.IsCardVisible) or nameof(TrainTogetherViewModel.Status))
            viewModel.HasExtraTopCard = trainTogether!.IsCardVisible;
    }
}