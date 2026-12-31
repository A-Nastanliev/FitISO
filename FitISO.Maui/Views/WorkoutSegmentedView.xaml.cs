using CommunityToolkit.Maui.Behaviors;
using FitISO.Maui.Models;
using FitISO.Maui.ViewModels;

namespace FitISO.Maui.Views
{
    public partial class WorkoutSegmentedView : BaseContentView
    {
        public WorkoutSegmentedView()
        {
            InitializeComponent();
        }

        public void SetRestStopwatch(IRestStopwatch restStopwatch)
        {
            RestTile.BindingContext = restStopwatch;

            if (restStopwatch is not RestStopwatchViewModel stopwatch) return;

            RestTile.Behaviors.Add(new TouchBehavior
            {
                Command = stopwatch.ToggleCommand,
                LongPressCommand = stopwatch.ResetCommand,
                LongPressDuration = 600
            });
        }
    }
}