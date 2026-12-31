using System.ComponentModel;

namespace FitISO.Maui.Models
{
    public interface IWorkoutDisplay : INotifyPropertyChanged
    {
        bool IsClassicLayout { get; }
        bool IsRingLayout { get; }
        bool IsCompactBarLayout { get; }
        bool IsSegmentedLayout { get; }
        bool IsLiquidLayout { get; }

        bool ShowProgressCard { get; }
        bool IsRestAreaVisible { get; }

        TimeSpan DisplayDuration { get; }
        double DisplayProgress { get; }
        int DisplayCompletedSets { get; }
        int DisplayTotalSets { get; }
        int DisplaySegmentCount { get; }

        bool PartnerRestInline { get; }
        bool ShowPartnerRestCard { get; }
        bool ShowPartnerRunningRest { get; }
        bool ShowPartnerPaused { get; }
        TimeSpan PartnerRestElapsed { get; }
    }
}