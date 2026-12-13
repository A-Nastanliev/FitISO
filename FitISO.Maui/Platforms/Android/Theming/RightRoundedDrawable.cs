using Android.Graphics;
using Android.Graphics.Drawables;
using AColor = global::Android.Graphics.Color;
using ARectF = global::Android.Graphics.RectF;
using Paint = Android.Graphics.Paint;
using Path = Android.Graphics.Path;

namespace FitISO.Maui.Platforms.Android
{
    public class RightRoundedDrawable : Drawable
    {
        private readonly float _cornerRadius;
        private readonly Func<AColor> _colorProvider;
        private readonly Func<float> _bottomInsetProvider;
        private readonly Paint _paint = new(PaintFlags.AntiAlias);
        private readonly Path _path = new();

        public RightRoundedDrawable(float cornerRadiusPx, Func<AColor> colorProvider, Func<float> bottomInsetProvider)
        {
            _cornerRadius = cornerRadiusPx;
            _colorProvider = colorProvider;
            _bottomInsetProvider = bottomInsetProvider;
        }

        public override int Opacity => (int)Format.Translucent;

        public override void SetAlpha(int alpha) => _paint.Alpha = alpha;

        public override void SetColorFilter(ColorFilter? colorFilter) => _paint.SetColorFilter(colorFilter);

        public override void Draw(Canvas canvas)
        {
            var bounds = Bounds;
            var height = Math.Max(0f, bounds.Height() - _bottomInsetProvider());
            var rect = new ARectF(0, 0, bounds.Width(), height);
            var radii = new[] { 0f, 0f, _cornerRadius, _cornerRadius, _cornerRadius, _cornerRadius, 0f, 0f };

            _path.Reset();
            _path.AddRoundRect(rect, radii, Path.Direction.Cw!);

            _paint.Color = _colorProvider();
            canvas.DrawPath(_path, _paint);
        }
    }
}