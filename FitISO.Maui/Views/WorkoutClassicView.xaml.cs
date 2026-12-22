using FitISO.Maui.ViewModels;

namespace FitISO.Maui.Views;

public partial class WorkoutClassicView : BaseContentView
{
    public WorkoutClassicView()
    {
        InitializeComponent();
    }

    public void SetRestStopwatch(RestStopwatchViewModel restStopwatch)
    {
        StopwatchCard.BindingContext = restStopwatch;
    }
}