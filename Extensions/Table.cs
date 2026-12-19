namespace Carfinty.Extensions;

// HTML: <table> <tr> <th>...</th> </tr> <tr> <td>...</td> </tr> </table>
//
// İki cür istifadə olunur:
//   Table.Show(db.Brands);                          -> obyektin bütün sadə property-ləri
//   Table.Show(db.Cars, "Id", "Year", "SalePrice"); -> yalnız adı verilən sütunlar
//
// Sütun adının üç forması var:
//   "Year"                    -> property adı (başlıq da "Year" olur)
//   "CarVariant.Model"        -> içəridəki obyektin property-si
//   "Qiymət:SalePrice"        -> "başlıq:property" (başlığı özümüz veririk)
public static class Table
{
    // Bir xananın maksimum eni. Uzun mətn kəsilir.
    public const int MaxColumnWidth = 30;

    public static void Show<T>(List<T> items, params string[] columns)
    {
        // Sütun verilməyibsə, obyektin öz property-lərini götürürük
        if (columns.Length == 0)
        {
            columns = GetSimplePropertyNames(typeof(T));
        }

        // 1. Başlıqları və property yollarını ayırırıq
        var headers = new List<string>();
        var paths = new List<string>();

        foreach (var column in columns)
        {
            var parts = column.Split(':');

            if (parts.Length == 2)
            {
                headers.Add(parts[0]); // "Qiymət"
                paths.Add(parts[1]);   // "SalePrice"
            }
            else
            {
                headers.Add(column);
                paths.Add(column);
            }
        }

        // 2. Bütün xanaların mətnini hazırlayırıq
        var rows = new List<List<string>>();

        foreach (var item in items)
        {
            var row = new List<string>();

            foreach (var path in paths)
            {
                row.Add(Cut(GetValue(item, path)));
            }

            rows.Add(row);
        }

        // 3. Hər sütunun enini tapırıq: ən uzun mətn qədər
        var widths = new List<int>();

        for (var i = 0; i < headers.Count; i++)
        {
            var width = headers[i].Length;

            foreach (var row in rows)
            {
                if (row[i].Length > width)
                {
                    width = row[i].Length;
                }
            }

            widths.Add(width);
        }

        // 4. Çap edirik
        PrintLine(widths);
        PrintRow(headers, widths);
        PrintLine(widths);

        foreach (var row in rows)
        {
            PrintRow(row, widths);
        }

        PrintLine(widths);
        Console.WriteLine(" Total : " + rows.Count);
    }

    // Obyektin cədvəldə göstərilə bilən property adları.
    // Siyahı və başqa obyekt tipli property-lər (məsələn Car.CarVariant) buraxılır.
    private static string[] GetSimplePropertyNames(Type type)
    {
        var names = new List<string>();

        foreach (var property in type.GetProperties())
        {
            var propertyType = property.PropertyType;

            if (propertyType.IsPrimitive       // int, double, bool ...
                || propertyType.IsEnum         // CarStatus, FuelType ...
                || propertyType == typeof(string)
                || propertyType == typeof(decimal)
                || propertyType == typeof(DateTime))
            {
                names.Add(property.Name);
            }
        }

        return names.ToArray();
    }

    // "CarVariant.Brand.Name" kimi yolu addım-addım gedib dəyəri tapır.
    private static string GetValue(object? item, string path)
    {
        var current = item;

        foreach (var name in path.Split('.'))
        {
            if (current == null)
            {
                return "-";
            }

            var property = current.GetType().GetProperty(name);

            if (property == null)
            {
                return "?"; // belə property yoxdur
            }

            current = property.GetValue(current);
        }

        if (current == null)
        {
            return "-";
        }

        return current.ToString() ?? "-";
    }

    private static string Cut(string text)
    {
        if (text.Length > MaxColumnWidth)
        {
            return text.Substring(0, MaxColumnWidth - 3) + "...";
        }

        return text;
    }

    // +------+----------+
    private static void PrintLine(List<int> widths)
    {
        var line = "+";

        foreach (var width in widths)
        {
            line += new string('-', width + 2) + "+";
        }

        Console.WriteLine(line);
    }

    // | Id   | Name     |
    private static void PrintRow(List<string> cells, List<int> widths)
    {
        var line = "|";

        for (var i = 0; i < cells.Count; i++)
        {
            line += " " + cells[i].PadRight(widths[i]) + " |";
        }

        Console.WriteLine(line);
    }
}
