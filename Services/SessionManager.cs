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
        return JsonSerializer.Deserialize<T>(context.Session.GetString(key) ?? "[]");
    }
}