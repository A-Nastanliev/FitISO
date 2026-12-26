using Android.Content;
using AndroidX.Core.Content;
using AndroidX.Core.Graphics;

namespace FitISO.Maui.Platforms.Android
{
    public sealed class DynamicPalette
    {
        static readonly (string Key, double Lightness)[] Ramp =
        [
            ("Gray100", 90),
            ("Gray200", 81),
            ("Gray300", 70),
            ("Gray400", 60),
            ("Gray500", 46),
            ("Gray600", 27),
            ("Gray700", 23),
            ("Gray800", 18),
            ("Gray900", 13),
            ("Gray950", 6),
        ];

        readonly Dictionary<string, int> _grays;

        DynamicPalette(Dictionary<string, int> grays, int accent)
        {
            _grays = grays;
            Accent = accent;
        }

        public static bool IsAvailable => OperatingSystem.IsAndroidVersionAtLeast(31);

        public IReadOnlyDictionary<string, int> Grays => _grays;

        public int Accent { get; }

        public static DynamicPalette Read(Context context)
        {
            if (!IsAvailable)
                return null;

            var tint = ReadSystemColor(context, "system_neutral1_800");
            var accent = ReadSystemColor(context, "system_accent1_200");

            if (tint is null || accent is null)
                return null;

            var lab = new double[3];
            ColorUtils.ColorToLAB(tint.Value, lab);

            var grays = Ramp.ToDictionary(
                step => step.Key,
                step => ColorUtils.LABToColor(step.Lightness, lab[1], lab[2]));

            return new DynamicPalette(grays, accent.Value);
        }

        static int? ReadSystemColor(Context context, string name)
        {
            var id = context.Resources?.GetIdentifier(name, "color", "android") ?? 0;
            return id == 0 ? null : ContextCompat.GetColor(context, id);
        }
    }
}