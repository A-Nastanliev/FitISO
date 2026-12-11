using CommunityToolkit.Mvvm.ComponentModel;
using FitISO.Maui.Models;
using FitISO.Maui.Services;
using FitISO.Maui.Views;
using FitISO.Sharing.Session;
using FitISO.Sharing.Snapshots;
using System.ComponentModel;

namespace FitISO.Maui.ViewModels
{
    public partial class PartnerWorkoutViewModel : ObservableObject, IWorkoutDisplay
    {
        readonly PartnerSessionCoordinator coordinator;
        readonly WorkoutSettingsService settings;

        IDispatcherTimer? timer;
        WorkoutSnapshot? partnerSnapshot;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotInPipMode), nameof(ShowTopCards),
            nameof(ShowProgressCard), nameof(ShowPartnerList))]
        bool isInPipMode;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(DisplayDuration))]
        TimeSpan partnerDuration;

        [ObservableProperty]
        TimeSpan partnerRestElapsed;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(DisplayProgress))]
        double partnerProgress;

        [ObservableProperty]
        string partnerWorkoutName = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(DisplayCompletedSets))]
        int partnerCompletedSets;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(DisplayTotalSets), nameof(DisplaySegmentCount))]
        int partnerTotalSets;

        public WorkoutSnapshot? PartnerSnapshot => partnerSnapshot;

        WorkoutLayout EffectiveLayout =>
            partnerSnapshot?.Display is { } d && Enum.IsDefined(typeof(WorkoutLayout), d.Layout)
                ? (WorkoutLayout)d.Layout
                : settings.WorkoutLayout;

        bool EffectiveProgressCardEnabled =>
            partnerSnapshot?.Display is { } d ? d.ProgressCardEnabled : settings.ProgressCardEnabled;

        bool EffectiveRestStopwatchEnabled =>
            partnerSnapshot?.Display is { } d ? d.RestStopwatchEnabled : settings.RestStopwatchEnabled;

        public bool IsClassicLayout => EffectiveLayout == WorkoutLayout.Classic;
        public bool IsRingLayout => EffectiveLayout == WorkoutLayout.Ring;
        public bool IsCompactBarLayout => EffectiveLayout == WorkoutLayout.CompactBar;
        public bool IsSegmentedLayout => EffectiveLayout == WorkoutLayout.Segmented;

        public bool IsRestStopwatchVisible => false;
        public bool IsRestAreaVisible => EffectiveRestStopwatchEnabled;

        public bool IsNotInPipMode => !IsInPipMode;
        public bool ShowTopCards => !IsInPipMode;
        public bool ShowProgressCard => EffectiveProgressCardEnabled && !IsInPipMode;
        public bool ShowPartnerList => !IsInPipMode;

        public int DisplayCompletedSets => PartnerCompletedSets;
        public int DisplayTotalSets => PartnerTotalSets;
        public int DisplaySegmentCount => Math.Max(1, DisplayTotalSets);
        public TimeSpan DisplayDuration => PartnerDuration;
        public double DisplayProgress => PartnerProgress;

        public bool PartnerRestActive => partnerSnapshot?.Rest.StartTimeUtc is not null;
        bool PartnerRestPaused => PartnerRestActive && partnerSnapshot!.Rest.IsStopped;

        public bool ShowPartnerRestCard => PartnerRestActive && IsClassicLayout && EffectiveRestStopwatchEnabled;
        public bool PartnerRestInline => !IsClassicLayout && EffectiveRestStopwatchEnabled;
        public bool ShowPartnerRunningRest => PartnerRestActive && !PartnerRestPaused;
        public bool ShowPartnerPaused => PartnerRestPaused;

        public PartnerWorkoutViewModel(PartnerSessionCoordinator coordinator, WorkoutSettingsService settings)
        {
            this.coordinator = coordinator;
            this.settings = settings;
        }

        public void Activate()
        {
            Deactivate();

            ActiveWorkoutState.Instance.PropertyChanged += OnActiveWorkoutStateChanged;
            IsInPipMode = ActiveWorkoutState.Instance.IsInPipMode;
            ActiveWorkoutState.Instance.IsViewingPartner = true;

            coordinator.PartnerUpdated += OnPartnerUpdated;
            ApplySnapshot(coordinator.PartnerSnapshot);

            timer = Application.Current!.Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += OnTimerTick;
            timer.Start();
        }

        public void Deactivate()
        {
            if (timer is not null)
            {
                timer.Stop();
                timer.Tick -= OnTimerTick;
                timer = null;
            }

            coordinator.PartnerUpdated -= OnPartnerUpdated;
            ActiveWorkoutState.Instance.PropertyChanged -= OnActiveWorkoutStateChanged;
            ActiveWorkoutState.Instance.IsViewingPartner = false;
        }

        void OnTimerTick(object? sender, EventArgs e) => RefreshPartnerTimes();

        void OnPartnerUpdated(object? sender, EventArgs e) =>
            MainThread.BeginInvokeOnMainThread(() => ApplySnapshot(coordinator.PartnerSnapshot));

        void OnActiveWorkoutStateChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ActiveWorkoutState.IsInPipMode))
                IsInPipMode = ActiveWorkoutState.Instance.IsInPipMode;
        }

        void ApplySnapshot(WorkoutSnapshot? snapshot)
        {
            partnerSnapshot = snapshot;

            PartnerWorkoutName = snapshot?.Name ?? string.Empty;

            int total = snapshot?.Exercises.Sum(e => e.Sets.Count) ?? 0;
            int done = snapshot?.Exercises.Sum(e => e.Sets.Count(s => s.IsComplete)) ?? 0;
            PartnerTotalSets = total;
            PartnerCompletedSets = done;
            PartnerProgress = total == 0 ? 0 : (double)done / total;

            RefreshPartnerTimes();
            RaiseSnapshotDependentChanged();
        }

        void RefreshPartnerTimes()
        {
            var p = partnerSnapshot;
            if (p is null)
            {
                PartnerDuration = default;
                PartnerRestElapsed = default;
                return;
            }

            var now = DateTime.UtcNow;

            if (p.StartTimeUtc is DateTime start)
                PartnerDuration = p.EndTimeUtc is DateTime end
                    ? end - start
                    : now - coordinator.PartnerTimeToLocal(start);

            if (p.Rest.StartTimeUtc is DateTime rest)
                PartnerRestElapsed = now - coordinator.PartnerTimeToLocal(rest);
        }

        void RaiseSnapshotDependentChanged()
        {
            OnPropertyChanged(nameof(PartnerSnapshot));
            OnPropertyChanged(nameof(IsClassicLayout));
            OnPropertyChanged(nameof(IsRingLayout));
            OnPropertyChanged(nameof(IsCompactBarLayout));
            OnPropertyChanged(nameof(IsSegmentedLayout));
            OnPropertyChanged(nameof(ShowProgressCard));
            OnPropertyChanged(nameof(IsRestAreaVisible));
            OnPropertyChanged(nameof(PartnerRestInline));
            OnPropertyChanged(nameof(PartnerRestActive));
            OnPropertyChanged(nameof(ShowPartnerRestCard));
            OnPropertyChanged(nameof(ShowPartnerRunningRest));
            OnPropertyChanged(nameof(ShowPartnerPaused));
            OnPropertyChanged(nameof(DisplayDuration));
            OnPropertyChanged(nameof(DisplayProgress));
            OnPropertyChanged(nameof(DisplayCompletedSets));
            OnPropertyChanged(nameof(DisplayTotalSets));
            OnPropertyChanged(nameof(DisplaySegmentCount));
        }
    }
}