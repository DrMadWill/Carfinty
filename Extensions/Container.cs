namespace Carfinty.Extensions;

// HTML: <div class="container"> ... </div>
// Bütün səhifələr eyni endə görünür.
public static class Container
{
    public const int Width = 48;

    // HTML: <hr>
    public static void Line()
    {
        Console.WriteLine(new string('=', Width));
    }

    // HTML: <p>text</p>
    public static void Row(string text)
    {
        Console.WriteLine("| " + text.PadRight(Width - 4) + " |");
    }

    // HTML: <h1 style="text-align:center">text</h1>
    public static void Center(string text)
    {
        var left = (Width - text.Length) / 2;
        Console.WriteLine(new string(' ', left) + text);
    }
}
