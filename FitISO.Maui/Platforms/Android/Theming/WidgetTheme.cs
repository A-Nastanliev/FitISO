using Android.Content;
using Android.Content.Res;
using Android.Widget;
using FitISO.Maui.Services;
using SkiaSharp;

namespace FitISO.Maui.Platforms.Android
{
    public static class WidgetTheme
    {
        public const string PrefsName = "FitISO.WidgetTheme";
        public const string ThemeNameKey = "theme_name";
        const string DefaultThemeName = "Default";
        public const string DynamicThemeName = "Dynamic";

        public const string ActionThemeChanged = "com.fitiso.maui.widget.THEME_CHANGED";

        public static ISharedPreferences? Prefs(Context context) =>
            context.GetSharedPreferences(PrefsName, FileCreationMode.Private);

        public static string ReadThemeName(ISharedPreferences? prefs) =>
            prefs?.GetString(ThemeNameKey, DefaultThemeName) ?? DefaultThemeName;

        public static int AccentColor(ISharedPreferences? prefs) => ThemeColor(prefs, "ChartAccentColor");

        public static int GridColor(ISharedPreferences? prefs) => ThemeColor(prefs, "Gray400");

        public static int BackgroundColor(ISharedPreferences? prefs) => ThemeColor(prefs, "Gray950");

        public static int RestColor(ISharedPreferences? prefs) => ThemeColor(prefs, "Gray700");

        public static int FutureColor(ISharedPreferences? prefs) => ThemeColor(prefs, "Gray900");

        static int ThemeColor(ISharedPreferences? prefs, string key) =>
            ((Color)AccentThemeService.CreateTheme(ReadThemeName(prefs))[key]).ToInt();

        public static SKColor ToSkColor(int argb) => new SKColor(
            (byte)((argb >> 16) & 0xFF),
            (byte)((argb >> 8) & 0xFF),
            (byte)(argb & 0xFF),
            (byte)((argb >> 24) & 0xFF));

        public static void ApplyTint(this RemoteViews views, int viewId, int argb)
        {
            var color = new global::Android.Graphics.Color(argb);

            if (OperatingSystem.IsAndroidVersionAtLeast(31))
            {
                views.SetColorStateList(viewId, "setBackgroundTintList",
                    ColorStateList.ValueOf(color));
            }
            else
            {
                views.SetInt(viewId, "setBackgroundColor", argb);
            }
        }
    }
}