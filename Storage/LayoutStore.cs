using System;
using System.IO;
using System.Text;
using System.Text.Json;
using Putaway.Models;

namespace Putaway.Storage
{
    public class LayoutStore
    {
        private readonly string _configPath;

        public LayoutStore()
        {
            var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var dir = Path.Combine(local, "Putaway");
            Directory.CreateDirectory(dir);
            _configPath = Path.Combine(dir, "layout.json");
        }

        public Layout Load()
        {
            if (!File.Exists(_configPath)) return new Layout();
            try
            {
                var json = File.ReadAllText(_configPath, Encoding.UTF8);
                return JsonSerializer.Deserialize<Layout>(json) ?? new Layout();
            }
            catch { return new Layout(); }
        }

        public void Save(Layout layout)
        {
            var tmp = _configPath + ".tmp";
            var json = JsonSerializer.Serialize(layout, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(tmp, json, new UTF8Encoding(false));
            File.Move(tmp, _configPath, overwrite: true);
        }
    }
}