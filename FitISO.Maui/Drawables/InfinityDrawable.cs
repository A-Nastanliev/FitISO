namespace FitISO.Maui.Drawables
{
    public sealed class InfinityDrawable : IDrawable
    {
        const int Samples = 240;

        readonly PointF[] points = new PointF[Samples + 1];
        readonly float[] lengths = new float[Samples + 1];

        public double Level { get; set; }
        public double Phase { get; set; }
        public bool IsComplete { get; set; }
        public float Thickness { get; set; } = 10;
        public Color TrackColor { get; set; } = Colors.DimGray;
        public Color FillColor { get; set; } = Colors.LightGray;
        public Color CompleteColor { get; set; } = Colors.White;

        public void Draw(ICanvas canvas, RectF rect)
        {
            float stroke = Thickness;
            float a = rect.Width / 2 - stroke, b = rect.Height / 2 - stroke;
            for (int i = 0; i <= Samples; i++)
            {
                double t = Math.Tau * i / Samples;
                points[i] = new PointF(rect.Center.X + a * (float)Math.Sin(t), rect.Center.Y + b * (float)Math.Sin(2 * t));
                if (i > 0) lengths[i] = lengths[i - 1] + points[i].Distance(points[i - 1]);
            }

            canvas.StrokeSize = stroke;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.StrokeLineJoin = LineJoin.Round;

            Segment(canvas, 0, 1, TrackColor);

            double fill = Math.Clamp(Level, 0, 1);
            if (fill <= 0.001) return;

            var color = IsComplete ? CompleteColor : FillColor;
            Segment(canvas, Phase, fill, color);

            double head = Math.Min(0.08, fill);
            Segment(canvas, Phase + fill - head, head, IsComplete ? FillColor : CompleteColor);
        }

        void Segment(ICanvas canvas, double start, double length, Color color)
        {
            float total = lengths[Samples];
            float from = (float)(start % 1) * total, span = (float)length * total;
            var path = new PathF();
            path.MoveTo(PointAt(from));
            for (float d = 3; d < span; d += 3)
                path.LineTo(PointAt((from + d) % total));
            path.LineTo(PointAt((from + span) % total));
            canvas.StrokeColor = color;
            canvas.DrawPath(path);
        }

        PointF PointAt(float distance)
        {
            int i = Array.BinarySearch(lengths, distance);
            if (i >= 0) return points[i];
            i = Math.Clamp(~i, 1, Samples);
            float f = (distance - lengths[i - 1]) / (lengths[i] - lengths[i - 1]);
            PointF p = points[i - 1], q = points[i];
            return new PointF(p.X + (q.X - p.X) * f, p.Y + (q.Y - p.Y) * f);
        }
    }
}