using FitISO.Maui.Models;
using FitISO.Maui.ViewModels;

namespace FitISO.Maui.Views
{
    public partial class WorkoutLiquidView : BaseContentView
    {
        public WorkoutLiquidView()
        {
            InitializeComponent();
        }

        public void SetRestStopwatch(IRestStopwatch restStopwatch)
        {
            RestStopwatch.BindingContext = restStopwatch;

            if (restStopwatch is RestStopwatchViewModel)
                RestControls.BindingContext = restStopwatch;
        }

        public void SetPageActive(bool active) => Liquid.IsAnimating = active;
    }
}