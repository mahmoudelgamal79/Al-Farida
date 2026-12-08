using System;
using System.IO;
using System.Windows.Forms;

namespace AlFarida.UI.Helpers
{
    /// <summary>
    /// Simple file-based logger used during startup and login to help diagnose
    /// runtime problems. Writes to %TEMP%/AlFarida.log (or next to the exe if
    /// %TEMP% is unavailable).
    /// </summary>
    internal static class AppLogger
    {
        private static readonly object _lock = new();
        private static string? _path;

        private static string GetPath()
        {
            if (_path != null) return _path;
            try
            {
                string dir = Path.GetTempPath();
                _path = Path.Combine(dir, "AlFarida.log");
                return _path;
            }
            catch
            {
                _path = "AlFarida.log";
                return _path;
            }
        }

        /// <summary>Append a timestamped line to the log file.</summary>
        public static void Log(string message)
        {
            try
            {
                lock (_lock)
                {
                    File.AppendAllText(GetPath(),
                        $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}{Environment.NewLine}");
                }
            }
            catch { /* logging is best-effort */ }
        }

        /// <summary>Log an exception with its full stack trace.</summary>
        public static void Log(Exception ex, string context)
        {
            Log($"ERROR in {context}: {ex.GetType().Name}: {ex.Message}");
            Log($"Stack trace: {ex.StackTrace}");
            if (ex.InnerException != null)
                Log($"Inner: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
        }
    }
}
