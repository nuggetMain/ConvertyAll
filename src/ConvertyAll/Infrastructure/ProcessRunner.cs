using System.Diagnostics;
using System.Text;

namespace ConvertyAll.Infrastructure;

public sealed record ProcessResult(int ExitCode, string StdOut, string StdErr);

public static class ProcessRunner
{
    public static async Task<ProcessResult> RunAsync(string exe, IEnumerable<string> args, IProgress<double>? progress, CancellationToken ct)
    {
        var arguments = args.ToArray();
        var psi = new ProcessStartInfo(exe)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            WorkingDirectory = Environment.CurrentDirectory
        };
        foreach (var a in arguments) psi.ArgumentList.Add(a);

        AppLogger.Info($"Запуск внешнего процесса: {exe} {string.Join(" ", arguments.Select(QuoteArgument))}");
        using var p = new Process { StartInfo = psi, EnableRaisingEvents = true };
        var stdout = new StringBuilder();
        var stderr = new StringBuilder();
        p.OutputDataReceived += (_, e) =>
        {
            if (e.Data == null) return;
            lock (stdout) stdout.AppendLine(e.Data);
            if (e.Data.Contains('%'))
            {
                var value = new string(e.Data.Where(c => char.IsDigit(c) || c == '.').ToArray());
                if (double.TryParse(value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var n))
                    progress?.Report(Math.Clamp(n / 100, 0, 1));
            }
        };
        p.ErrorDataReceived += (_, e) =>
        {
            if (e.Data == null) return;
            lock (stderr) stderr.AppendLine(e.Data);
            if (e.Data.Contains("time=")) progress?.Report(Math.Min(.95, stderr.Length % 10000 / 10000d));
        };

        try
        {
            p.Start();
            p.BeginOutputReadLine();
            p.BeginErrorReadLine();
            await p.WaitForExitAsync(ct);
            // Дождаться завершения асинхронных обработчиков stdout/stderr.
            p.WaitForExit();
        }
        catch (OperationCanceledException)
        {
            AppLogger.Warn($"Внешний процесс отменён: {exe}");
            try { p.Kill(true); } catch { }
            throw;
        }
        catch (Exception ex)
        {
            AppLogger.Error($"Не удалось выполнить внешний процесс: {exe}", ex);
            throw;
        }

        string output, error;
        lock (stdout) output = stdout.ToString();
        lock (stderr) error = stderr.ToString();
        AppLogger.Info($"Внешний процесс завершён. Файл: {exe}; код выхода: {p.ExitCode}; stdout: {output.Length} символов; stderr: {error.Length} символов.");
        if (!string.IsNullOrWhiteSpace(error)) AppLogger.Warn($"stderr ({Path.GetFileName(exe)}): {TrimForLog(error)}");
        if (p.ExitCode != 0 && !string.IsNullOrWhiteSpace(output)) AppLogger.Error($"stdout при ошибке ({Path.GetFileName(exe)}): {TrimForLog(output)}");
        return new(p.ExitCode, output, error);
    }

    private static string QuoteArgument(string value) => value.Contains(' ') ? $"\"{value}\"" : value;
    private static string TrimForLog(string value)
    {
        const int max = 12000;
        return value.Length <= max ? value : value[..max] + "\n...[вывод сокращён]...";
    }

    public static string? FindExecutable(string name, IEnumerable<string>? extra = null)
    {
        var candidates = new List<string>();
        if (extra != null) candidates.AddRange(extra);
        var baseDir = AppContext.BaseDirectory;
        candidates.Add(Path.Combine(baseDir, "tools", name));
        candidates.Add(Path.Combine(baseDir, "tools", name + ".exe"));
        var path = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (var d in path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            candidates.Add(Path.Combine(d, name));
            candidates.Add(Path.Combine(d, name + ".exe"));
        }
        var found = candidates.FirstOrDefault(File.Exists);
        AppLogger.Info(found == null ? $"Внешний движок не найден: {name}" : $"Найден внешний движок {name}: {found}");
        return found;
    }
}
