using CommunityToolkit.Mvvm.ComponentModel;
using FitISO.Maui.Models;

namespace FitISO.Maui.ViewModels
{
    public partial class PartnerRestStopwatch : ObservableObject, IRestStopwatch
    {
        [ObservableProperty]
        bool isEnabled;

        [ObservableProperty]
        TimeSpan elapsed;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ShowStart), nameof(ShowRunning), nameof(ShowStopped))]
        bool isActive;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ShowRunning), nameof(ShowStopped))]
        bool isPaused;

        public bool ShowStart => !IsActive;
        public bool ShowRunning => IsActive && !IsPaused;
        public bool ShowStopped => IsActive && IsPaused;
    }
}