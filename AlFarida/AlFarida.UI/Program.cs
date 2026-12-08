using AlFarida.DAL.Context;
using AlFarida.DAL.Seeders;
using AlFarida.UI.Forms.Auth;
using AlFarida.UI.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        AppLogger.Log("=== AlFarida application starting ===");
        AppLogger.Log($"Runtime: {Environment.Version}");
        AppLogger.Log($"OS: {Environment.OSVersion}");
        AppLogger.Log($"64-bit: {Environment.Is64BitProcess}");
        AppLogger.Log($"Base dir: {AppContext.BaseDirectory}");

        // ── Global unhandled-exception handlers ─────────────────
        // These ensure any exception in the UI thread or background thread
        // gets logged to AlFarida.log so we can diagnose issues the user
        // reports without seeing a stack trace.
        Application.ThreadException += (s, e) =>
        {
            AppLogger.Log(e.Exception, "Application.ThreadException");
            try
            {
                MessageBox.Show(
                    "خطأ غير متوقع في واجهة المستخدم:\n" + e.Exception.Message + "\n\n" +
                    "راجع ملف السجل: " + GetLogPathHint(),
                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch { }
        };
        System.AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        {
            var ex = e.ExceptionObject as Exception;
            if (ex != null)
                AppLogger.Log(ex, "AppDomain.UnhandledException");
            else
                AppLogger.Log("AppDomain.UnhandledException: " + (e.ExceptionObject?.ToString() ?? "null"));
        };

        // ── Database bootstrap ────────────────────────────────────
        // 1. Ensure schema exists (creates the DB if missing).
        // 2. Seed admin user (admin / admin123) and sample categories/products
        //    on first run only.
        try
        {
            AppLogger.Log("Opening DB context for bootstrap...");
            using (var db = new AlFaridaDbContext())
            {
                AppLogger.Log("Calling EnsureCreated()...");
                bool created = db.Database.EnsureCreated();
                AppLogger.Log(created ? "DB schema created." : "DB schema already exists.");

                AppLogger.Log("Running AdminSeeder...");
                AdminSeeder.SeedAsync(db).GetAwaiter().GetResult();
                AppLogger.Log("AdminSeeder completed.");

                AppLogger.Log("Running ProductSeeder...");
                ProductSeeder.SeedAsync(db).GetAwaiter().GetResult();
                AppLogger.Log("ProductSeeder completed.");
            }
        }
        catch (Exception ex)
        {
            AppLogger.Log(ex, "DB bootstrap");
            MessageBox.Show(
                "تعذّر الاتصال بقاعدة البيانات.\n" +
                "تأكد من تشغيل SQL ServerExpress ومن إعدادات الاتصال في AlFaridaDbContext.\n\n" +
                "تفاصيل تقنية: " + ex.Message + "\n\n" +
                "راجع ملف السجل: " + GetLogPathHint(),
                "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        try
        {
            AppLogger.Log("Starting LoginForm via Application.Run...");
            Application.Run(new LoginForm());
            AppLogger.Log("Application.Run returned — exiting.");
        }
        catch (Exception ex)
        {
            AppLogger.Log(ex, "Application.Run");
            MessageBox.Show($"خطأ غير متوقع: {ex.Message}\n\nراجع ملف السجل: {GetLogPathHint()}",
                "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string GetLogPathHint()
    {
        try
        {
            return System.IO.Path.Combine(System.IO.Path.GetTempPath(), "AlFarida.log");
        }
        catch { return "AlFarida.log"; }
    }
}
