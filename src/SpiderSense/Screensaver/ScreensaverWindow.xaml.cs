using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace SpiderSense.Screensaver
{
    public partial class ScreensaverWindow : Window
    {
        private readonly DrawingGroup _scene = new();
        private readonly System.Diagnostics.Stopwatch _clock = new();
        private double _prevTime;
        private bool _isDemo;
        private bool _mouseInit;
        private Point _mouseLast;
        private DateTime _mouseMovedAt;
        private const int MouseThresh = 15;
        private const int MouseDelay = 600;

        // Spider-Man
        private double _sx = -200, _sy, _stx, _sty, _sarc, _st;
        private int _ss; // 0=idle 1=web 2=swing 3=fade
        private double _swait;

        // Webs
        private struct Web { public double X, Y, Angle, Rad, Prog, Fade; public int Strands, Rings; }
        private readonly System.Collections.Generic.List<Web> _webs = new();
        private double _wt;

        // Sense/scan/glitch
        private double _senseT; private bool _senseOn; private string _senseTxt = "";
        private double _scanY = -1;
        private double _glt; private bool _glitch;

        // Events
        private double _evtT, _evtCD = 10;

        // Particles
        private struct P { public double X, Y, VX, VY, Life, Sz; public Color C; }
        private readonly System.Collections.Generic.List<P> _pts = new();

        // City
        private struct B { public double X, Y, W, H; public bool Ant; }
        private readonly System.Collections.Generic.List<B> _blds = new();
        private bool _cityOk;
        private readonly Random _rng = new();

        public ScreensaverWindow(bool demo)
        {
            _isDemo = demo;
            InitializeComponent();

            if (demo)
            {
                Title = "SpiderSense - Demo (Esc/click to close)";
                WindowStartupLocation = WindowStartupLocation.CenterScreen;
                Width = 1280; Height = 720;
                WindowStyle = WindowStyle.ToolWindow;
                ResizeMode = ResizeMode.CanResize;
                Cursor = Cursors.Arrow;
            }
            else
            {
                WindowStyle = WindowStyle.None;
                WindowState = WindowState.Maximized;
                Topmost = true;
                ShowInTaskbar = false;
                ResizeMode = ResizeMode.NoResize;
                Cursor = Cursors.None;
                Background = Brushes.Black;
            }

            // Set content to a DrawingImage backed by our scene
            var img = new System.Windows.Controls.Image
            {
                Source = new DrawingImage(_scene),
                Stretch = Stretch.None
            };
            Content = img;

            CompositionTarget.Rendering += OnFrame;
            Loaded += (_, _) => { GenCity(); _clock.Start(); _evtCD = 5 + _rng.NextDouble() * 8; Focus(); Activate(); };
            Closed += (_, _) => { CompositionTarget.Rendering -= OnFrame; _clock.Stop(); };
            KeyDown += (_, _) => Quit();
            MouseDown += (_, _) => Quit();
            MouseMove += OnMouse;
        }

        private void OnMouse(object s, MouseEventArgs e)
        {
            if (_isDemo) return;
            var p = e.GetPosition(this);
            if (!_mouseInit) { _mouseLast = p; _mouseMovedAt = DateTime.Now; _mouseInit = true; return; }
            if ((Math.Abs(p.X - _mouseLast.X) > MouseThresh || Math.Abs(p.Y - _mouseLast.Y) > MouseThresh)
                && (DateTime.Now - _mouseMovedAt).TotalMilliseconds > MouseDelay) Quit();
            _mouseLast = p; _mouseMovedAt = DateTime.Now;
        }

        private void Quit() { CompositionTarget.Rendering -= OnFrame; _clock.Stop(); Application.Current.Shutdown(); }

        // ============ FRAME ============
        private void OnFrame(object? s, EventArgs e)
        {
            if (!IsLoaded || ActualWidth <= 0 || ActualHeight <= 0) return;
            double w = ActualWidth, h = ActualHeight;
            double t = _clock.Elapsed.TotalSeconds;
            double dt = Math.Min(t - _prevTime, 0.05);
            _prevTime = t;
            if (!_cityOk) GenCity();

            using (var ctx = _scene.Open())
            {
                Draw(ctx, w, h, t, dt);
            }
        }

        private void Draw(DrawingContext ctx, double w, double h, double t, double dt)
        {
            // === BACKGROUND ===
            var bg = new LinearGradientBrush(Color.FromRgb(3, 5, 15), Color.FromRgb(8, 10, 22), 0); bg.Freeze();
            ctx.DrawRectangle(bg, null, new Rect(0, 0, w, h));
            var atmo = new LinearGradientBrush(Color.FromArgb(18, 180, 20, 50), Color.FromArgb(12, 30, 50, 180), 0); atmo.Freeze();
            ctx.DrawRectangle(atmo, null, new Rect(0, 0, w, h));

            DrawCity(ctx, w, h, t);
            TickWebs(dt, w, h); DrawWebs(ctx, t);
            TickSpider(dt, w, h, t); DrawSpider(ctx, t);
            TickPts(dt, w, h); DrawPts(ctx);
            TickHUD(dt, t); DrawHUD(ctx, w, h, t);
            if (_senseOn) DrawSense(ctx, w, h, t);
            if (_scanY >= 0) { _scanY += h * dt * 0.8; if (_scanY > h) _scanY = -1; else { var sp = new Pen(new SolidColorBrush(Color.FromArgb(50, 80, 180, 255)), 2); sp.Freeze(); ctx.DrawLine(sp, new Point(0, _scanY), new Point(w, _scanY)); } }
            if (_glitch) { var gb = new SolidColorBrush(Color.FromArgb(25, 255, 40, 40)); gb.Freeze(); for (int i = 0; i < 4; i++) ctx.DrawRectangle(gb, null, new Rect((_rng.NextDouble() - 0.5) * 12, _rng.NextDouble() * h, w, 1 + _rng.NextDouble() * 4)); }
            DrawCorners(ctx, w, h);
            DrawLogo(ctx, w, h, t);
        }

        // === CITY ===
        private void GenCity()
        {
            _blds.Clear();
            double w = ActualWidth, h = ActualHeight;
            if (w <= 0 || h <= 0) return;
            double x = -10;
            while (x < w + 80)
            {
                double bw = 35 + _rng.Next(90);
                double bh = 80 + _rng.Next((int)(h * 0.55));
                _blds.Add(new B { X = x, Y = h - bh, W = bw, H = bh, Ant = _rng.NextDouble() > 0.65 });
                x += bw + _rng.Next(4);
            }
            _cityOk = true;
        }

        private void DrawCity(DrawingContext ctx, double w, double h, double t)
        {
            var far = new SolidColorBrush(Color.FromArgb(35, 12, 15, 30)); far.Freeze();
            foreach (var b in _blds) ctx.DrawRectangle(far, null, new Rect(b.X + Math.Sin(t * 0.008) * 2, b.Y + 25, b.W, b.H));

            foreach (var b in _blds)
            {
                var body = new SolidColorBrush(Color.FromArgb(200, 6, 8, 18)); body.Freeze();
                ctx.DrawRectangle(body, null, new Rect(b.X, b.Y, b.W, b.H));
                var roof = new Pen(new SolidColorBrush(Color.FromArgb(120, 200, 30, 50)), 1); roof.Freeze();
                ctx.DrawLine(roof, new Point(b.X, b.Y), new Point(b.X + b.W, b.Y));

                for (double wx = b.X + 5; wx < b.X + b.W - 5; wx += 9)
                    for (double wy = b.Y + 10; wy < b.Y + b.H - 5; wy += 9)
                    {
                        if (_rng.NextDouble() > 0.45) continue;
                        double fl = Math.Sin(t * (0.8 + _rng.NextDouble() * 1.5) + wx * 0.1 + wy * 0.1) * 0.3 + 0.7;
                        byte a = (byte)(fl * 130);
                        Color wc = _rng.NextDouble() > 0.82 ? Color.FromArgb(a, 255, 200, 120) : Color.FromArgb(a, 170, 190, 255);
                        var wb = new SolidColorBrush(wc); wb.Freeze();
                        ctx.DrawRectangle(wb, null, new Rect(wx, wy, 3, 3));
                    }

                if (b.Ant)
                {
                    var ap = new Pen(new SolidColorBrush(Color.FromArgb(50, 100, 100, 140)), 1); ap.Freeze();
                    double ax = b.X + b.W / 2;
                    ctx.DrawLine(ap, new Point(ax, b.Y), new Point(ax, b.Y - 18));
                    double bl = Math.Sin(t * 2.5 + b.X) * 0.5 + 0.5;
                    var lb = new SolidColorBrush(Color.FromArgb((byte)(bl * 230), 255, 25, 25)); lb.Freeze();
                    ctx.DrawEllipse(lb, null, new Point(ax, b.Y - 18), 2.5, 2.5);
                }
            }

            var haze = new LinearGradientBrush(Color.FromArgb(40, 4, 6, 16), Color.FromArgb(0, 4, 6, 16), 0); haze.Freeze();
            ctx.DrawRectangle(haze, null, new Rect(0, h * 0.75, w, h * 0.25));
        }

        // === SPIDER-MAN ===
        private void TickSpider(double dt, double w, double h, double t)
        {
            switch (_ss)
            {
                case 0:
                    _swait += dt;
                    if (_swait > _evtCD && _webs.Count == 0)
                    {
                        bool L = _rng.NextDouble() > 0.5;
                        _sx = L ? -60 : w + 60; _sy = h * (0.08 + _rng.NextDouble() * 0.22);
                        _stx = L ? w + 60 : -60; _sty = h * (0.12 + _rng.NextDouble() * 0.18);
                        _sarc = h * (0.12 + _rng.NextDouble() * 0.15);
                        _ss = 1; _st = 0; _swait = 0;
                        _evtCD = 6 + _rng.NextDouble() * 12;
                    }
                    break;
                case 1: _st += dt * 3.5; if (_st >= 1) { _ss = 2; _st = 0; } break;
                case 2:
                    _st += dt * 0.55;
                    _sx += (_stx - _sx) * dt * 2;
                    _sy += (_sty - _sy) * dt * 2;
                    double arc = -4 * _sarc * _st * (1 - _st);
                    _sy += arc * dt * 3;
                    if (_st >= 1) { _ss = 3; _st = 0; }
                    break;
                case 3: _st += dt * 2.5; if (_st >= 1) { _ss = 0; _st = 0; } break;
            }
        }

        private void DrawSpider(DrawingContext ctx, double t)
        {
            if (_ss == 0) return;
            double a = _ss == 3 ? 1 - _st : 1;

            if (_ss == 1 || _ss == 2)
            {
                double ax = (_sx + _stx) / 2, ay = Math.Min(_sy, _sty) - _sarc * 1.8;
                var wp = new Pen(new SolidColorBrush(Color.FromArgb((byte)(a * 200), 200, 215, 235)), 1.5); wp.Freeze();
                ctx.DrawLine(wp, new Point(ax, ay), new Point(_sx, _sy));
            }

            byte ba = (byte)(a * 230);
            var br = new SolidColorBrush(Color.FromArgb(ba, 200, 20, 40)); br.Freeze();
            var lp = new Pen(br, 2); lp.Freeze();
            ctx.DrawEllipse(br, null, new Point(_sx, _sy), 9, 11);
            ctx.DrawEllipse(br, null, new Point(_sx, _sy - 13), 6, 6);

            for (int sd = -1; sd <= 1; sd += 2)
                for (int lg = 0; lg < 4; lg++)
                {
                    double ang = (lg - 1.5) * 0.45 * sd;
                    double wv = Math.Sin(t * 4.5 + lg * 1.3) * 3;
                    double kx = _sx + Math.Cos(ang + Math.PI / 2) * 11 * sd;
                    double ky = _sy + Math.Sin(ang + Math.PI / 2) * 7 + wv;
                    ctx.DrawLine(lp, new Point(_sx, _sy), new Point(kx, ky));
                    ctx.DrawLine(lp, new Point(kx, ky), new Point(kx + Math.Cos(ang) * 15 * sd, ky + 9 + wv * 0.4));
                }
        }

        // === WEBS ===
        private void TickWebs(double dt, double w, double h)
        {
            _wt += dt;
            if (_wt > 10 + _rng.NextDouble() * 6 && _webs.Count < 2)
            {
                _wt = 0;
                int c = _rng.Next(4);
                _webs.Add(new Web { X = c % 2 == 0 ? 0 : w, Y = c < 2 ? 0 : h, Angle = _rng.NextDouble() * 0.5, Rad = 100 + _rng.Next(180), Prog = 0, Fade = 1, Strands = 6 + _rng.Next(6), Rings = 3 + _rng.Next(4) });
            }
            for (int i = _webs.Count - 1; i >= 0; i--)
            {
                var ww = _webs[i];
                if (ww.Prog < 1) ww.Prog = Math.Min(1, ww.Prog + dt * 1.3);
                else ww.Fade -= dt * 0.22;
                if (ww.Fade <= 0) { _webs.RemoveAt(i); continue; }
                _webs[i] = ww;
            }
        }

        private void DrawWebs(DrawingContext ctx, double t)
        {
            foreach (var w in _webs)
            {
                double al = w.Fade; if (al <= 0) continue;
                double r = w.Rad * w.Prog;
                var sp = new Pen(new SolidColorBrush(Color.FromArgb((byte)(al * 110), 200, 215, 235)), 0.8); sp.Freeze();
                var rp = new Pen(new SolidColorBrush(Color.FromArgb((byte)(al * 75), 180, 195, 215)), 0.5); rp.Freeze();

                for (int i = 0; i < w.Strands; i++)
                {
                    double a = Math.PI * 2 / w.Strands * i + w.Angle;
                    ctx.DrawLine(sp, new Point(w.X, w.Y), new Point(w.X + Math.Cos(a) * r, w.Y + Math.Sin(a) * r));
                }

                for (int rn = 1; rn <= w.Rings; rn++)
                {
                    double rr = r * rn / w.Rings; if (rr < 4) continue;
                    var geo = new StreamGeometry();
                    using (var sg = geo.Open())
                    {
                        bool first = true;
                        for (int i = 0; i <= 40; i++)
                        {
                            double a = Math.PI * 2 / 40 * i;
                            double wv = Math.Sin(a * 3 + t * 0.4) * 2;
                            double px = w.X + Math.Cos(a) * (rr + wv);
                            double py = w.Y + Math.Sin(a) * (rr + wv);
                            if (first) { sg.BeginFigure(new Point(px, py), true, false); first = false; }
                            else sg.LineTo(new Point(px, py), true, false);
                        }
                    }
                    geo.Freeze();
                    ctx.DrawGeometry(null, rp, geo);
                }
            }
        }

        // === PARTICLES ===
        private void TickPts(double dt, double w, double h)
        {
            if (_pts.Count < 40 && _rng.NextDouble() < 0.06)
                _pts.Add(new P { X = _rng.NextDouble() * w, Y = _rng.NextDouble() * h, VX = (_rng.NextDouble() - 0.5) * 10, VY = -4 - _rng.NextDouble() * 7, Life = 1, Sz = 1 + _rng.NextDouble() * 2, C = _rng.NextDouble() > 0.5 ? Color.FromArgb(70, 200, 50, 50) : Color.FromArgb(55, 70, 110, 200) });
            for (int i = _pts.Count - 1; i >= 0; i--)
            {
                var p = _pts[i]; p.X += p.VX * dt; p.Y += p.VY * dt; p.Life -= dt * 0.12;
                if (p.Life <= 0 || p.Y < -10) { _pts.RemoveAt(i); continue; } _pts[i] = p;
            }
        }

        private void DrawPts(DrawingContext ctx)
        {
            foreach (var p in _pts)
            {
                var b = new SolidColorBrush(Color.FromArgb((byte)(p.Life * 90), p.C.R, p.C.G, p.C.B)); b.Freeze();
                ctx.DrawEllipse(b, null, new Point(p.X, p.Y), p.Sz, p.Sz);
            }
        }

        // === HUD ===
        private void TickHUD(double dt, double t)
        {
            if (_senseOn) { _senseT += dt; if (_senseT > 4) { _senseOn = false; _senseTxt = ""; } else if (_senseT > 2.5) _senseTxt = "ALL CLEAR"; }
            _glt += dt; if (_glt > 5 + _rng.NextDouble() * 8) { _glitch = true; _glt = 0; }
            if (_glitch && _rng.NextDouble() < 0.12) _glitch = false;
            _evtT += dt;
            if (_evtT >= _evtCD) { _evtT = 0; _evtCD = 7 + _rng.NextDouble() * 12; FireEvt(); }
        }

        private void FireEvt()
        {
            switch (_rng.Next(5))
            {
                case 0: _senseOn = true; _senseT = 0; _senseTxt = "SPIDER-SENSE DETECTED"; break;
                case 1: _scanY = 0; break;
                case 2:
                    if (_webs.Count < 2)
                    {
                        int c = _rng.Next(4);
                        _webs.Add(new Web { X = c % 2 == 0 ? 0 : ActualWidth, Y = c < 2 ? 0 : ActualHeight, Angle = _rng.NextDouble() * 0.5, Rad = 100 + _rng.Next(160), Prog = 0, Fade = 1, Strands = 6 + _rng.Next(6), Rings = 3 + _rng.Next(4) });
                    }
                    break;
                case 3:
                    if (_ss == 0)
                    {
                        bool L = _rng.NextDouble() > 0.5;
                        _sx = L ? -60 : ActualWidth + 60; _sy = ActualHeight * (0.08 + _rng.NextDouble() * 0.22);
                        _stx = L ? ActualWidth + 60 : -60; _sty = ActualHeight * (0.12 + _rng.NextDouble() * 0.18);
                        _sarc = ActualHeight * (0.12 + _rng.NextDouble() * 0.15);
                        _ss = 1; _st = 0;
                    }
                    break;
                case 4: _glitch = true; _glt = 0; break;
            }
        }

        private void DrawHUD(DrawingContext ctx, double w, double h, double t)
        {
            const double D = 96;
            var f = new FontFamily("Consolas, Courier New");
            var ht = new Typeface(f, FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
            var lt = new Typeface(f, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

            double pulse = Math.Sin(t * 2) * 0.15 + 0.85;
            var hRed = new SolidColorBrush(Color.FromArgb((byte)(pulse * 220), 255, 40, 50)); hRed.Freeze();
            var lbl = new SolidColorBrush(Color.FromArgb(160, 140, 150, 170)); lbl.Freeze();
            var vl = new SolidColorBrush(Color.FromArgb(230, 210, 220, 235)); vl.Freeze();
            var grn = new SolidColorBrush(Color.FromArgb(200, 70, 210, 110)); grn.Freeze();
            var yel = new SolidColorBrush(Color.FromArgb(200, 255, 180, 50)); yel.Freeze();
            var sep = new Pen(new SolidColorBrush(Color.FromArgb(55, 120, 140, 180)), 1); sep.Freeze();

            double mx = 35, my = 35;
            var ft = new FormattedText("SPIDER-SENSE", System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, ht, 20, hRed, D);
            ctx.DrawText(ft, new Point(mx, my)); my += 28;
            ft = new FormattedText("ACTIVE", System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, ht, 15, hRed, D);
            ctx.DrawText(ft, new Point(mx, my)); my += 32;
            ctx.DrawLine(sep, new Point(mx, my), new Point(mx + 260, my)); my += 14;

            HL(ctx, "CITY STATUS", "NORMAL", mx, my, lbl, vl, lt, D); my += 22;
            HL(ctx, "THREAT LEVEL", "LOW", mx, my, lbl, yel, lt, D); my += 22;
            HL(ctx, "PATROL", "IDLE", mx, my, lbl, vl, lt, D); my += 22;
            HL(ctx, "SYSTEM", "ONLINE", mx, my, lbl, grn, lt, D); my += 30;
            ctx.DrawLine(sep, new Point(mx, my), new Point(mx + 260, my));

            double rx = w - 35 - 220, ry = h - 35 - 105;
            ctx.DrawLine(sep, new Point(rx, ry), new Point(rx + 220, ry)); ry += 12;
            ft = new FormattedText("TIME", System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, lt, 10, lbl, D); ctx.DrawText(ft, new Point(rx, ry)); ry += 16;
            ft = new FormattedText(DateTime.Now.ToString("HH:mm:ss"), System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, ht, 24, vl, D); ctx.DrawText(ft, new Point(rx, ry)); ry += 34;
            ft = new FormattedText("DATE", System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, lt, 10, lbl, D); ctx.DrawText(ft, new Point(rx, ry)); ry += 16;
            ft = new FormattedText(DateTime.Now.ToString("dd MMM yyyy").ToUpper(), System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, lt, 13, lbl, D); ctx.DrawText(ft, new Point(rx, ry));

            var gp = new SolidColorBrush(Color.FromArgb((byte)(pulse * 200), 60, 200, 120)); gp.Freeze();
            ft = new FormattedText("PATROL STATUS", System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, lt, 10, lbl, D); ctx.DrawText(ft, new Point(w - 200, 35));
            ft = new FormattedText("MONITORING", System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, ht, 12, gp, D); ctx.DrawText(ft, new Point(w - 200, 52));
            ctx.DrawEllipse(gp, null, new Point(w - 212, 58), 3, 3);
        }

        private static void HL(DrawingContext ctx, string l, string v, double x, double y, Brush lb, Brush vb, Typeface t, double d)
        {
            var fl = new FormattedText(l, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, t, 10, lb, d); ctx.DrawText(fl, new Point(x, y));
            var fv = new FormattedText(v, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, t, 11, vb, d); ctx.DrawText(fv, new Point(x + 120, y));
        }

        // === SPIDER-SENSE OVERLAY ===
        private void DrawSense(DrawingContext ctx, double w, double h, double t)
        {
            double a = 1;
            if (_senseT < 0.5) a = _senseT / 0.5; else if (_senseT > 3.5) a = Math.Max(0, (4 - _senseT) / 0.5);

            double r1 = (_senseT % 1) * Math.Min(w, h) * 0.4;
            double a1 = a * (1 - (_senseT % 1)) * 0.5;
            var p1 = new Pen(new SolidColorBrush(Color.FromArgb((byte)(a1 * 255), 255, 40, 50)), 2.5); p1.Freeze();
            ctx.DrawEllipse(null, p1, new Point(w / 2, h / 2), r1, r1);

            double r2 = ((_senseT + 0.3) % 1) * Math.Min(w, h) * 0.4;
            double a2 = a * (1 - ((_senseT + 0.3) % 1)) * 0.3;
            if (a2 > 0) { var p2 = new Pen(new SolidColorBrush(Color.FromArgb((byte)(a2 * 255), 255, 60, 60)), 1.5); p2.Freeze(); ctx.DrawEllipse(null, p2, new Point(w / 2, h / 2), r2, r2); }

            var f = new FontFamily("Consolas, Courier New");
            var tp = new Typeface(f, FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
            var tb = new SolidColorBrush(Color.FromArgb((byte)(a * 255), 255, 50, 50)); tb.Freeze();
            var ft = new FormattedText(_senseTxt, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, tp, 20, tb, 96);
            ctx.DrawText(ft, new Point(w / 2 - ft.Width / 2, h / 2 + r1 + 25));
        }

        // === CORNERS ===
        private void DrawCorners(DrawingContext ctx, double w, double h)
        {
            var p = new Pen(new SolidColorBrush(Color.FromArgb(75, 120, 140, 180)), 1); p.Freeze();
            double s = 35, m = 20;
            ctx.DrawLine(p, new Point(m, m), new Point(m + s, m)); ctx.DrawLine(p, new Point(m, m), new Point(m, m + s));
            ctx.DrawLine(p, new Point(w - m, m), new Point(w - m - s, m)); ctx.DrawLine(p, new Point(w - m, m), new Point(w - m, m + s));
            ctx.DrawLine(p, new Point(m, h - m), new Point(m + s, h - m)); ctx.DrawLine(p, new Point(m, h - m), new Point(m, h - m - s));
            ctx.DrawLine(p, new Point(w - m, h - m), new Point(w - m - s, h - m)); ctx.DrawLine(p, new Point(w - m, h - m), new Point(w - m, h - m - s));
        }

        // === LOGO ===
        private void DrawLogo(DrawingContext ctx, double w, double h, double t)
        {
            double al = 50 + Math.Sin(t * 0.5) * 20;
            var br = new SolidColorBrush(Color.FromArgb((byte)al, 200, 30, 50)); br.Freeze();
            var pn = new Pen(br, 1.5); pn.Freeze();
            double cx = w / 2, cy = 22, sz = 9;

            ctx.DrawEllipse(br, null, new Point(cx, cy), sz * 0.5, sz * 0.7);
            ctx.DrawEllipse(br, null, new Point(cx, cy - sz), sz * 0.35, sz * 0.35);

            for (int sd = -1; sd <= 1; sd += 2)
                for (int lg = 0; lg < 4; lg++)
                {
                    double a = (lg - 1.5) * 0.5 * sd;
                    double wv = Math.Sin(t * 2 + lg) * 1.5;
                    double kx = cx + Math.Cos(a + Math.PI / 2) * sz * 0.8 * sd;
                    double ky = cy + Math.Sin(a + Math.PI / 2) * sz * 0.5 + wv;
                    ctx.DrawLine(pn, new Point(cx, cy), new Point(kx, ky));
                    ctx.DrawLine(pn, new Point(kx, ky), new Point(kx + Math.Cos(a) * sz * 1.1 * sd, ky + sz * 0.5));
                }
        }
    }
}
