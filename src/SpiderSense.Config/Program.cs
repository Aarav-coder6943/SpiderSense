using System;
using System.Windows;
using SpiderSense;

namespace SpiderSense.Config
{
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            var app = new Application();
            app.ShutdownMode = ShutdownMode.OnLastWindowClose;
            var window = new ConfigWindow();
            app.MainWindow = window;
            window.Show();
            app.Run();
        }
    }
}
