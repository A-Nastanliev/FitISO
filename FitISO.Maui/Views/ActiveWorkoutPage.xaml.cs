using System.ComponentModel;
using FitISO.Maui.ViewModels;

namespace FitISO.Maui.Views;

public partial class ActiveWorkoutPage : ContentPage
{
    readonly ActiveWorkoutViewModel viewModel;
    readonly VoiceLoggingViewModel voiceLogging;
    readonly TrainTogetherViewModel trainTogether;

    bool isShowing;
    bool listNeedsRebuild;

    public ActiveWorkoutPage(ActiveWorkoutViewModel activeWorkoutViewModel, VoiceLoggingViewModel voiceLoggingViewModel,
        RestStopwatchViewModel restStopwatchViewModel)
    {
        InitializeComponent();
        BindingContext = activeWorkoutViewModel;
        viewModel = activeWorkoutViewModel;

        viewModel.PropertyChanged += OnViewModelPropertyChanged;

        voiceLogging = voiceLoggingViewModel;
        VoiceTile.BindingContext = voiceLogging;

        Classic.SetRestStopwatch(restStopwatchViewModel);
        PipRest.BindingContext = restStopwatchViewModel;
        WorkoutRing.SetRestStopwatch(restStopwatchViewModel);
        CompactBar.SetRestStopwatch(restStopwatchViewModel);
        Segmented.SetRestStopwatch(restStopwatchViewModel);
        Liquid.SetRestStopwatch(restStopwatchViewModel);
        Infinity.SetRestStopwatch(restStopwatchViewModel);

        trainTogether = IPlatformApplication.Current?.Services.GetService<TrainTogetherViewModel>();
        if (trainTogether is not null)
            PairTile.BindingContext = trainTogether;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        isShowing = true;
        if (listNeedsRebuild)
        {
            listNeedsRebuild = false;
            Dispatcher.Dispatch(RebuildWorkoutList);
        }
        Liquid.SetPageActive(true);
        Infinity.SetPageActive(true);
        viewModel.EnsureTimerRunning();

        if (trainTogether is not null)
        {
            trainTogether.PropertyChanged += OnTrainTogetherPropertyChanged;
            viewModel.HasExtraTopCard = trainTogether.IsCardVisible;
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        isShowing = false;
        Liquid.SetPageActive(false);
        Infinity.SetPageActive(false);
        viewModel.Stop();
        voiceLogging.Cancel();

        if (trainTogether is not null)
            trainTogether.PropertyChanged -= OnTrainTogetherPropertyChanged;
    }

    void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (!isShowing && e.PropertyName is nameof(ActiveWorkoutViewModel.WorkoutLayout)
            or nameof(ActiveWorkoutViewModel.ProgressCardEnabled)
            or nameof(ActiveWorkoutViewModel.RestStopwatchEnabled))
            listNeedsRebuild = true;
    }

    void RebuildWorkoutList()
    {
#if ANDROID
        if (WorkoutList.Handler?.PlatformView is AndroidX.RecyclerView.Widget.RecyclerView recycler
            && recycler.GetLayoutManager() is { } layoutManager)
        {
            var scrollState = layoutManager.OnSaveInstanceState();
            recycler.SetAdapter(recycler.GetAdapter());
            layoutManager.OnRestoreInstanceState(scrollState);
        }
#endif
    }

    void OnTrainTogetherPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(TrainTogetherViewModel.IsCardVisible) or nameof(TrainTogetherViewModel.Status))
            viewModel.HasExtraTopCard = trainTogether!.IsCardVisible;
    }
}