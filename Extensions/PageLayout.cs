using Carfinty.Systems;

namespace Carfinty.Extensions;

// HTML: _Layout — hər səhifədə təkrarlanan header və footer.
public static class PageLayout
{
    public static void Header()
    {
        Console.Clear();
        Container.Line();
        Container.Center("CARFINTY");
        Container.Line();
    }


    public static void Footer()
    {
        Container.Line();
        Container.Row("User : " + (Session.GetCookie("userName") ?? "guest"));
        Container.Line();
    }


    public static void PageDecorator()
    {
        Container.Line();
    }

}
