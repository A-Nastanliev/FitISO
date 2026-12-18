using FitISO.Maui.ViewModels;
using FitISO.Maui.Views;
using System.ComponentModel;

namespace FitISO.Maui
{
    public partial class AppShell : Shell
    {
        public static string? PendingRoute { get; set; }

        public AppShell(BackupSettingsViewModel backup, FlyoutHeaderViewModel flyoutHeader)
        {
            InitializeComponent();
#if ANDROID
            FlyoutBackgroundColor = Colors.Transparent;
#endif

            BackupFooter.BindingContext = backup;
            HeaderSection.BindingContext = flyoutHeader;
            _ = flyoutHeader.RefreshAsync();

            PropertyChanged += OnShellPropertyChanged;

            Routing.RegisterRoute(nameof(WorkoutFormPage), typeof(WorkoutFormPage));
            Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
            Routing.RegisterRoute(nameof(ExercisesPage), typeof(ExercisesPage));
            Routing.RegisterRoute(nameof(PartnerWorkoutPage), typeof(PartnerWorkoutPage));

            if (PendingRoute is { } route)
            {
                PendingRoute = null;

                var target = ((TabBar)Items[0]).Items.FirstOrDefault(t => t.Route == route);
                if (target is not null)
                {
                    CurrentItem = target;
                }
            }
        }

        private async void OnSettingsClicked(object? sender, EventArgs e) => await GoToFromFlyoutAsync(nameof(SettingsPage));
        private async void OnExercisesClicked(object? sender, EventArgs e) => await GoToFromFlyoutAsync(nameof(ExercisesPage));

        private async Task GoToFromFlyoutAsync(string route)
        {
            FlyoutIsPresented = false;
            await GoToAsync(route);
        }

        private void OnShellPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(FlyoutIsPresented))
                HeaderSection.OnFlyoutPresentedChanged(FlyoutIsPresented);
        }
    }
}
