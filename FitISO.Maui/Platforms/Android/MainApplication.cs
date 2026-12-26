using Android.App;
using Android.Runtime;
using FitISO.Maui.Platforms.Android;
using FitISO.Maui.Services;

namespace FitISO.Maui
{
    [Application]
    public class MainApplication : MauiApplication
    {
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        {
        }

        public override void OnCreate()
        {
            base.OnCreate();
            WorkoutNotificationManager.Register(this);
            WallpaperColorObserver.Register(this);
            ThemeOverlayObserver.Register(this);
            AccentThemeService.RefreshDynamicColorsFromSystem(this);
            ThemeChangeJobService.Schedule(this);
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}