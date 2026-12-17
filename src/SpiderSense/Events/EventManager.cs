using System;
using SpiderSense.Rendering;

namespace SpiderSense.Events
{
    public class ScreensaverEventManager
    {
        private readonly Random _random = new();
        private double _eventTimer;
        private double _eventCooldown;
        private bool _enabled = true;
        private bool _spiderEventsEnabled = true;
        private bool _webEffectsEnabled = true;

        private readonly CityRenderer _city;
        private readonly WebRenderer _web;
        private readonly SpiderManRenderer _spider;
        private readonly HudRenderer _hud;

        public ScreensaverEventManager(CityRenderer city, WebRenderer web, SpiderManRenderer spider, HudRenderer hud)
        {
            _city = city;
            _web = web;
            _spider = spider;
            _hud = hud;
            ResetTimer();
        }

        public void SetEnabled(bool enabled) => _enabled = enabled;
        public void SetSpiderEvents(bool enabled) => _spiderEventsEnabled = enabled;
        public void SetWebEffects(bool enabled) => _webEffectsEnabled = enabled;

        public void Update(double deltaTime, double time, float speed,
            double width, double height)
        {
            if (!_enabled) return;

            _eventTimer += deltaTime;

            if (_eventTimer >= _eventCooldown && !_spider.IsActive && !_web.HasActiveWebs)
            {
                TriggerRandomEvent(width, height, speed);
                ResetTimer();
            }
        }

        private void ResetTimer()
        {
            _eventTimer = 0;
            // Random cooldown between 8 and 25 seconds
            _eventCooldown = 8 + _random.NextDouble() * 17;
        }

        private void TriggerRandomEvent(double width, double height, float speed)
        {
            int eventRoll = _random.Next(5);

            switch (eventRoll)
            {
                case 0: // Web event
                    if (_webEffectsEnabled)
                        _web.SpawnWeb(width, height);
                    break;

                case 1: // Spider-sense event
                    _hud.TriggerSpiderSense();
                    break;

                case 2: // System scan
                    _hud.TriggerScan();
                    break;

                case 3: // Spider-Man swing
                    if (_spiderEventsEnabled)
                        _spider.TriggerSwing(width, height);
                    break;

                case 4: // System check
                    _hud.TriggerSystemCheck();
                    break;
            }
        }
    }

    public enum ScreensaverEventType
    {
        Web,
        SpiderSense,
        SystemScan,
        SpiderSwing,
        SystemCheck
    }
}
