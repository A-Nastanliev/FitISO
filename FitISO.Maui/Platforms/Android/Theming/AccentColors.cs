using Android.Content.Res;
using Android.Widget;
using Android.Graphics.Drawables;
using FitISO.Maui.Views;
using Google.Android.Material.ProgressIndicator;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace FitISO.Maui.Platforms.Android
{
    public static class AccentColors
    {
        public static void Register(MauiAppBuilder builder)
        {
            builder.ConfigureMauiHandlers(handlers =>
            {
                handlers.AddHandler<Shell, AccentShellHandler>();

                handlers.AddHandler<TitleEntry, EntryHandler>();
            });

            EntryHandler.Mapper.AppendToMapping("TitleEntry", (handler, entry) =>
            {
                if (entry is not TitleEntry title) return;

                handler.PlatformView.Background = null;
                TintTextControls(handler.PlatformView);

                if (title.Flush)
                {
                    handler.PlatformView.SetPadding(0, 0, 0, 0);
                    handler.PlatformView.SetMinHeight(0);
                    handler.PlatformView.SetMinimumHeight(0);
                }
            });

            EntryHandler2.Mapper.AppendToMapping(nameof(IEntry.PlaceholderColor), (handler, entry) =>
            {
                var states = new[]
                {
                    new[] { -global::Android.Resource.Attribute.StateEnabled },
                    new[] { global::Android.Resource.Attribute.StateFocused },
                    Array.Empty<int>()
                };
                var colors = new[] { Get("Gray800").ToArgb(), Get("Gray100").ToArgb(), Get("Gray500").ToArgb() };

                handler.PlatformView.SetBoxStrokeColorStateList(new ColorStateList(states, colors));
                handler.PlatformView.CursorColor = ColorStateList.ValueOf(Get("ChartAccentColor"));

                if (handler.PlatformView.EditText is { } editText)
                    TintTextControls(editText);
            });

            ProgressBarHandler.Mapper.AppendToMapping(nameof(IProgress.ProgressColor), (handler, _) =>
            {
                if (handler.PlatformView is LinearProgressIndicator indicator)
                {
                    indicator.TrackColor = global::Android.Graphics.Color.Transparent.ToArgb();
                    indicator.TrackStopIndicatorSize = 0;
                }
            });

            builder.Services.AddKeyedSingleton<Func<Page, AlertArguments, Task<bool>>>(
                "Microsoft.Maui.Controls.DisplayAlert", AccentAlertDialog.ShowAsync);
        }

        static void TintTextControls(EditText editText)
        {
            var accent = Get("ChartAccentColor");
            editText.SetHighlightColor(global::Android.Graphics.Color.Argb(96, accent.R, accent.G, accent.B));

            if (!OperatingSystem.IsAndroidVersionAtLeast(29)) return;

            editText.TextCursorDrawable = Tint(editText.TextCursorDrawable, accent);
            editText.TextSelectHandle = Tint(editText.TextSelectHandle, accent);
            editText.TextSelectHandleLeft = Tint(editText.TextSelectHandleLeft, accent);
            editText.TextSelectHandleRight = Tint(editText.TextSelectHandleRight, accent);
        }

        static Drawable? Tint(Drawable? drawable, global::Android.Graphics.Color color)
        {
            var copy = drawable?.Mutate();
            copy?.SetTint(color.ToArgb());
            return copy;
        }

        internal static global::Android.Graphics.Color Get(string key) =>
            Microsoft.Maui.Controls.Application.Current!.Resources.TryGetValue(key, out var value)
                ? ((Microsoft.Maui.Graphics.Color)value).ToPlatform()
                : global::Android.Graphics.Color.Gray;
    }
}