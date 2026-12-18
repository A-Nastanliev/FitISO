using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FitISO.Maui.Messages;
using FitISO.Maui.Services;
using FitISO.Services;

namespace FitISO.Maui.ViewModels
{
    public partial class FlyoutHeaderViewModel : ObservableObject,
        IRecipient<WorkoutFinishedMessage>, IRecipient<DbImportedMessage>,
        IRecipient<HeatmapWeekStartsOnMondayChangedMessage>, IRecipient<HeatmapGitHubStyleChangedMessage>
    {
        readonly WorkoutService workoutService;

        DateTime? lastWorkoutUtc;
        int currentYear;
        int currentMonth;

        [ObservableProperty]
        string lastWorkoutText = string.Empty;

        [ObservableProperty]
        HashSet<int> workoutDays = new();

        [ObservableProperty]
        int today;

        [ObservableProperty]
        int daysInMonth;

        [ObservableProperty]
        DayOfWeek firstDayOfWeek;

        [ObservableProperty]
        DayOfWeek weekStartDay;

        [ObservableProperty]
        bool useGitHubStyleLayout;

        [ObservableProperty]
        string monthName = string.Empty;

        [ObservableProperty]
        string workoutCountText = string.Empty;

        [ObservableProperty]
        bool showHeatmap;

        public FlyoutHeaderViewModel(WorkoutService workoutService, HeatmapSettingsService heatmapSettingsService)
        {
            this.workoutService = workoutService;

            weekStartDay = heatmapSettingsService.WeekStartDay;
            useGitHubStyleLayout = heatmapSettingsService.GitHubStyle;

            WeakReferenceMessenger.Default.RegisterAll(this);
        }

        [RelayCommand]
        void ToggleView() => ShowHeatmap = !ShowHeatmap;

        public async Task RefreshAsync()
        {
            var now = DateTime.Now;
            var days = await workoutService.GetWorkoutDaysInMonthAsync(now.Year, now.Month) ?? new HashSet<int>();
            var latest = await workoutService.GetWorkoutsAsync(1, null);

            lastWorkoutUtc = latest.Count > 0 ? latest[0].EndTime : null;

            ApplyMonth(now, days);
            UpdateLastWorkoutText();
        }

        void ApplyMonth(DateTime now, HashSet<int> days)
        {
            currentYear = now.Year;
            currentMonth = now.Month;

            WorkoutDays = days;
            DaysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
            Today = now.Day;
            FirstDayOfWeek = new DateTime(now.Year, now.Month, 1).DayOfWeek;
            MonthName = now.ToString("MMMM");
            WorkoutCountText = days.Count == 1 ? "1 workout" : $"{days.Count} workouts";
        }

        void UpdateLastWorkoutText()
        {
            if (lastWorkoutUtc is not DateTime utc)
            {
                LastWorkoutText = "No workouts yet";
                return;
            }

            var days = (DateTime.Today - WorkoutService.ToLocal(utc).Date).Days;

            var relative = days switch
            {
                <= 0 => "today",
                1 => "yesterday",
                < 14 => $"{days} days ago",
                < 60 => $"{days / 7} weeks ago",
                _ => $"{days / 30} months ago"
            };

            LastWorkoutText = $"Last workout · {relative}";
        }

        public void Receive(HeatmapWeekStartsOnMondayChangedMessage message)
            => WeekStartDay = message.Value ? DayOfWeek.Monday : DayOfWeek.Sunday;

        public void Receive(HeatmapGitHubStyleChangedMessage message)
            => UseGitHubStyleLayout = message.Value;

        public void Receive(WorkoutFinishedMessage message)
        {
            lastWorkoutUtc = message.Value.EndTime ?? DateTime.UtcNow;
            UpdateLastWorkoutText();

            var start = message.Value.StartTime;
            if (start is null)
                return;

            var startLocal = WorkoutService.ToLocal(start.Value);
            if (startLocal.Year != currentYear || startLocal.Month != currentMonth)
                return;

            ApplyMonth(DateTime.Now, new HashSet<int>(WorkoutDays) { startLocal.Day });
        }

        public async void Receive(DbImportedMessage message) => await RefreshAsync();
    }
}