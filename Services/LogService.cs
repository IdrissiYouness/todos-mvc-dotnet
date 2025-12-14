namespace todos_mvc_dotnet.Services;

public class LogService : ILogService
{
    private readonly string _logFilePath;
    private static readonly object _lock = new object();

    public LogService(IWebHostEnvironment env)
    {
        var logsDirectory = Path.Combine(env.ContentRootPath, "Logs");
        if (!Directory.Exists(logsDirectory))
        {
            Directory.CreateDirectory(logsDirectory);
        }
        _logFilePath = Path.Combine(logsDirectory, $"actions_{DateTime.Now:yyyyMMdd}.log");
    }

    public void LogAction(string username, string controllerName, string actionName)
    {
        var logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | User: {username} | Controller: {controllerName} | Action: {actionName}{Environment.NewLine}";
        lock (_lock)
        {
            File.AppendAllText(_logFilePath, logEntry);
        }
    }
}