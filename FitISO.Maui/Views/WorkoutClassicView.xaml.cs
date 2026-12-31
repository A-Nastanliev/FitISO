using FitISO.Maui.Models;
using FitISO.Maui.ViewModels;

namespace FitISO.Maui.Views;

public partial class WorkoutClassicView : BaseContentView
{
    public WorkoutClassicView()
    {
        InitializeComponent();
    }

    public void SetRestStopwatch(IRestStopwatch restStopwatch)
    {
        if (restStopwatch is RestStopwatchViewModel)
            StopwatchCard.BindingContext = restStopwatch;
        else
            PartnerStopwatchCard.BindingContext = restStopwatch;
    }
}