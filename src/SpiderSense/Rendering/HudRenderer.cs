using System;
using System.Windows;
using System.Windows.Media;

namespace SpiderSense.Rendering
{
    public class HudRenderer
    {
        private double _pulseTime;
        private double _scanLine;
        private double _glitchTimer;
        private bool _isGlitching;
        private string _statusText = "ACTIVE";
        private string _threatLevel = "LOW";
        private string _patrolStatus = "IDLE";
        private string _systemStatus = "ONLINE";
        private readonly Random _random = new();

        private bool _senseActive;
        private double _senseTimer;
        private string _senseText = "";

        public bool IsSenseActive => _senseActive;

        public void TriggerSpiderSense()
        {
            _senseActive = true;
            _senseTimer = 0;
            _senseText = "SPIDER-SENSE DETECTED";
        }

        public void TriggerScan()
        {
            _statusText = "SCANNING...";
            _scanLine = 0;
        }

        public void TriggerSystemCheck()
        {
            _systemStatus = "CHECKING...";
        }

        public void Update(double deltaTime, double time, float speed)
        {
            _pulseTime = time;
            _scanLine += deltaTime * 0.3 * speed;

            _glitchTimer += deltaTime;
            if (_glitchTimer > 5 + _random.NextDouble() * 10)
            {
                _isGlitching = true;
                _glitchTimer = 0;
            }
            if (_isGlitching && _random.NextDouble() < 0.1)
            {
                _isGlitching = false;
            }

            if (_statusText == "SCANNING...")
            {
                if (_scanLine > 1.0)
                {
                    _statusText = "ACTIVE";
                    _scanLine = 0;
                }
            }

            if (_systemStatus == "CHECKING...")
            {
                if (_random.NextDouble() < 0.02)
                {
                    _systemStatus = "ONLINE";
                }
            }

            if (_senseActive)
            {
                _senseTimer += deltaTime;
                if (_senseTimer > 4.0)
                {
                    _senseActive = false;
                    _senseText = "";
                }
                else if (_senseTimer > 2.5)
                {
                    _senseText = "ALL CLEAR";
                }
            }
        }

        public void Render(DrawingContext ctx, double width, double height, double time, float speed)
        {
            double margin = 30;
            double panelWidth = 280;

            RenderTopLeftHud(ctx, margin, margin, panelWidth, time, speed);
            RenderBottomRightHud(ctx, width - margin - panelWidth, height - margin - 120, panelWidth, time, speed);

            if (_statusText == "SCANNING...")
                RenderScanLine(ctx, width, height, time);

            if (_senseActive)
                RenderSpiderSenseOverlay(ctx, width, height, time);

            if (_isGlitching)
                RenderGlitch(ctx, width, height, time);

            RenderCornerDecorations(ctx, width, height, time);
        }

