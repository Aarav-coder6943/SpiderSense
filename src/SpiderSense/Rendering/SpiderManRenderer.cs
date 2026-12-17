using System;
using System.Windows;
using System.Windows.Media;

namespace SpiderSense.Rendering
{
    public class SpiderManRenderer
    {
        private SpiderManState _state = SpiderManState.Idle;
        private double _progress;
        private double _startX, _startY;
        private double _endX, _endY;
        private double _webStartX, _webStartY;
        private double _waitTimer;
        private double _arcHeight;
        private readonly Random _random = new();

        public bool IsActive => _state != SpiderManState.Idle;

        public void TriggerSwing(double width, double height)
        {
            if (_state != SpiderManState.Idle) return;

            // Start from left or right edge
            bool fromLeft = _random.NextDouble() > 0.5;
            _startX = fromLeft ? -50 : width + 50;
            _startY = height * (0.1 + _random.NextDouble() * 0.3);
            _endX = fromLeft ? width + 50 : -50;
            _endY = height * (0.2 + _random.NextDouble() * 0.3);
            _arcHeight = height * (0.15 + _random.NextDouble() * 0.2);

            _state = SpiderManState.WebShooting;
            _progress = 0;
            _webStartX = _startX;
            _webStartY = _startY;
        }

        public void Update(double deltaTime, float speed)
        {
            switch (_state)
            {
                case SpiderManState.WebShooting:
                    _progress += deltaTime * 4 * speed;
                    if (_progress >= 1.0)
                    {
                        _state = SpiderManState.Swinging;
                        _progress = 0;
                    }
                    break;

                case SpiderManState.Swinging:
                    _progress += deltaTime * 0.8 * speed;
                    if (_progress >= 1.0)
                    {
                        _state = SpiderManState.Waiting;
                        _progress = 0;
                        _waitTimer = 0;
                    }
                    break;

                case SpiderManState.Waiting:
                    _waitTimer += deltaTime;
                    if (_waitTimer > 2.0)
                    {
                        _state = SpiderManState.Idle;
                    }
                    break;
            }
        }

        public void Render(DrawingContext ctx, double time, float speed)
        {
            if (_state == SpiderManState.Idle) return;

            double alpha = 1.0;
            if (_state == SpiderManState.Waiting)
                alpha = Math.Max(0, 1.0 - _waitTimer / 2.0);

            byte a = (byte)(alpha * 200);

            var bodyBrush = new SolidColorBrush(Color.FromArgb(a, 180, 30, 30));
            bodyBrush.Freeze();

            var webBrush = new SolidColorBrush(Color.FromArgb((byte)(alpha * 150), 200, 210, 230));
            webBrush.Freeze();

            switch (_state)
            {
                case SpiderManState.WebShooting:
                    RenderWebShoot(ctx, bodyBrush, webBrush, time);
                    break;
                case SpiderManState.Swinging:
                    RenderSwing(ctx, bodyBrush, webBrush, time);
                    break;
                case SpiderManState.Waiting:
                    RenderFade(ctx, bodyBrush, time);
                    break;
            }
        }

        private void RenderWebShoot(DrawingContext ctx, Brush bodyBrush, Brush webBrush, double time)
        {
            // Draw web line shooting upward
            double anchorX = _startX + (_endX - _startX) * 0.1;
            double anchorY = Math.Min(_startY, _endY) - _arcHeight * 1.5;

            double webProgress = _progress;
            double webEndX = _webStartX + (anchorX - _webStartX) * webProgress;
            double webEndY = _webStartY + (anchorY - _webStartY) * webProgress;

            var pen = new Pen(webBrush, 1.5);
            pen.Freeze();
            ctx.DrawLine(pen, new Point(_webStartX, _webStartY), new Point(webEndX, webEndY));

            // Spider-Man at start
            DrawSpiderSilhouette(ctx, bodyBrush, _webStartX, _webStartY, 12, time);
        }

        private void RenderSwing(DrawingContext ctx, Brush bodyBrush, Brush webBrush, double time)
        {
            // Web anchor point
            double anchorX = (_startX + _endX) / 2;
            double anchorY = Math.Min(_startY, _endY) - _arcHeight * 1.5;

            // Spider-Man position along arc
            double t = _progress;
            double x = _startX + (_endX - _startX) * t;
            double swingArc = -4 * _arcHeight * t * (1 - t);
            double y = _startY + (_endY - _startY) * t + swingArc;

            // Web line from anchor to Spider-Man
            var pen = new Pen(webBrush, 1.2);
            pen.Freeze();
            ctx.DrawLine(pen, new Point(anchorX, anchorY), new Point(x, y));

            // Draw Spider-Man silhouette
            DrawSpiderSilhouette(ctx, bodyBrush, x, y, 14, time);
        }

        private void RenderFade(DrawingContext ctx, Brush bodyBrush, double time)
        {
            double alpha = Math.Max(0, 1.0 - _waitTimer / 2.0);
            double x = _endX;
            double y = _endY;

            var fadingBrush = new SolidColorBrush(Color.FromArgb(
                (byte)(alpha * 200), 180, 30, 30));
            fadingBrush.Freeze();
            DrawSpiderSilhouette(ctx, fadingBrush, x, y, 14, time);
        }

        private void DrawSpiderSilhouette(DrawingContext ctx, Brush brush, double cx, double cy, double size, double time)
        {
            // Body (circle)
            ctx.DrawEllipse(brush, null, new Point(cx, cy), size * 0.4, size * 0.5);

            // Legs - 4 on each side
            var pen = new Pen(brush, 1.5);
            pen.Freeze();

            for (int side = 0; side < 2; side++)
            {
                double dir = side == 0 ? -1 : 1;
                for (int leg = 0; leg < 4; leg++)
                {
                    double angle = (leg - 1.5) * 0.4 * dir;
                    double legWave = Math.Sin(time * 3 + leg * 0.8) * 2;

                    double kneeX = cx + Math.Cos(angle + Math.PI / 2) * size * 0.6 * dir;
                    double kneeY = cy + Math.Sin(angle + Math.PI / 2) * size * 0.4 + legWave;

                    double footX = kneeX + Math.Cos(angle) * size * 0.7 * dir;
                    double footY = kneeY + size * 0.3 + legWave * 0.5;

                    ctx.DrawLine(pen, new Point(cx, cy), new Point(kneeX, kneeY));
                    ctx.DrawLine(pen, new Point(kneeX, kneeY), new Point(footX, footY));
                }
            }

            // Head
            ctx.DrawEllipse(brush, null, new Point(cx, cy - size * 0.55), size * 0.25, size * 0.25);
        }

        private enum SpiderManState
        {
            Idle,
            WebShooting,
            Swinging,
            Waiting
        }
    }
}
