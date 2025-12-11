namespace todos_mvc_dotnet.Services;

public interface ISessionManager
{
    public void Add(string key, object value, HttpContext context);
    public T Get<T>(string key, HttpContext context);
}