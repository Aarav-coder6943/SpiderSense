using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Windows.Interop;
using SpiderSense.Core;
using SpiderSense.Rendering;
using SpiderSense.Events;

namespace SpiderSense.Screensaver
{
    public partial class PreviewWindow : Window
    {
        private readonly CityRenderer _city;
        private readonly ParticleSystem _particles;
        private readonly WebRenderer _web;
        private readonly SpiderManRenderer _spider;
        private readonly HudRenderer _hud;
        private readonly ScreensaverEventManager _events;
        private readonly ScreensaverSettings _settings;

        private readonly DispatcherTimer _renderTimer;
        private readonly System.Diagnostics.Stopwatch _timeStopwatch;
        private double _lastTime;

        public PreviewWindow(ScreensaverSettings settings, IntPtr parentHandle)
        {
            InitializeComponent();

            _settings = settings;

            _city = new CityRenderer();
            _particles = new ParticleSystem();
            _web = new WebRenderer();
            _spider = new SpiderManRenderer();
            _hud = new HudRenderer();
            _events = new ScreensaverEventManager(_city, _web, _spider, _hud);

            _renderTimer = new DispatcherTimer(DispatcherPriority.Render);
            _timeStopwatch = new System.Diagnostics.Stopwatch();

            // Configure as preview window
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            ResizeMode = ResizeMode.NoResize;
            Topmost = false;

            // Set up content
            var image = new System.Windows.Controls.Image { Stretch = Stretch.None };
            this.Content = image;

            _renderTimer.Tick += OnRenderTick;
            Loaded += (s, e) => SetupPreview(parentHandle);
            Closing += (s, e) =>
            {
                _renderTimer.Stop();
                _timeStopwatch.Stop();
            };
        }

        private void SetupPreview(IntPtr parentHandle)
        {
            if (parentHandle == IntPtr.Zero) return;

            var helper = new WindowInteropHelper(this);
            // Set parent window
            SetParent(helper.Handle, parentHandle);

            _renderTimer.Interval = TimeSpan.FromSeconds(1.0 / 30);
            _timeStopwatch.Start();
            _lastTime = 0;
            _renderTimer.Start();
        }

        private void OnRenderTick(object? sender, EventArgs e)
        {
            if (!IsLoaded || ActualWidth <= 0 || ActualHeight <= 0) return;

            double currentTime = _timeStopwatch.Elapsed.TotalSeconds;
            double deltaTime = currentTime - _lastTime;
            _lastTime = currentTime;

            float speed = _settings.AnimationSpeed;

            var visual = new DrawingVisual();
            using (var ctx = visual.RenderOpen())
            {
                var bgBrush = new LinearGradientBrush(
                    Color.FromRgb(5, 8, 18),
                    Color.FromRgb(10, 12, 25),
                    new Point(0, 0), new Point(0, 1));
                bgBrush.Freeze();
                ctx.DrawRectangle(bgBrush, null, new Rect(0, 0, ActualWidth, ActualHeight));

                _city.Render(ctx, ActualWidth, ActualHeight, currentTime, speed);
                _particles.Update(currentTime, deltaTime, speed, ActualWidth, ActualHeight);
                _particles.Render(ctx);
                _web.Update(deltaTime, speed);
                _web.Render(ctx, currentTime);
                _spider.Update(deltaTime, speed);
                _spider.Render(ctx, currentTime, speed);
                _hud.Update(deltaTime, currentTime, speed);
                if (_settings.HudEnabled)
                    _hud.Render(ctx, ActualWidth, ActualHeight, currentTime, speed);
            }

            var bmp = new RenderTargetBitmap(
                (int)ActualWidth, (int)ActualHeight,
                96, 96, PixelFormats.Pbgra32);
            bmp.Render(visual);
            bmp.Freeze();

            var image = (System.Windows.Controls.Image)this.Content;
            image.Source = bmp;
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);
    }
}
