using Android.Content.Res;
using Google.Android.Material.BottomNavigation;
using Microsoft.Maui.Controls.Platform.Compatibility;

namespace FitISO.Maui.Platforms.Android
{
    public class AccentBottomNavTracker : ShellBottomNavViewAppearanceTracker
    {
        public AccentBottomNavTracker(IShellContext context, ShellItem shellItem) : base(context, shellItem) { }

        public override void SetAppearance(BottomNavigationView bottomView, IShellAppearanceElement appearance)
        {
            base.SetAppearance(bottomView, appearance);
            ApplyIndicator(bottomView);
        }

        public override void ResetAppearance(BottomNavigationView bottomView)
        {
            base.ResetAppearance(bottomView);
            ApplyIndicator(bottomView);
        }

        static void ApplyIndicator(BottomNavigationView bottomView) =>
            bottomView.ItemActiveIndicatorColor = ColorStateList.ValueOf(AccentColors.Get("Gray700"));
    }
}