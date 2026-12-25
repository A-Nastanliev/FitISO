using Android.Graphics.Drawables;
using Google.Android.Material.AppBar;
using Microsoft.Maui.Controls.Platform.Compatibility;
using AToolbar = AndroidX.AppCompat.Widget.Toolbar;

namespace FitISO.Maui.Platforms.Android
{
    public class AccentToolbarAppearanceTracker : ShellToolbarAppearanceTracker
    {
        public AccentToolbarAppearanceTracker(IShellContext context) : base(context) { }

        public override void SetAppearance(AToolbar toolbar, IShellToolbarTracker toolbarTracker, ShellAppearance appearance)
        {
            base.SetAppearance(toolbar, toolbarTracker, appearance);
            ApplyAppBar(toolbar);
        }

        public override void ResetAppearance(AToolbar toolbar, IShellToolbarTracker toolbarTracker)
        {
            base.ResetAppearance(toolbar, toolbarTracker);
            ApplyAppBar(toolbar);
        }

        static void ApplyAppBar(AToolbar toolbar)
        {
            if (toolbar.Parent is not AppBarLayout appBar)
                return;

            var color = AccentColors.Get("Gray950");

            appBar.LiftOnScroll = false;
            appBar.SetLifted(false);
            appBar.Background = new ColorDrawable(color);
            appBar.StatusBarForeground = new ColorDrawable(color);
        }
    }
}