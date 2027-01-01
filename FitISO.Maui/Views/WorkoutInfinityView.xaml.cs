using CommunityToolkit.Maui.Behaviors;
using FitISO.Maui.Models;
using FitISO.Maui.ViewModels;

namespace FitISO.Maui.Views
{
    public partial class WorkoutInfinityView : BaseContentView
    {
        bool pageActive;

        public WorkoutInfinityView()
        {
            InitializeComponent();
        }

        public void SetRestStopwatch(IRestStopwatch restStopwatch)
        {
            RestStopwatch.BindingContext = restStopwatch;
            RestStopwatch.Behaviors.Clear();

            if (restStopwatch is RestStopwatchViewModel stopwatch)
                RestStopwatch.Behaviors.Add(new TouchBehavior
                {
                    Command = stopwatch.ToggleCommand,
                    LongPressCommand = stopwatch.ResetCommand,
                    PressedScale = 0.94
                });
        }

        public void SetPageActive(bool active)
        {
            pageActive = active;
            Loop.IsAnimating = pageActive && IsVisible;
        }

        protected override void OnPropertyChanged(string? propertyName = null)
        {
            base.OnPropertyChanged(propertyName);
            if (propertyName == nameof(IsVisible) && Loop is not null)
                Loop.IsAnimating = pageActive && IsVisible;
        }
    }
}