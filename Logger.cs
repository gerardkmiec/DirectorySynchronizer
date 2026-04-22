namespace DirectorySynchronizer;

public class Logger
{
    private readonly string _logFilePath;
    public Logger(string logFilePath)
    {
        _logFilePath = logFilePath;

        var dir = Path.GetDirectoryName(_logFilePath);
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir!);
        }
    }
    public void Log(string message)
    {
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}";
        File.AppendAllText(_logFilePath, line + Environment.NewLine);
        Console.WriteLine(line);
    }
}