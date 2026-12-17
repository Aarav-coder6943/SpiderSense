using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace SpiderSense.Rendering
{
    public class CityRenderer
    {
        private readonly List<Building> _buildings = new();
        private readonly List<WindowLight> _windowLights = new();
        private readonly List<BackgroundLayer> _backgroundLayers = new();
        private readonly Random _random = new();
        private double _lastGenerateWidth;
        private double _hazeOffset;

        public void GenerateCityscape(double width, double height)
        {
            if (Math.Abs(width - _lastGenerateWidth) < 10 && _buildings.Count > 0)
                return;

            _lastGenerateWidth = width;
            _buildings.Clear();
            _windowLights.Clear();
            _backgroundLayers.Clear();

            // Background atmospheric layers (far buildings)
            for (int layer = 0; layer < 3; layer++)
            {
                var bgLayer = new BackgroundLayer
                {
                    Depth = 0.3 + layer * 0.2,
                    Buildings = new List<Building>()
                };

                double x = -20;
                while (x < width + 100)
                {
                    double w = _random.Next(30, 80) * bgLayer.Depth;
                    double h = _random.Next(40, 150) * bgLayer.Depth;
                    bgLayer.Buildings.Add(new Building
                    {
                        X = x,
                        Y = height - h,
                        Width = w,
                        Height = h,
                        Opacity = 0.15 + layer * 0.05
                    });
                    x += w + _random.Next(2, 15);
                }
                _backgroundLayers.Add(bgLayer);
            }

            // Foreground buildings
            double xPos = -10;
            while (xPos < width + 50)
            {
                double bWidth = _random.Next(40, 120);
                double bHeight = _random.Next(80, (int)(height * 0.65));
                double baseY = height - bHeight;

                var building = new Building
                {
                    X = xPos,
                    Y = baseY,
                    Width = bWidth,
                    Height = bHeight,
                    Opacity = 0.6 + _random.NextDouble() * 0.3,
                    HasAntenna = _random.NextDouble() > 0.7,
                    AntennaHeight = _random.Next(10, 30)
                };

                _buildings.Add(building);

                // Add window lights
                double winW = 3;
                double winH = 4;
                double spacing = 12;
                for (double wx = xPos + 8; wx < xPos + bWidth - 8; wx += spacing)
                {
                    for (double wy = baseY + 15; wy < height - 10; wy += spacing)
                    {
                        if (_random.NextDouble() > 0.35)
                        {
                            _windowLights.Add(new WindowLight
                            {
                                X = wx,
                                Y = wy,
                                Width = winW,
                                Height = winH,
                                Brightness = 0.3 + _random.NextDouble() * 0.7,
                                FlickerSpeed = 0.5 + _random.NextDouble() * 2.0,
                                FlickerOffset = _random.NextDouble() * Math.PI * 2,
                                Color = _random.NextDouble() > 0.85
                                    ? Color.FromRgb(255, 220, 150)  // Warm
                                    : Color.FromRgb(200, 220, 255)  // Cool white
                            });
                        }
                    }
                }

                xPos += bWidth + _random.Next(0, 8);
            }
        }

        public void Render(DrawingContext ctx, double width, double height, double time, float speed)
        {
            _hazeOffset += 0.001 * speed;

            // Render background layers (parallax)
            foreach (var layer in _backgroundLayers)
            {
                double parallaxX = Math.Sin(time * 0.02 * layer.Depth) * 3 * speed;
                var brush = new SolidColorBrush(Color.FromArgb(
                    (byte)(layer.Buildings[0].Opacity * 255), 10, 12, 25));
                brush.Freeze();

                foreach (var b in layer.Buildings)
                {
                    ctx.DrawRectangle(brush, null,
                        new Rect(b.X + parallaxX, b.Y, b.Width, b.Height));
                }
            }

            // Render foreground buildings
            foreach (var b in _buildings)
            {
                // Building body
                var bodyBrush = new SolidColorBrush(Color.FromArgb(
                    (byte)(b.Opacity * 255), 8, 10, 20));
                bodyBrush.Freeze();
                ctx.DrawRectangle(bodyBrush, null,
                    new Rect(b.X, b.Y, b.Width, b.Height));

                // Roof edge highlight
                var edgeBrush = new SolidColorBrush(Color.FromArgb(40, 100, 120, 180));
                edgeBrush.Freeze();
                ctx.DrawLine(new Pen(edgeBrush, 1),
                    new Point(b.X, b.Y), new Point(b.X + b.Width, b.Y));

                // Antenna
                if (b.HasAntenna)
                {
                    var antennaBrush = new SolidColorBrush(Color.FromArgb(80, 150, 150, 180));
                    antennaBrush.Freeze();
                    ctx.DrawLine(new Pen(antennaBrush, 1),
                        new Point(b.X + b.Width / 2, b.Y),
                        new Point(b.X + b.Width / 2, b.Y - b.AntennaHeight));

                    // Blinking light
                    double blink = Math.Sin(time * 2 + b.X) * 0.5 + 0.5;
                    var lightBrush = new SolidColorBrush(Color.FromArgb(
                        (byte)(blink * 200), 255, 50, 50));
                    lightBrush.Freeze();
                    ctx.DrawEllipse(lightBrush, null,
                        new Point(b.X + b.Width / 2, b.Y - b.AntennaHeight), 2, 2);
                }
            }

            // Render window lights
            foreach (var w in _windowLights)
            {
                double flicker = Math.Sin(time * w.FlickerSpeed + w.FlickerOffset);
                double brightness = w.Brightness * (0.7 + flicker * 0.3);
                byte alpha = (byte)(brightness * 180);

                var windowBrush = new SolidColorBrush(Color.FromArgb(alpha,
                    w.Color.R, w.Color.G, w.Color.B));
                windowBrush.Freeze();
                ctx.DrawRectangle(windowBrush, null,
                    new Rect(w.X, w.Y, w.Width, w.Height));
            }

            // Atmospheric haze at bottom
            var hazeBrush = new LinearGradientBrush(
                Color.FromArgb(60, 10, 15, 30),
                Color.FromArgb(0, 10, 15, 30),
                new Point(0, 0.85), new Point(0, 1));
            hazeBrush.Freeze();
            ctx.DrawRectangle(hazeBrush, null,
                new Rect(0, height * 0.75, width, height * 0.25));
        }

        private struct Building
        {
            public double X, Y, Width, Height, Opacity;
            public bool HasAntenna;
            public int AntennaHeight;
        }

        private struct WindowLight
        {
            public double X, Y, Width, Height;
            public double Brightness, FlickerSpeed, FlickerOffset;
            public Color Color;
        }

        private class BackgroundLayer
        {
            public double Depth;
            public List<Building> Buildings = new();
        }
    }
}
