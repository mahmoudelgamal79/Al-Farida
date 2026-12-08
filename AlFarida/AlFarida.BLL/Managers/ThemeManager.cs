using System;
using System.IO;
using System.Text.Json;

namespace AlFarida.BLL.Managers
{
    /// <summary>
    /// Application-wide theme manager. Defaults to light; persists to
    /// %APPDATA%/AlFarida/theme.json so the user's choice survives restarts.
    /// </summary>
    public static class ThemeManager
    {
        private static bool _isDark = LoadFromDisk();

        public static bool IsDark => _isDark;

        public static event EventHandler? ThemeChanged;

        public static void Toggle()
        {
            _isDark = !_isDark;
            SaveToDisk(_isDark);
            ThemeChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void SetDark(bool isDark)
        {
            if (_isDark == isDark) return;
            _isDark = isDark;
            SaveToDisk(_isDark);
            ThemeChanged?.Invoke(null, EventArgs.Empty);
        }

        private static string GetPath()
        {
            try
            {
                string dir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                dir = Path.Combine(dir, "AlFarida");
                Directory.CreateDirectory(dir);
                return Path.Combine(dir, "theme.json");
            }
            catch { return "theme.json"; }
        }

        private static bool LoadFromDisk()
        {
            try
            {
                var p = GetPath();
                if (!File.Exists(p)) return false;
                var json = File.ReadAllText(p);
                var dto = JsonSerializer.Deserialize<ThemeDto>(json);
                return dto?.IsDark ?? false;
            }
            catch { return false; }
        }

        private static void SaveToDisk(bool isDark)
        {
            try
            {
                var dto = new ThemeDto { IsDark = isDark };
                File.WriteAllText(GetPath(), JsonSerializer.Serialize(dto));
            }
            catch { /* non-fatal */ }
        }

        private class ThemeDto { public bool IsDark { get; set; } }
    }
}
