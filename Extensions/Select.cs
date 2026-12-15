namespace Carfinty.Extensions;

// HTML: <select> <option>...</option> </select>
// Yuxarı / aşağı ox ilə seçim, Enter ilə təsdiq.
public static class Select
{
    // Seçilən variantın indeksini qaytarır.
    public static int Show(string title, List<string> options)
    {
        var selected = 0;

        Console.WriteLine(" " + title);
        var top = Console.CursorTop; // variantların başladığı sətir
        Console.CursorVisible = false;

        while (true)
        {
            // hər dəfə eyni yerə qayıdıb siyahını yenidən çəkirik
            Console.SetCursorPosition(0, top);

            for (var i = 0; i < options.Count; i++)
            {
                if (i == selected)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.Write(" > " + options[i] + " ");
                    Console.ResetColor();
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("   " + options[i] + " ");
                }
            }

            var key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.UpArrow && selected > 0)
            {
                selected--;
            }
            else if (key == ConsoleKey.DownArrow && selected < options.Count - 1)
            {
                selected++;
            }
            else if (key == ConsoleKey.Enter)
            {
                Console.CursorVisible = true;
                return selected;
            }
        }
    }
}
