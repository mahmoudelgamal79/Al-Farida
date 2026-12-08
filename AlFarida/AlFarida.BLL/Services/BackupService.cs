using Microsoft.Data.SqlClient;

namespace AlFarida.BLL.Services;

public class BackupService
{
    private const string Conn =
        "Server=.\\SQLEXPRESS;Database=AlFaridaShowroom;Trusted_Connection=True;TrustServerCertificate=True;";

    public async Task<string> BackupAsync(string folder)
    {
        Directory.CreateDirectory(folder);
        var file = Path.Combine(folder, $"AlFaridaShowroom_{DateTime.Now:yyyyMMdd_HHmmss}.bak");
        var sql = $"BACKUP DATABASE [AlFaridaShowroom] TO DISK = N'{file}' WITH FORMAT, COMPRESSION;";

        await using var conn = new SqlConnection(Conn);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn) { CommandTimeout = 300 };
        await cmd.ExecuteNonQueryAsync();
        return file;
    }
}