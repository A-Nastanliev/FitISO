#if ANDROID
using FitISO.Maui.Platforms.Android;
#endif

namespace FitISO.Maui.Resources.Styles.AccentThemes
{
    public partial class DynamicAccentTheme : ResourceDictionary
    {
        public static bool IsAvailable =>
#if ANDROID
            DynamicPalette.IsAvailable;
#else
            false;
#endif

        public DynamicAccentTheme()
        {
            foreach (var entry in new Default())
                this[entry.Key] = entry.Value;

#if ANDROID
            var palette = DynamicPalette.Read(global::Android.App.Application.Context);
            if (palette is null)
                return;

            foreach (var (key, argb) in palette.Grays)
                this[key] = Color.FromInt(argb);

            this["ChartAccentColor"] = Color.FromInt(palette.Accent);
            this["SwatchColor"] = Color.FromInt(palette.Accent);
#endif
        }
    }
}