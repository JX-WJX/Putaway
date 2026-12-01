using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Putaway.Win32
{
    public static class Dwm
    {
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWCP_ROUND = 2;

        [DllImport("dwmapi.dll", PreserveSig = false)]
        private static extern void DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        public static void ApplyRoundCorners(Window window)
        {
            var hwnd = new WindowInteropHelper(window).Handle;
            int round = DWMWCP_ROUND;
            DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref round, sizeof(int));
        }

        public static void ApplyDarkMode(Window window)
        {
            var hwnd = new WindowInteropHelper(window).Handle;
            int dark = 1;
            try { DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int)); }
            catch { }
        }
    }
}