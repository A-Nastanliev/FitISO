using Android.Content;
using Android.Content.Res;
using Android.Graphics.Drawables;
using Android.Text;
using Android.Text.Style;
using Google.Android.Material.Button;
using Google.Android.Material.Dialog;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Platform;

namespace FitISO.Maui.Platforms.Android
{
    public static class AccentAlertDialog
    {
        const float CornerRadiusDp = 28f;

        public static Task<bool> ShowAsync(Page page, AlertArguments arguments) =>
            MainThread.InvokeOnMainThreadAsync(() => Show(arguments));

        static Task<bool> Show(AlertArguments arguments)
        {
            var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
            if (activity is null)
                return Task.FromResult(false);

            var result = new TaskCompletionSource<bool>();

            var background = new GradientDrawable();
            background.SetColor(AccentColors.Get("Gray900").ToArgb());
            background.SetCornerRadius(CornerRadiusDp * activity.Resources!.DisplayMetrics!.Density);

            var builder = new MaterialAlertDialogBuilder(MauiMaterialContextThemeWrapper.Create(activity));
            builder.SetBackground(background);
            builder.SetTitle(Colored(arguments.Title, "Gray100"));
            builder.SetMessage(Colored(arguments.Message, "Gray200"));
            builder.SetNegativeButton(arguments.Cancel, (_, _) => result.TrySetResult(false));

            if (arguments.Accept is not null)
                builder.SetPositiveButton(arguments.Accept, (_, _) => result.TrySetResult(true));

            var dialog = builder.Create();
            dialog.DismissEvent += (_, _) => result.TrySetResult(false);
            dialog.Show();

            Tint(dialog.GetButton((int)DialogButtonType.Negative));
            Tint(dialog.GetButton((int)DialogButtonType.Positive));

            return result.Task;
        }

        static SpannableString Colored(string text, string colorKey)
        {
            var span = new SpannableString(new Java.Lang.String(text ?? string.Empty));
            span.SetSpan(new ForegroundColorSpan(AccentColors.Get(colorKey)), 0, span.Length(), SpanTypes.ExclusiveExclusive);
            return span;
        }

        static void Tint(global::Android.Widget.Button button)
        {
            if (button is not MaterialButton materialButton)
                return;

            var accent = AccentColors.Get("ChartAccentColor");
            materialButton.SetTextColor(accent);
            materialButton.RippleColor = ColorStateList.ValueOf(
                global::Android.Graphics.Color.Argb(48, accent.R, accent.G, accent.B));
        }
    }
}