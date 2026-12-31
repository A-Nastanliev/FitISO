using System.ComponentModel;

namespace FitISO.Maui.Models
{
    public interface IWorkoutDisplay : INotifyPropertyChanged
    {
        WorkoutLayout WorkoutLayout { get; }
        bool ShowProgressCard { get; }
        bool IsRestAreaVisible { get; }
        TimeSpan Duration { get; }
        double Progress { get; }
        int CompletedSets { get; }
        int TotalSets { get; }
        int SegmentCount { get; }
    }
}