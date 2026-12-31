using System.ComponentModel;

namespace FitISO.Maui.Models
{
    public interface IRestStopwatch : INotifyPropertyChanged
    {
        bool IsEnabled { get; }
        TimeSpan Elapsed { get; }
        bool ShowStart { get; }
        bool ShowRunning { get; }
        bool ShowStopped { get; }
    }
}
