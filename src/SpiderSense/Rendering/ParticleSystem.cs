using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace SpiderSense.Rendering
{
    public class ParticleSystem
    {
        private readonly List<Particle> _particles = new();
        private readonly Random _random = new();
        private const int MaxParticles = 80;

        public void Update(double time, double deltaTime, float speed, double width, double height)
        {
            // Spawn new particles occasionally
            if (_particles.Count < MaxParticles && _random.NextDouble() < 0.05 * speed)
            {
                _particles.Add(new Particle
                {
                    X = _random.NextDouble() * width,
                    Y = _random.NextDouble() * height,
                    VelocityX = (_random.NextDouble() - 0.5) * 15 * speed,
                    VelocityY = -_random.NextDouble() * 10 * speed,
                    Size = 1 + _random.NextDouble() * 2,
                    Life = 1.0,
                    Decay = 0.005 + _random.NextDouble() * 0.01,
                    Type = _random.NextDouble() > 0.7 ? ParticleType.Dust : ParticleType.WebFragment,
                    Color = _random.NextDouble() > 0.5
                        ? Color.FromArgb(80, 180, 200, 255)
                        : Color.FromArgb(60, 255, 80, 80)
                });
            }

            // Update existing particles
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                var p = _particles[i];
                p.X += p.VelocityX * deltaTime;
                p.Y += p.VelocityY * deltaTime;
                p.Life -= p.Decay;

                // Gentle drift
                p.VelocityX += Math.Sin(time * 0.5 + i) * 0.2;
                p.VelocityY += Math.Cos(time * 0.3 + i) * 0.1;

                if (p.Life <= 0 || p.Y < -10 || p.X < -10 || p.X > width + 10)
                {
                    _particles.RemoveAt(i);
                }
                else
                {
                    _particles[i] = p;
                }
            }
        }

        public void Render(DrawingContext ctx)
        {
            foreach (var p in _particles)
            {
                double alpha = p.Life * 0.6;
                byte a = (byte)(alpha * 255);

                var brush = new SolidColorBrush(Color.FromArgb(a,
                    p.Color.R, p.Color.G, p.Color.B));
                brush.Freeze();

                if (p.Type == ParticleType.Dust)
                {
                    ctx.DrawEllipse(brush, null,
                        new Point(p.X, p.Y), p.Size, p.Size);
                }
                else
                {
                    // Web fragment - small line
                    ctx.DrawLine(new Pen(brush, 0.5),
                        new Point(p.X - p.Size, p.Y),
                        new Point(p.X + p.Size, p.Y));
                }
            }
        }

        private struct Particle
        {
            public double X, Y;
            public double VelocityX, VelocityY;
            public double Size;
            public double Life, Decay;
            public ParticleType Type;
            public Color Color;
        }

        private enum ParticleType
        {
            Dust,
            WebFragment
        }
    }
}
