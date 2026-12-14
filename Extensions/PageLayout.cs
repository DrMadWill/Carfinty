namespace Carfinty.Extensions;

public static class PageLayout
{
    public static void Header()
    {
        Console.Clear();
        PageDecorator();
    }

    
    public static void Footer()
    {
        PageDecorator();
    }


    public static void PageDecorator()
    {
        Console.WriteLine("================================================");
    }

}