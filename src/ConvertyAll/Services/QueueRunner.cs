using ConvertyAll.Infrastructure;
using ConvertyAll.Models;

namespace ConvertyAll.Services;

public sealed class QueueRunner
{
    readonly ConverterRegistry registry;
    public QueueRunner(ConverterRegistry r) => registry = r;

    public async Task RunAsync(ConversionJob job, IProgress<double>? progress, CancellationToken ct)
    {
        var plan = registry.FindPlan(job.DetectedFormat ?? "", job.TargetFormat)
            ?? throw new NotSupportedException("Нет доступного маршрута конвертации.");
        job.EngineName = plan.Description;
        string current = job.SourcePath;
        var temps = new List<string>();
        AppLogger.Info($"Маршрут конвертации: {job.SourcePath} -> {job.OutputPath}; {plan.Description}; шагов: {plan.Engines.Count}.");

        try
        {
            for (int i = 0; i < plan.Engines.Count; i++)
            {
                ct.ThrowIfCancellationRequested();
                var engine = plan.Engines[i];
                var final = i == plan.Engines.Count - 1
                    ? job.OutputPath
                    : Path.Combine(Path.GetDirectoryName(job.OutputPath)!, Guid.NewGuid() + "." + plan.Formats[i + 1].ToLowerInvariant());
                if (i < plan.Engines.Count - 1) temps.Add(final);
                var step = new ConversionJob
                {
                    SourcePath = current,
                    TargetFormat = plan.Formats[i + 1],
                    OutputPath = final,
                    DetectedFormat = plan.Formats[i]
                };
                AppLogger.Info($"Шаг {i + 1}/{plan.Engines.Count}: {engine.Name}; {step.SourcePath} -> {step.OutputPath}; формат {step.TargetFormat}.");
                await engine.ConvertAsync(step, progress, ct);
                AppLogger.Info($"Шаг {i + 1}/{plan.Engines.Count} завершён: {engine.Name}.");
                current = final;
            }
        }
        catch (Exception ex)
        {
            AppLogger.Error($"Маршрут конвертации завершился с ошибкой: {job.SourcePath}", ex);
            throw;
        }
        finally
        {
            foreach (var t in temps)
            {
                try
                {
                    if (File.Exists(t))
                    {
                        File.Delete(t);
                        AppLogger.Info($"Удалён временный файл: {t}");
                    }
                }
                catch (Exception ex) { AppLogger.Warn($"Не удалось удалить временный файл {t}: {ex.Message}"); }
            }
        }
    }
}
