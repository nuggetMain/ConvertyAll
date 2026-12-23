using System.Globalization;
using System.Text;

namespace ConvertyAll.Infrastructure;

/// <summary>Простой файловый журнал без сторонних зависимостей.</summary>
public static class AppLogger
{
    private static readonly object Sync = new();
    private static readonly string LogDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ConvertyAll", "Logs");

    public static string DirectoryPath => LogDirectory;
    public static string CurrentLogPath => Path.Combine(LogDirectory, $"convertyall-{DateTime.Now:yyyy-MM-dd}.log");

    public static void Info(string message) => Write("INFO", message);
    public static void Warn(string message) => Write("WARN", message);
    public static void Error(string message, Exception? exception = null)
    {
        var details = exception == null ? message : $"{message}{Environment.NewLine}{exception}";
        Write("ERROR", details);
    }

    private static void Write(string level, string message)
    {
        try
        {
            Directory.CreateDirectory(LogDirectory);
            var entry = $"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)}] [{level}] {message}{Environment.NewLine}";
            lock (Sync)
                File.AppendAllText(CurrentLogPath, entry, new UTF8Encoding(false));
        }
        catch
        {
            // Ошибка журналирования не должна останавливать конвертацию.
        }
    }
}
