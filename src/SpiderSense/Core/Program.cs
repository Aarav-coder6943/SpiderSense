using System;
using System.Windows;
using SpiderSense.Screensaver;

namespace SpiderSense.Core
{
    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            using var mutex = new System.Threading.Mutex(true, "SpiderSenseScreensaver_v1", out bool createdNew);
            if (!createdNew) return;

            var app = new Application();
            app.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            string[] commandLine = Environment.GetCommandLineArgs();
            string mode = commandLine.Length > 1 ? commandLine[1].TrimStart('/', '-').ToLower() : "d";

            switch (mode)
            {
                case "s":
                    RunScreensaver(app, false);
                    break;
                case "c":
                    RunConfig(app);
                    break;
                case "p":
                    RunPreview(app);
                    break;
                case "d":
                default:
                    RunScreensaver(app, true);
                    break;
            }
        }

        private static void RunScreensaver(Application app, bool demo)
        {
            var window = new ScreensaverWindow(demo);
            app.MainWindow = window;
            window.Show();
            app.Run();
        }

        private static void RunConfig(Application app)
        {
            var config = new ConfigWindow();
            app.MainWindow = config;
            config.Show();
            app.Run();
        }

        private static void RunPreview(Application app)
        {
            var window = new ScreensaverWindow(demo: true);
            window.Width = 320;
            window.Height = 200;
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            window.WindowStyle = WindowStyle.ToolWindow;
            app.MainWindow = window;
            window.Show();
            app.Run();
        }
    }
}
