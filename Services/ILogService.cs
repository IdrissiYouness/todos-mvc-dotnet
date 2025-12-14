namespace todos_mvc_dotnet.Services;

public interface ILogService
{
    void LogAction(string username, string controllerName, string actionName);
}