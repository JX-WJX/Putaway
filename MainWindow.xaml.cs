using System;
using System.Windows;
using System.Windows.Input;
using Putaway.Models;
using Putaway.Storage;
using Putaway.Fences;

namespace Putaway
{
    public partial class MainWindow : Window
    {
        private readonly LayoutStore _store;
        private Layout _layout;

        public MainWindow(LayoutStore store, Layout layout)
        {
            InitializeComponent();
            _store = store;
            _layout = layout;
            RefreshAll();
        }

        public void RefreshAll()
        {
            FenceHost.Children.Clear();
            foreach (var fence in _layout.Fences)
                FenceHost.Children.Add(new FenceControl(fence, OnFenceChanged));
        }

        private void OnFenceChanged() => _store.Save(_layout);

        private void DragWindow(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed) DragMove();
        }

        private void AddFence(object sender, RoutedEventArgs e)
        {
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            var path = System.IO.Path.Combine(desktop, "Putaway_" + Guid.NewGuid().ToString("N").Substring(0,6));
            System.IO.Directory.CreateDirectory(path);
            _layout.Fences.Add(new Fence { Title = "New Fence", TargetPath = path });
            _store.Save(_layout);
            RefreshAll();
        }

        private void CloseClick(object sender, RoutedEventArgs e) => Hide();
    }
}