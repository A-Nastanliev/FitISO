using FitISO.Maui.ViewModels;

namespace FitISO.Maui.Views
{
    public partial class WorkoutLiquidView : BaseContentView
    {
        public WorkoutLiquidView()
        {
            InitializeComponent();
        }

        public void SetRestStopwatch(RestStopwatchViewModel restStopwatch)
        {
            RestTimer.BindingContext = restStopwatch;
            RestControls.BindingContext = restStopwatch;
        }

        public void SetPageActive(bool active) => Liquid.IsAnimating = active;
    }
}