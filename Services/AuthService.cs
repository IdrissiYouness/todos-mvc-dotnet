namespace todos_mvc_dotnet.Services;

public class AuthService : IAuthService
{
    // SessionManager DI helps us manage session data consistently across the application
    private readonly ISessionManager _sessionManager;
    private const string AuthSessionKey = "IsAuth";
    public AuthService(ISessionManager sessionManager)
    {
        _sessionManager = sessionManager;
    }
    
    public bool IsAuthenticated(HttpContext context) 
    {
        return _sessionManager.Get<bool>(AuthSessionKey, context);
    }
    
    public void Login(HttpContext context)
    {
        _sessionManager.Add(AuthSessionKey, true, context);
    }
}