using System;
using System.Windows;
using Putaway.Storage;
using Putaway.Tray;

namespace Putaway
{
    public partial class App : Application
    {
        private LayoutStore _store = null!;
        private MainWindow _mainWindow = null!;
        private TrayIcon _tray = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            _store = new LayoutStore();
            var layout = _store.Load();
            _mainWindow = new MainWindow(_store, layout);
            _mainWindow.Show();
            _tray = new TrayIcon(_mainWindow);
            _tray.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _tray?.Dispose();
            base.OnExit(e);
        }
    }
}