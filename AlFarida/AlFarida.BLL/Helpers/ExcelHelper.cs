using System.Data;
using System.Text;

namespace AlFarida.BLL.Helpers;

public static class ExcelHelper
{
    public static void ExportToCsv(DataTable dt, string path)
    {
        using var sw = new StreamWriter(path, false, Encoding.UTF8);
        for (int i = 0; i < dt.Columns.Count; i++)
        {
            sw.Write(dt.Columns[i].ColumnName);
            if (i < dt.Columns.Count - 1) sw.Write(",");
        }
        sw.WriteLine();
        foreach (DataRow row in dt.Rows)
        {
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sw.Write(row[i]?.ToString()?.Replace(",", "،") ?? "");
                if (i < dt.Columns.Count - 1) sw.Write(",");
            }
            sw.WriteLine();
        }
    }
}