using System.Text.Json;

namespace todos_mvc_dotnet.Services;

public class SessionManager : ISessionManager
{
    public void Add(string key, object value, HttpContext context)
    {
        string stringList = JsonSerializer.Serialize(value);
        context.Session.SetString(key, stringList);
    }

    public T Get<T>(string key, HttpContext context)
    {
        //replaced the older logic with proper null check rather than init with [] as default
        
        var sessionValue = context.Session.GetString(key);
        
        if (string.IsNullOrEmpty(sessionValue))
        {
            return default(T);
        }
        
        return JsonSerializer.Deserialize<T>(sessionValue);
    }
}