using FitISO.Maui.Models;
using FitISO.Maui.ViewModels;

namespace FitISO.Maui.Views
{
    public partial class WorkoutCompactBarView : BaseContentView
    {
        public WorkoutCompactBarView()
        {
            InitializeComponent();
        }

        public void SetRestStopwatch(IRestStopwatch restStopwatch)
        {
            RestStopwatch.BindingContext = restStopwatch;

            if (restStopwatch is RestStopwatchViewModel)
                RestControls.BindingContext = restStopwatch;
        }
    }
}