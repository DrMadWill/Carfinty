namespace Carfinty.Extensions;

public static class Input
{
    // HTML: <input type="text" required>
    public static string Text(string label)
    {
        while (true)
        {
            Console.Write(" " + label + " : ");
            var value = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine(" ! This field is required");
        }
    }

    // HTML: <input type="number">
    public static int Number(string label)
    {
        while (true)
        {
            var text = Text(label);

            if (int.TryParse(text, out var number))
            {
                return number;
            }

            Console.WriteLine(" ! Please enter a number");
        }
    }

    // HTML: <input type="password">
    public static string Password(string label)
    {
        Console.Write(" " + label + " : ");
        var password = "";

        while (true)
        {
            // true = basılan düyməni ekrana yazma
            var key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password;
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b"); // ekrandakı son ulduzu sil
                }

                continue;
            }

            password += key.KeyChar;
            Console.Write("*");
        }
    }
}
