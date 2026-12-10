using Microsoft.Maui.Controls.Handlers;
using Microsoft.Maui.Controls.Platform.Compatibility;

namespace FitISO.Maui.Platforms.Android
{
    public class AccentShellHandler : ShellHandler
    {
        protected override IShellBottomNavViewAppearanceTracker CreateBottomNavViewAppearanceTracker(ShellItem shellItem) =>
            new AccentBottomNavTracker(this, shellItem);
    }
}