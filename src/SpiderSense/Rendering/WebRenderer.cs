using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace SpiderSense.Rendering
{
    public class WebRenderer
    {
        private readonly List<WebInstance> _webs = new();
        private readonly Random _random = new();

        public bool HasActiveWebs => _webs.Count > 0;

        public void SpawnWeb(double width, double height)
        {
            if (_webs.Count >= 3) return; // Max concurrent webs

            var corner = _random.Next(4);
            double startX, startY;

            switch (corner)
            {
                case 0: startX = 0; startY = 0; break;          // Top-left
                case 1: startX = width; startY = 0; break;      // Top-right
                case 2: startX = 0; startY = height; break;     // Bottom-left
                default: startX = width; startY = height; break; // Bottom-right
            }

            var web = new WebInstance
            {
                StartX = startX,
                StartY = startY,
                GrowthProgress = 0,
                FadeProgress = 1.0,
                IsGrowing = true,
                Angle = _random.NextDouble() * Math.PI * 0.5,
                Radius = 100 + _random.NextDouble() * 200,
                StrandCount = _random.Next(5, 12),
                Rings = _random.Next(3, 7)
            };

            _webs.Add(web);
        }

        public void Update(double deltaTime, float speed)
        {
            for (int i = _webs.Count - 1; i >= 0; i--)
            {
                var w = _webs[i];

                if (w.IsGrowing)
                {
                    w.GrowthProgress += deltaTime * 1.5 * speed;
                    if (w.GrowthProgress >= 1.0)
                    {
                        w.GrowthProgress = 1.0;
                        w.IsGrowing = false;
                    }
                }
                else
                {
                    w.FadeProgress -= deltaTime * 0.3 * speed;
                    if (w.FadeProgress <= 0)
                    {
                        _webs.RemoveAt(i);
                        continue;
                    }
                }

                _webs[i] = w;
            }
        }

        public void Render(DrawingContext ctx, double time)
        {
            foreach (var web in _webs)
            {
                double alpha = web.FadeProgress;
                if (alpha <= 0) continue;

                var strandPen = new Pen(
                    new SolidColorBrush(Color.FromArgb((byte)(alpha * 120), 200, 210, 230)), 0.8);
                strandPen.Freeze();

                var ringPen = new Pen(
                    new SolidColorBrush(Color.FromArgb((byte)(alpha * 80), 180, 190, 210)), 0.5);
                ringPen.Freeze();

                double currentRadius = web.Radius * web.GrowthProgress;

                // Draw radial strands
                for (int i = 0; i < web.StrandCount; i++)
                {
                    double angle = (Math.PI * 2 / web.StrandCount) * i + web.Angle;
                    double endX = web.StartX + Math.Cos(angle) * currentRadius;
                    double endY = web.StartY + Math.Sin(angle) * currentRadius;

                    ctx.DrawLine(strandPen,
                        new Point(web.StartX, web.StartY),
                        new Point(endX, endY));
                }

                // Draw concentric rings
                for (int ring = 1; ring <= web.Rings; ring++)
                {
                    double ringRadius = currentRadius * (ring / (double)web.Rings);
                    if (ringRadius < 5) continue;

                    var geometry = new StreamGeometry();
                    using (var sgc = geometry.Open())
                    {
                        bool first = true;
                        for (int i = 0; i <= 36; i++)
                        {
                            double angle = (Math.PI * 2 / 36) * i;
                            double x = web.StartX + Math.Cos(angle) * ringRadius;
                            double y = web.StartY + Math.Sin(angle) * ringRadius;

                            // Slight organic waviness
                            double wave = Math.Sin(angle * 3 + time * 0.5) * 3;
                            x += wave * Math.Cos(angle);
                            y += wave * Math.Sin(angle);

                            if (first)
                            {
                                sgc.BeginFigure(new Point(x, y), true, false);
                                first = false;
                            }
                            else
                            {
                                sgc.LineTo(new Point(x, y), true, false);
                            }
                        }
                    }
                    geometry.Freeze();
                    ctx.DrawGeometry(null, ringPen, geometry);
                }
            }
        }

        private struct WebInstance
        {
            public double StartX, StartY;
            public double GrowthProgress, FadeProgress;
            public bool IsGrowing;
            public double Angle, Radius;
            public int StrandCount, Rings;
        }
    }
}
