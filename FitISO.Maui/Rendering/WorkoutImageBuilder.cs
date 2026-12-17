using System.Globalization;
using SkiaSharp;
using FitISO.Maui.Models;

namespace FitISO.Maui.Rendering
{
    public static class WorkoutImageBuilder
    {
        const float Width = 1080f;
        const float OuterMargin = 32f;
        const float CardWidth = Width - OuterMargin * 2;
        const float Scale = CardWidth / 361f;
        const float CardRadius = 26f * Scale;
        const float CardPadding = 15f * Scale;
        const float TextInset = 17f * Scale;
        const float HeaderHeight = 40f * Scale;
        const float RowHeight = 34f * Scale;
        const float RowGap = 2f * Scale;
        const float GroupGap = 8f * Scale;
        const float OuterCorner = 17f * Scale;
        const float InnerCorner = 5.5f * Scale;

        public static void Build(Workout workout, Stream output)
        {
            var height = Render(null, workout);

            using var bitmap = new SKBitmap((int)Width, (int)Math.Ceiling(height));
            using var canvas = new SKCanvas(bitmap);
            canvas.Clear(SKColors.Transparent);

            Render(canvas, workout);

            using var image = SKImage.FromBitmap(bitmap);
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            data.SaveTo(output);
        }

        static SKColor ResolveColor(string key, string fallback)
        {
            if (Application.Current?.Resources.TryGetValue(key, out var value) == true
                && value is Color color)
            {
                return new SKColor(
                    (byte)Math.Round(color.Red * 255),
                    (byte)Math.Round(color.Green * 255),
                    (byte)Math.Round(color.Blue * 255));
            }

            return SKColor.Parse(fallback);
        }

        static float Render(SKCanvas? canvas, Workout workout)
        {
            using var semiBold = SKTypeface.FromFamilyName(null, SKFontStyleWeight.SemiBold,
                SKFontStyleWidth.Normal, SKFontStyleSlant.Upright);

            using var titleFont = new SKFont(SKTypeface.Default, 24f * Scale);
            using var subtitleFont = new SKFont(SKTypeface.Default, 13.5f * Scale);
            using var headerFont = new SKFont(semiBold, 14.5f * Scale);
            using var rowFont = new SKFont(SKTypeface.Default, 14.5f * Scale);

            using var cardPaint = new SKPaint { Color = ResolveColor("Gray900", "#212121"), IsAntialias = true };
            using var headerPaint = new SKPaint { Color = ResolveColor("Gray700", "#363636"), IsAntialias = true };
            using var rowPaint = new SKPaint { Color = ResolveColor("Gray700", "#363636").WithAlpha(115), IsAntialias = true };
            using var textPaint = new SKPaint { Color = ResolveColor("Gray100", "#E1E1E1"), IsAntialias = true };
            using var subtlePaint = new SKPaint { Color = ResolveColor("Gray300", "#ACACAC"), IsAntialias = true };

            float left = OuterMargin + CardPadding;
            float right = Width - OuterMargin - CardPadding;

            if (canvas != null)
            {
                var card = new SKRect(OuterMargin, OuterMargin, Width - OuterMargin,
                    Render(null, workout) - OuterMargin);
                canvas.DrawRoundRect(card, CardRadius, CardRadius, cardPaint);
            }

            float y = OuterMargin + 39f * Scale;
            canvas?.DrawText(workout.Name, left, y, SKTextAlign.Left, titleFont, textPaint);

            y += 21f * Scale;
            var date = ToLocal(workout.StartTime).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            var start = ToLocal(workout.StartTime).ToString("HH:mm", CultureInfo.InvariantCulture);
            var end = workout.EndTime is null
                ? "--:--"
                : ToLocal(workout.EndTime).ToString("HH:mm", CultureInfo.InvariantCulture);
            canvas?.DrawText($"{date}  ·  {start} – {end}", left, y, SKTextAlign.Left, subtitleFont, subtlePaint);

            y += 19f * Scale;

            bool firstGroup = true;
            foreach (var we in workout.WorkoutExercises)
            {
                if (!firstGroup) y += GroupGap;
                firstGroup = false;

                var sets = we.Sets.ToList();

                DrawBlock(canvas, new SKRect(left, y, right, y + HeaderHeight),
                    OuterCorner, sets.Count == 0 ? OuterCorner : 0, headerPaint);
                canvas?.DrawText(we.Exercise.Name, left + TextInset, Baseline(y, HeaderHeight, headerFont),
                    SKTextAlign.Left, headerFont, textPaint);
                y += HeaderHeight;

                for (int i = 0; i < sets.Count; i++)
                {
                    y += RowGap;

                    DrawBlock(canvas, new SKRect(left, y, right, y + RowHeight),
                        InnerCorner, i == sets.Count - 1 ? OuterCorner : InnerCorner, rowPaint);

                    float textY = Baseline(y, RowHeight, rowFont);
                    canvas?.DrawText($"{sets[i].Weight.GetValueOrDefault():0.##} kg", left + TextInset, textY,
                        SKTextAlign.Left, rowFont, textPaint);
                    canvas?.DrawText($"× {sets[i].Reps.GetValueOrDefault():0.##}", right - TextInset, textY,
                        SKTextAlign.Right, rowFont, textPaint);

                    y += RowHeight;
                }
            }

            return y + CardPadding + OuterMargin;
        }

        static void DrawBlock(SKCanvas? canvas, SKRect rect, float topRadius, float bottomRadius, SKPaint paint)
        {
            if (canvas is null) return;

            using var shape = new SKRoundRect();
            shape.SetRectRadii(rect, new[]
            {
                new SKPoint(topRadius, topRadius),
                new SKPoint(topRadius, topRadius),
                new SKPoint(bottomRadius, bottomRadius),
                new SKPoint(bottomRadius, bottomRadius)
            });
            canvas.DrawRoundRect(shape, paint);
        }

        static float Baseline(float top, float height, SKFont font) =>
            top + height / 2 - (font.Metrics.Ascent + font.Metrics.Descent) / 2;

        static DateTime ToLocal(DateTime? dt)
        {
            var value = dt.GetValueOrDefault();
            if (value.Kind != DateTimeKind.Utc)
                value = DateTime.SpecifyKind(value, DateTimeKind.Utc);

            return value.ToLocalTime();
        }
    }
}