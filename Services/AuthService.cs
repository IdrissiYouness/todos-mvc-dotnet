namespace todos_mvc_dotnet.Services;

public class AuthService : IAuthService
{
    // this session manager DI will help us manage session data (i did this just for learning purposes)
    // i might need it in the future
    
    private readonly ISessionManager _sessionManager;
    private const string AuthSessionKey = "IsAuth";
    public AuthService(ISessionManager sessionManager)
    {
        _sessionManager = sessionManager;
    }
    
    public bool IsAuthenticated(HttpContext context) 
    {
        //return _sessionManager.Get<string>(AuthSessionKey, context) == "true";
        // error occured due to imcompatible types, so i used GetString directly
        // todo : i will fix this later by creating a proper session manager method
        
        return context.Session.GetString(AuthSessionKey) == "true";
    }
    
    public void Login(HttpContext context)
    {
        //_sessionManager.Add(AuthSessionKey, "true", context);
        //same reason above 
        // i think ill fix some conditions depending on data types later
        context.Session.SetString(AuthSessionKey, "true");
    }
}