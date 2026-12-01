using System;
using System.Windows;
using System.Windows.Forms;

namespace Putaway.Tray
{
    public class TrayIcon : IDisposable
    {
        private readonly NotifyIcon _icon;
        private readonly Window _window;

        public TrayIcon(Window window)
        {
            _window = window;
            _icon = new NotifyIcon { Text = "Putaway", Icon = System.Drawing.SystemIcons.Application, Visible = true };
            var menu = new ContextMenuStrip();
            menu.Items.Add("Show", null, (s, e) => { _window.Show(); _window.Activate(); });
            menu.Items.Add("Exit", null, (s, e) => { System.Windows.Application.Current.Shutdown();});
            _icon.ContextMenuStrip = menu;
            _icon.DoubleClick += (s, e) => { _window.Show(); _window.Activate(); };
        }

        public void Show() => _icon.Visible = true;
        public void Dispose() => _icon.Dispose();
    }
}