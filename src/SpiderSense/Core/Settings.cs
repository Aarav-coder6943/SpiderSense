using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SpiderSense.Core
{
    public enum Theme
    {
        SpiderSense,
        DarkHud,
        MinimalWeb
    }

    public enum AnimationLevel
    {
        Low,
        Medium,
        High
    }

    public enum MultiMonitorMode
    {
        SameAnimation,
        IndependentAnimation
    }

    public class ScreensaverSettings
    {
        public Theme Theme { get; set; } = Theme.SpiderSense;
        public AnimationLevel AnimationLevel { get; set; } = AnimationLevel.Medium;
        public bool SpiderEventsEnabled { get; set; } = true;
        public bool WebEffectsEnabled { get; set; } = true;
        public bool SoundEnabled { get; set; } = false;
        public bool HudEnabled { get; set; } = true;
        public MultiMonitorMode MultiMonitorMode { get; set; } = MultiMonitorMode.SameAnimation;
        public int IdleTimeoutMinutes { get; set; } = 5;

        [JsonIgnore]
        public int TargetFps => AnimationLevel switch
        {
            AnimationLevel.Low => 30,
            AnimationLevel.Medium => 45,
            AnimationLevel.High => 60,
            _ => 45
        };

        [JsonIgnore]
        public float AnimationSpeed => AnimationLevel switch
        {
            AnimationLevel.Low => 0.5f,
            AnimationLevel.Medium => 1.0f,
            AnimationLevel.High => 1.5f,
            _ => 1.0f
        };

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private static string GetSettingsPath()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string dir = Path.Combine(appData, "SpiderSense");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "settings.json");
        }

        public static ScreensaverSettings Load()
        {
            try
            {
                string path = GetSettingsPath();
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    return JsonSerializer.Deserialize<ScreensaverSettings>(json, JsonOptions) ?? new ScreensaverSettings();
                }
            }
            catch
            {
                // Return defaults on corruption
            }
            return new ScreensaverSettings();
        }

        public void Save()
        {
            try
            {
                string path = GetSettingsPath();
                string json = JsonSerializer.Serialize(this, JsonOptions);
                File.WriteAllText(path, json);
            }
            catch
            {
                // Silently fail - don't crash the screensaver
            }
        }
    }
}
