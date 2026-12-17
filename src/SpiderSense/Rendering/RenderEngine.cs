using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace SpiderSense.Rendering
{
    public class RenderEngine : IDisposable
    {
        private readonly DispatcherTimer _renderTimer;
        private readonly Stopwatch _frameStopwatch;
        private readonly Stopwatch _uptimeStopwatch;
        private TimeSpan _lastFrameTime;
        private bool _isRunning;
        private int _targetFps = 45;
        private double _actualFps;
        private int _frameCount;

        public event Action<RenderContext>? OnRender;
        public event Action<double>? OnFpsUpdate;

        public bool IsRunning => _isRunning;
        public double ActualFps => _actualFps;
        public double ElapsedSeconds => _uptimeStopwatch.Elapsed.TotalSeconds;

        public RenderEngine()
        {
            _renderTimer = new DispatcherTimer(DispatcherPriority.Render);
            _frameStopwatch = new Stopwatch();
            _uptimeStopwatch = new Stopwatch();
            _renderTimer.Tick += OnRenderTick;
        }

        public void SetTargetFps(int fps)
        {
            _targetFps = Math.Max(10, Math.Min(120, fps));
            if (_isRunning)
            {
                _renderTimer.Interval = TimeSpan.FromSeconds(1.0 / _targetFps);
            }
        }

        public void Start()
        {
            if (_isRunning) return;

            _isRunning = true;
            _frameCount = 0;
            _lastFrameTime = TimeSpan.Zero;
            _frameStopwatch.Start();
            _uptimeStopwatch.Start();
            _renderTimer.Interval = TimeSpan.FromSeconds(1.0 / _targetFps);
            _renderTimer.Start();
        }

        public void Stop()
        {
            if (!_isRunning) return;

            _isRunning = false;
            _renderTimer.Stop();
            _frameStopwatch.Stop();
            _uptimeStopwatch.Stop();
        }

        public void Pause()
        {
            _renderTimer.Stop();
            _frameStopwatch.Stop();
        }

        public void Resume()
        {
            if (_isRunning)
            {
                _frameStopwatch.Start();
                _renderTimer.Start();
            }
        }

        private void OnRenderTick(object? sender, EventArgs e)
        {
            _frameCount++;

            TimeSpan currentTime = _frameStopwatch.Elapsed;
            double deltaTime = (currentTime - _lastFrameTime).TotalSeconds;
            _lastFrameTime = currentTime;

            // Update FPS calculation every second
            if (_frameCount % _targetFps == 0)
            {
                _actualFps = _targetFps; // Approximate
                OnFpsUpdate?.Invoke(_actualFps);
            }

            var context = new RenderContext
            {
                DeltaTime = deltaTime,
                TotalTime = currentTime.TotalSeconds,
                FrameCount = _frameCount
            };

            OnRender?.Invoke(context);
        }

        public void Dispose()
        {
            Stop();
            _renderTimer.Tick -= OnRenderTick;
        }
    }

    public struct RenderContext
    {
        public double DeltaTime;
        public double TotalTime;
        public int FrameCount;
    }
}
