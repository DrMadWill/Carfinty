namespace Carfinty.Systems;

public static class Session
{
    private static Dictionary<string,string> _cookie = new Dictionary<string,string>();

    public static void SetCookie(string type, string value)
    {
        _cookie[type] = value;
    }

    public static void ClearCookie()
    {
        _cookie.Clear();
    }


    public static string? GetCookie(string type)
    {
        if (!_cookie.TryGetValue(type, out var value))
        {
            return null;
        }

        return value;

    }
    
}