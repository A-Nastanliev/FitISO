using CommunityToolkit.Mvvm.Messaging;
using FitISO.Maui.Messages;
using FitISO.Maui.Models;
using FitISO.Maui.Resources.Styles.AccentThemes;
using FitISO.Maui.Services;
using FitISO.Maui.ViewModels;
using FitISO.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FitISO.Maui
{
    public partial class App : Application, IRecipient<DynamicAccentColorsChangedMessage>
    {
        private readonly WorkoutService _workoutService;
        private readonly AccentThemeService _accentThemeService;
        private readonly BackupSettingsViewModel _backupViewModel;
        private readonly FlyoutHeaderViewModel _flyoutHeaderViewModel;
        private readonly IActiveWorkoutProvider _activeWorkoutProvider;

        public const string DatabaseFileName = "fitiso.db3";

        public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);

        public App(WorkoutService workoutService, AccentThemeService accentThemeService, BackupSettingsViewModel backupSettingsViewModel,
            FlyoutHeaderViewModel flyoutHeaderViewModel, IActiveWorkoutProvider activeWorkoutProvider)
        {
            InitializeComponent();
            _workoutService = workoutService;
            _accentThemeService = accentThemeService;
            _backupViewModel = backupSettingsViewModel;
            _flyoutHeaderViewModel = flyoutHeaderViewModel;
            _activeWorkoutProvider = activeWorkoutProvider;

            ApplySavedAccentTheme(accentThemeService);

            WeakReferenceMessenger.Default.Register<DynamicAccentColorsChangedMessage>(this);
        }

        public void Receive(DynamicAccentColorsChangedMessage message)
        {
            if (_accentThemeService.AccentThemeName != "Dynamic")
                return;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                var existing = Application.Current!.Resources.MergedDictionaries
                    .FirstOrDefault(d => d is DynamicAccentTheme);
                if (existing != null)
                    Application.Current.Resources.MergedDictionaries.Remove(existing);

                Application.Current.Resources.MergedDictionaries.Add(new DynamicAccentTheme());
            });
        }

        private static void ApplySavedAccentTheme(AccentThemeService accentThemeService)
        {
            var theme = AccentThemeService.CreateTheme(accentThemeService.AccentThemeName);

            var existing = Application.Current.Resources.MergedDictionaries.FirstOrDefault(d => d is Default);

            if (existing != null)
                Application.Current.Resources.MergedDictionaries.Remove(existing);

            Application.Current.Resources.MergedDictionaries.Add(theme);
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell(_backupViewModel, _flyoutHeaderViewModel, _activeWorkoutProvider));

            window.Created += async (sender, args) =>
            {
                var activeWorkout = await _workoutService.GetActiveWorkoutAsync();

                if (activeWorkout != null && activeWorkout.Id != 0)
                    WeakReferenceMessenger.Default.Send(new WorkoutStartedMessage(new FitISO.Maui.Models.Workout(activeWorkout)));
            };

            return window;
        }
    }
}