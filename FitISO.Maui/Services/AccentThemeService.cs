#if ANDROID
using Android.OS;
using CommunityToolkit.Mvvm.Messaging;
using FitISO.Maui.Messages;
using FitISO.Maui.Platforms.Android;
#endif
using FitISO.Maui.Resources.Styles.AccentThemes;

namespace FitISO.Maui.Services
{
    public class AccentThemeService
    {
        const string AccentThemeKey = "accent_theme";
        const string DefaultThemeName = "Default";

        public string AccentThemeName
        {
            get => Preferences.Default.Get(AccentThemeKey, DefaultThemeName);
            set
            {
                Preferences.Default.Set(AccentThemeKey, value);
                WriteThemeName(value);
                BroadcastThemeChanged();
            }
        }

        public static ResourceDictionary CreateTheme(string name) => name switch
        {
            "Dynamic" when DynamicAccentTheme.IsAvailable => new DynamicAccentTheme(),
            nameof(Slate) => new Slate(),
            nameof(DarkRed) => new DarkRed(),
            nameof(Rust) => new Rust(),
            nameof(Espresso) => new Espresso(),
            nameof(Amber) => new Amber(),
            nameof(Olive) => new Olive(),
            nameof(Forest) => new Forest(),
            nameof(DeepTeal) => new DeepTeal(),
            nameof(DarkBlue) => new DarkBlue(),
            nameof(Ink) => new Ink(),
            nameof(Midnight) => new Midnight(),
            nameof(Plum) => new Plum(),
            nameof(Mauve) => new Mauve(),
            nameof(Wine) => new Wine(),
            _ => new Default(),
        };

#if ANDROID
        static void WriteThemeName(string themeName)
        {
            var context = global::Android.App.Application.Context;
            var prefs = WidgetTheme.Prefs(context);
            prefs?.Edit()?.PutString(WidgetTheme.ThemeNameKey, themeName)?.Commit();
        }

        static void BroadcastThemeChanged()
        {
            var context = global::Android.App.Application.Context;
            var intent = new global::Android.Content.Intent(WidgetTheme.ActionThemeChanged);
            intent.SetPackage(context.PackageName);
            context.SendBroadcast(intent);
        }
#else
        static void WriteThemeName(string themeName) { }
        static void BroadcastThemeChanged() { }
#endif

#if ANDROID
        static Handler pendingRefresh;

        public static void ScheduleDynamicRefresh(global::Android.Content.Context context)
        {
            pendingRefresh?.RemoveCallbacksAndMessages(null);
            pendingRefresh = new Handler(Looper.MainLooper!);
            pendingRefresh.PostDelayed(() => RefreshDynamicColorsFromSystem(context), 300);
        }

        public static void RefreshDynamicColorsFromSystem(global::Android.Content.Context context)
        {
            var prefs = WidgetTheme.Prefs(context);
            if (WidgetTheme.ReadThemeName(prefs) != WidgetTheme.DynamicThemeName)
                return;

            BroadcastThemeChanged();
            WeakReferenceMessenger.Default.Send(new DynamicAccentColorsChangedMessage());
        }
#endif
    }
}