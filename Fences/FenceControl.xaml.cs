using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Putaway.Models;
using Putaway.Storage;

namespace Putaway.Fences
{
    public partial class FenceControl : UserControl
    {
        private readonly Fence _fence;
        private readonly Action _onChanged;

        public FenceControl(Fence fence, Action onChanged)
        {
            InitializeComponent();
            _fence = fence;
            _onChanged = onChanged;
            TitleText.Text = _fence.Title;
            RefreshItems();
        }

        public void RefreshItems()
        {
            ItemList.Items.Clear();
            if (!Directory.Exists(_fence.TargetPath)) return;
            foreach (var file in Directory.GetFiles(_fence.TargetPath).Where(f => !f.Contains(".putaway-incoming")))
                ItemList.Items.Add(Path.GetFileName(file));
        }

        private void OnDragOver(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Move : DragDropEffects.None;
            e.Handled = true;
        }

        private void OnDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
            if (e.Data.GetData(DataFormats.FileDrop) is not string[] paths) return;
            foreach (var p in paths) SafeMover.MoveInto(p, _fence.TargetPath);
            RefreshItems();
            _onChanged();
        }

        private void RefreshClick(object sender, RoutedEventArgs e) => RefreshItems();
    }
}