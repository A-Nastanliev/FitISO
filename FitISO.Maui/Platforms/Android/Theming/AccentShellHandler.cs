using AndroidX.CoordinatorLayout.Widget;
using AndroidX.DrawerLayout.Widget;
using Microsoft.Maui.Controls.Handlers;
using Microsoft.Maui.Controls.Platform.Compatibility;
using AndroidX.Core.View;
using AView = global::Android.Views.View;
using AViewGroup = global::Android.Views.ViewGroup;

namespace FitISO.Maui.Platforms.Android
{
    public class AccentShellHandler : ShellHandler
    {
        private const float FlyoutCornerRadiusDp = 28f;

        static AccentShellHandler()
        {
            Mapper.AppendToMapping("RoundedFlyout", (handler, _) =>
            {
                if (handler.PlatformView is AView root && FindDrawer(root) is { } drawer)
                {
                    drawer.Post(() => ApplyRoundedCorners(drawer));
                    drawer.LayoutChange += (_, _) => ApplyRoundedCorners(drawer);
                }
            });
        }

        protected override IShellBottomNavViewAppearanceTracker CreateBottomNavViewAppearanceTracker(ShellItem shellItem) =>
            new AccentBottomNavTracker(this, shellItem);

        protected override IShellToolbarAppearanceTracker CreateToolbarAppearanceTracker() =>
            new AccentToolbarAppearanceTracker(this);

        private static DrawerLayout FindDrawer(AView view)
        {
            if (view is DrawerLayout drawer)
            {
                return drawer;
            }

            if (view is AViewGroup group)
            {
                for (var i = 0; i < group.ChildCount; i++)
                {
                    if (group.GetChildAt(i) is { } child && FindDrawer(child) is { } found)
                    {
                        return found;
                    }
                }
            }

            return null;
        }

        private static void ApplyRoundedCorners(DrawerLayout drawer)
        {
            var radiusPx = FlyoutCornerRadiusDp * drawer.Resources!.DisplayMetrics!.Density;

            for (var i = 0; i < drawer.ChildCount; i++)
            {
                if (drawer.GetChildAt(i) is CoordinatorLayout flyoutContent
                    && flyoutContent.Background is not RightRoundedDrawable)
                {
                    flyoutContent.Background = new RightRoundedDrawable(
                        radiusPx,
                        () => AccentColors.Get("Gray950"),
                        () => GetButtonNavBottomInsetPx(flyoutContent));
                    return;
                }
            }
        }

        private static float GetButtonNavBottomInsetPx(AView view)
        {
            const int GestureNavigation = 2;

            var mode = global::Android.Provider.Settings.Secure.GetInt(
                view.Context!.ContentResolver, "navigation_mode", 0);

            if (mode == GestureNavigation)
            {
                return 0f;
            }

            var insets = ViewCompat.GetRootWindowInsets(view)
                ?.GetInsets(WindowInsetsCompat.Type.NavigationBars());

            return insets?.Bottom ?? 0;
        }
    }
}