        private void RenderTopLeftHud(DrawingContext ctx, double x, double y, double width, double time, float speed)
        {
            var headerBrush = new SolidColorBrush(Color.FromArgb(200, 255, 60, 60));
            headerBrush.Freeze();

            var labelBrush = new SolidColorBrush(Color.FromArgb(150, 150, 160, 180));
            labelBrush.Freeze();

            var valueBrush = new SolidColorBrush(Color.FromArgb(220, 220, 230, 240));
            valueBrush.Freeze();

            var lineBrush = new SolidColorBrush(Color.FromArgb(60, 100, 120, 160));
            lineBrush.Freeze();

            double yOffset = y;
            double lineHeight = 22;

            double headerPulse = Math.Sin(time * 2) * 0.15 + 0.85;
            var headerPulseBrush = new SolidColorBrush(Color.FromArgb(
                (byte)(200 * headerPulse), 255, 60, 60));
            headerPulseBrush.Freeze();

            var headerFont = new FontFamily("Consolas, Courier New");
            var headerTypeface = new Typeface(headerFont, FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);

            const double dpi = 96.0;

            var formattedText = new FormattedText("SPIDER-SENSE",
                System.Globalization.CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight, headerTypeface, 16, headerPulseBrush, dpi);
            ctx.DrawText(formattedText, new Point(x, yOffset));
            yOffset += lineHeight + 4;

            formattedText = new FormattedText(_statusText,
                System.Globalization.CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight, headerTypeface, 14, headerPulseBrush, dpi);
            ctx.DrawText(formattedText, new Point(x, yOffset));
            yOffset += lineHeight + 8;

            ctx.DrawLine(new Pen(lineBrush, 1), new Point(x, yOffset), new Point(x + width, yOffset));
            yOffset += 8;

            var labelTypeface = new Typeface(headerFont, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

            RenderHudItem(ctx, "CITY STATUS", _statusText == "SCANNING..." ? "SCANNING" : "NORMAL",
                x, yOffset, labelBrush, valueBrush, labelTypeface, lineHeight, dpi);
            yOffset += lineHeight + 4;

            var threatBrush = new SolidColorBrush(Color.FromArgb(200, 255, 180, 50));
            threatBrush.Freeze();
            RenderHudItem(ctx, "THREAT LEVEL", _threatLevel,
                x, yOffset, labelBrush, threatBrush, labelTypeface, lineHeight, dpi);
            yOffset += lineHeight + 4;

            RenderHudItem(ctx, "PATROL STATUS", _patrolStatus,
                x, yOffset, labelBrush, valueBrush, labelTypeface, lineHeight, dpi);
            yOffset += lineHeight + 4;

            var systemBrush = new SolidColorBrush(Color.FromArgb(200, 80, 220, 120));
            systemBrush.Freeze();
            RenderHudItem(ctx, "SYSTEM", _systemStatus,
                x, yOffset, labelBrush, systemBrush, labelTypeface, lineHeight, dpi);
            yOffset += lineHeight + 8;

            ctx.DrawLine(new Pen(lineBrush, 1), new Point(x, yOffset), new Point(x + width, yOffset));
        }

        private void RenderHudItem(DrawingContext ctx, string label, string value,
            double x, double y, Brush labelBrush, Brush valueBrush,
            Typeface typeface, double lineHeight, double dpi)
        {
            var labelText = new FormattedText(label,
                System.Globalization.CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight, typeface, 10, labelBrush, dpi);
            ctx.DrawText(labelText, new Point(x, y));

            var valueText = new FormattedText(value,
                System.Globalization.CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight, typeface, 11, valueBrush, dpi);
            ctx.DrawText(valueText, new Point(x + 130, y));
        }

        private void RenderBottomRightHud(DrawingContext ctx, double x, double y, double width, double time, float speed)
        {
            var timeBrush = new SolidColorBrush(Color.FromArgb(200, 220, 230, 240));
            timeBrush.Freeze();

            var dateBrush = new SolidColorBrush(Color.FromArgb(150, 150, 160, 180));
            dateBrush.Freeze();

            var lineBrush = new SolidColorBrush(Color.FromArgb(60, 100, 120, 160));
            lineBrush.Freeze();

            var font = new FontFamily("Consolas, Courier New");
            var timeTypeface = new Typeface(font, FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
            var dateTypeface = new Typeface(font, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

            const double dpi = 96.0;

            ctx.DrawLine(new Pen(lineBrush, 1), new Point(x, y), new Point(x + width, y));
            y += 8;

            var label = new FormattedText("TIME",
                System.Globalization.CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight, dateTypeface, 10, dateBrush, dpi);
            ctx.DrawText(label, new Point(x, y));
            y += 16;

            DateTime now = DateTime.Now;
            string timeStr = now.ToString("HH:mm:ss");
            var timeText = new FormattedText(timeStr,
                System.Globalization.CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight, timeTypeface, 20, timeBrush, dpi);
            ctx.DrawText(timeText, new Point(x, y));
            y += 28;

            label = new FormattedText("DATE",
                System.Globalization.CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight, dateTypeface, 10, dateBrush, dpi);
            ctx.DrawText(label, new Point(x, y));
            y += 16;

            string dateStr = now.ToString("dd MMM yyyy").ToUpper();
            var dateText = new FormattedText(dateStr,
                System.Globalization.CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight, dateTypeface, 14, dateBrush, dpi);
            ctx.DrawText(dateText, new Point(x, y));
        }

        private void RenderScanLine(DrawingContext ctx, double width, double height, double time)
        {
            double scanY = _scanLine * height;
            var scanBrush = new SolidColorBrush(Color.FromArgb(40, 100, 200, 255));
            scanBrush.Freeze();

            var scanPen = new Pen(scanBrush, 2);
            scanPen.Freeze();

            ctx.DrawLine(scanPen, new Point(0, scanY), new Point(width, scanY));

            var glowBrush = new LinearGradientBrush(
                Color.FromArgb(20, 100, 200, 255),
                Color.FromArgb(0, 100, 200, 255),
                new Point(0, 0), new Point(0, 1));
            ctx.DrawRectangle(glowBrush, null, new Rect(0, scanY - 20, width, 40));
        }

        private void RenderSpiderSenseOverlay(DrawingContext ctx, double width, double height, double time)
        {
            double alpha = 1.0;
            if (_senseTimer < 0.5)
                alpha = _senseTimer / 0.5;
            else if (_senseTimer > 3.5)
                alpha = Math.Max(0, (4.0 - _senseTimer) / 0.5);

            double pulseRadius = (_senseTimer % 1.0) * Math.Min(width, height) * 0.5;
            double pulseAlpha = alpha * (1.0 - (_senseTimer % 1.0)) * 0.4;

            var pulseBrush = new SolidColorBrush(Color.FromArgb(
                (byte)(pulseAlpha * 255), 255, 50, 50));
            pulseBrush.Freeze();

            var pulsePen = new Pen(pulseBrush, 2);
            pulsePen.Freeze();

            Point center = new Point(width / 2, height / 2);
            ctx.DrawEllipse(null, pulsePen, center, pulseRadius, pulseRadius);

            var font = new FontFamily("Consolas, Courier New");
            var typeface = new Typeface(font, FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);

            byte textAlpha = (byte)(alpha * 255);
            var textBrush = new SolidColorBrush(Color.FromArgb(textAlpha, 255, 60, 60));
            textBrush.Freeze();

            const double dpi = 96.0;
            var text = new FormattedText(_senseText,
                System.Globalization.CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight, typeface, 18, textBrush, dpi);

            double textX = width / 2 - text.Width / 2;
            double textY = height / 2 + pulseRadius + 20;
            ctx.DrawText(text, new Point(textX, textY));
        }

        private void RenderGlitch(DrawingContext ctx, double width, double height, double time)
        {
            var glitchBrush = new SolidColorBrush(Color.FromArgb(30, 255, 50, 50));
            glitchBrush.Freeze();

            for (int i = 0; i < 3; i++)
            {
                double y = _random.NextDouble() * height;
                double h = 2 + _random.NextDouble() * 4;
                double offset = (_random.NextDouble() - 0.5) * 10;

                ctx.PushTransform(new TranslateTransform(offset, 0));
                ctx.DrawRectangle(glitchBrush, null, new Rect(0, y, width, h));
                ctx.Pop();
            }
        }

        private void RenderCornerDecorations(DrawingContext ctx, double width, double height, double time)
        {
            var cornerBrush = new SolidColorBrush(Color.FromArgb(80, 100, 120, 160));
            cornerBrush.Freeze();

            var pen = new Pen(cornerBrush, 1);
            pen.Freeze();

            double cornerSize = 30;
            double margin = 15;

            ctx.DrawLine(pen, new Point(margin, margin), new Point(margin + cornerSize, margin));
            ctx.DrawLine(pen, new Point(margin, margin), new Point(margin, margin + cornerSize));

            ctx.DrawLine(pen, new Point(width - margin, margin), new Point(width - margin - cornerSize, margin));
            ctx.DrawLine(pen, new Point(width - margin, margin), new Point(width - margin, margin + cornerSize));

            ctx.DrawLine(pen, new Point(margin, height - margin), new Point(margin + cornerSize, height - margin));
            ctx.DrawLine(pen, new Point(margin, height - margin), new Point(margin, height - margin - cornerSize));

            ctx.DrawLine(pen, new Point(width - margin, height - margin), new Point(width - margin - cornerSize, height - margin));
            ctx.DrawLine(pen, new Point(width - margin, height - margin), new Point(width - margin, height - margin - cornerSize));
        }
    }
}
