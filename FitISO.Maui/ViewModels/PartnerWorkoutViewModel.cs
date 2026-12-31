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
        TimeSpan duration;

        [ObservableProperty]
        double progress;

        [ObservableProperty]
        string partnerWorkoutName = string.Empty;

        [ObservableProperty]
        int completedSets;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(SegmentCount))]
        int totalSets;

        public int SegmentCount => Math.Max(1, TotalSets);
        public PartnerRestStopwatch RestStopwatch { get; } = new();

        public WorkoutSnapshot? PartnerSnapshot => partnerSnapshot;

        public WorkoutLayout WorkoutLayout =>
            partnerSnapshot?.Display is { } d && Enum.IsDefined(typeof(WorkoutLayout), d.Layout)
                ? (WorkoutLayout)d.Layout
                : settings.WorkoutLayout;

        bool EffectiveProgressCardEnabled =>
            partnerSnapshot?.Display is { } d ? d.ProgressCardEnabled : settings.ProgressCardEnabled;

        bool EffectiveRestStopwatchEnabled =>
            partnerSnapshot?.Display is { } d ? d.RestStopwatchEnabled : settings.RestStopwatchEnabled;

        public bool IsRestAreaVisible => EffectiveRestStopwatchEnabled;
        public bool ShowProgressCard => EffectiveProgressCardEnabled;

        public PartnerWorkoutViewModel(PartnerSessionCoordinator coordinator, WorkoutSettingsService settings)
        {
            this.coordinator = coordinator;
            this.settings = settings;
        }

        public void Activate()
        {
            Deactivate();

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
        }

        void OnTimerTick(object? sender, EventArgs e) => RefreshPartnerTimes();

        void OnPartnerUpdated(object? sender, EventArgs e) =>
            MainThread.BeginInvokeOnMainThread(() => ApplySnapshot(coordinator.PartnerSnapshot));

        void ApplySnapshot(WorkoutSnapshot? snapshot)
        {
            partnerSnapshot = snapshot;

            PartnerWorkoutName = snapshot?.Name ?? string.Empty;

            int total = snapshot?.Exercises.Sum(e => e.Sets.Count) ?? 0;
            int done = snapshot?.Exercises.Sum(e => e.Sets.Count(s => s.IsComplete)) ?? 0;
            TotalSets = total;
            CompletedSets = done;
            Progress = total == 0 ? 0 : (double)done / total;

            RestStopwatch.IsEnabled = EffectiveRestStopwatchEnabled;
            RestStopwatch.IsActive = snapshot?.Rest.StartTimeUtc is not null;
            RestStopwatch.IsPaused = snapshot?.Rest.IsStopped ?? false;

            RefreshPartnerTimes();
            RaiseSnapshotDependentChanged();
        }

        void RefreshPartnerTimes()
        {
            var p = partnerSnapshot;
            if (p is null)
            {
                Duration = default;
                RestStopwatch.Elapsed = default;
                return;
            }

            var now = DateTime.UtcNow;

            if (p.StartTimeUtc is DateTime start)
                Duration = p.EndTimeUtc is DateTime end
                    ? end - start
                    : now - coordinator.PartnerTimeToLocal(start);

            if (p.Rest.StartTimeUtc is DateTime rest)
                RestStopwatch.Elapsed = now - coordinator.PartnerTimeToLocal(rest);
        }

        void RaiseSnapshotDependentChanged()
        {
            OnPropertyChanged(nameof(PartnerSnapshot));
            OnPropertyChanged(nameof(WorkoutLayout));
            OnPropertyChanged(nameof(ShowProgressCard));
            OnPropertyChanged(nameof(IsRestAreaVisible));
        }
    }
}