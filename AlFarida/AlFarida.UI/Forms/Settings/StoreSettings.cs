using System;
using System.IO;
using System.Text.Json;

namespace AlFarida.UI.Forms.Settings;

/// <summary>
/// Simple JSON-backed store settings persisted to %APPDATA%/AlFarida/storesettings.json
/// (or next to the executable on non-Windows hosts). Used by SystemSettingsForm → General
/// tab to store store name, phone, address, and invoice footer message.
/// </summary>
public sealed class StoreSettings
{
    public string StoreName { get; set; } = "الفريدة للأدوات المنزلية";
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
    public string InvoiceMessage { get; set; } = "شكراً لتعاملكم معنا ◆ الفريدة";

    private static string GetPath()
    {
        try
        {
            string dir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            dir = Path.Combine(dir, "AlFarida");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "storesettings.json");
        }
        catch
        {
            return "storesettings.json";
        }
    }

    public static StoreSettings Load()
    {
        try
        {
            var path = GetPath();
            if (!File.Exists(path)) return new StoreSettings();
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<StoreSettings>(json) ?? new StoreSettings();
        }
        catch
        {
            return new StoreSettings();
        }
    }

    public static void Save(StoreSettings s)
    {
        var path = GetPath();
        var json = JsonSerializer.Serialize(s, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }
}
