namespace todos_mvc_dotnet.Services;


// decided to create a theme service just to practice
// and follow the same pattern used for previous services
public interface IThemeService
{
    string GetTheme(HttpContext httpContext);
    void SetTheme(HttpContext httpContext, string theme);
}

