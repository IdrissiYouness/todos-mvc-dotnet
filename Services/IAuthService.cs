namespace todos_mvc_dotnet.Services;

public interface IAuthService
{
    public bool IsAuthenticated(HttpContext context);
    public void Login(HttpContext context);
}