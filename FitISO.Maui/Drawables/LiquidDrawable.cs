namespace FitISO.Maui.Drawables
{
    public sealed class LiquidDrawable : IDrawable
    {
        const int Points = 24;
        const double BackWaveOffset = 1.3;

        public float WaveHeight { get; set; }
        public double Level { get; set; }
        public double Velocity { get; set; }
        public double Energy { get; set; }
        public double Phase { get; set; }
        public bool IsComplete { get; set; }
        public Color Color { get; set; } = Colors.Gray;
        public Color CompleteColor { get; set; }

        public void Draw(ICanvas canvas, RectF rect)
        {
            if (Level <= 0 && Energy <= 0)
                return;

            var color = IsComplete && CompleteColor is not null ? CompleteColor : Color;

            canvas.SaveState();
            DrawWave(canvas, rect, Phase + BackWaveOffset + 0.5 * Math.Sin(Phase * 0.3), color.WithAlpha(0.5f));
            DrawWave(canvas, rect, Phase, color);
            canvas.RestoreState();
        }

        void DrawWave(ICanvas canvas, RectF rect, double phase, Color color)
        {
            var edge = rect.Width * Level;
            var lean = Velocity * 40;
            var path = new PathF();
            path.MoveTo(0, 0);

            for (var i = 0; i <= Points; i++)
            {
                var t = (double)i / Points;
                var angle = t * Math.PI;
                var wave = (Math.Sin(angle * 2.5 + phase) + 0.3 * Math.Sin(angle * 4 - phase * 0.6)) / 1.3;
                var x = edge
                    + WaveHeight * Energy * wave
                    + lean * (0.5 - t);

                path.LineTo((float)x, (float)(t * rect.Height));
            }

            path.LineTo(0, rect.Height);
            path.Close();

            canvas.FillColor = color;
            canvas.FillPath(path);
        }
    }
}