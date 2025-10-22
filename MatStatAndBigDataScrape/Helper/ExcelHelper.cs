using System.Reflection;
using ClosedXML.Excel;

namespace MatStatAndBigDataScrape.Helper;

public static class ExcelHelper
{
    public static byte[] ExportListToExcel<T>(List<T> data, string sheetName = "Data")
    {
        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add(sheetName);

            // Ambil semua properti dari class T
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // Header
            for (int i = 0; i < properties.Length; i++)
            {
                worksheet.Cell(1, i + 1).Value = properties[i].Name;
                worksheet.Cell(1, i + 1).Style.Font.Bold = true;
            }

            // Isi data
            for (int row = 0; row < data.Count; row++)
            {
                for (int col = 0; col < properties.Length; col++)
                {
                    var value = properties[col].GetValue(data[row], null);
                    
                    if (value == null)
                    {
                        worksheet.Cell(row + 2, col + 1).Value = string.Empty;
                    }
                    else
                    {
                        // pastikan convert aman untuk semua tipe dasar
                        if (value is DateTime dt)
                            worksheet.Cell(row + 2, col + 1).Value = dt;
                        else if (value is bool b)
                            worksheet.Cell(row + 2, col + 1).Value = b;
                        else if (value is IFormattable)
                            worksheet.Cell(row + 2, col + 1).Value = Convert.ToString(value);
                        else
                            worksheet.Cell(row + 2, col + 1).Value = value.ToString();
                    }
                    // worksheet.Cell(row + 2, col + 1).Value = (XLCellValue)properties[col].GetValue(data[row]);
                }
            }

            worksheet.Columns().AdjustToContents();

            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                return stream.ToArray();
            }
        }
    }
}