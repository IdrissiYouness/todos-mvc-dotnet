namespace todos_mvc_dotnet.Services;

public class ThemeService : IThemeService
{
    private const string ThemeCookieKey = "UserTheme";
    private const string DefaultTheme = "light";
    
    public string GetTheme(HttpContext context)
    {
        return context.Request.Cookies[ThemeCookieKey] ?? DefaultTheme;
    }
    
    public void SetTheme(HttpContext context, string theme)
    {
        var validTheme = theme == "dark" ? "dark" : "light";
        context.Response.Cookies.Append(ThemeCookieKey, validTheme, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1)
        });
    }
}