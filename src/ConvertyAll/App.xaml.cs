using System.Windows;
using ConvertyAll.Infrastructure;
using ConvertyAll.Services;

namespace ConvertyAll;

public partial class App : System.Windows.Application
{
    public App()
    {
        DispatcherUnhandledException += (_, e) =>
        {
            AppLogger.Error("Необработанная ошибка интерфейса WPF.", e.Exception);
            e.Handled = false;
        };

        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
                AppLogger.Error("Критическая необработанная ошибка приложения.", ex);
            else
                AppLogger.Error($"Критическая необработанная ошибка: {e.ExceptionObject}");
        };

        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            AppLogger.Error("Необработанная ошибка фоновой задачи.", e.Exception);
            e.SetObserved();
        };

        AppLogger.Info("========== ConvertyAll запущен ==========");
        AppLogger.Info($"Версия: {typeof(App).Assembly.GetName().Version}; ОС: {Environment.OSVersion}; .NET: {Environment.Version}; процесс: {(Environment.Is64BitProcess ? "x64" : "x86")}");
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var settings = new SettingsService().Load();
        var window = new MainWindow();
        MainWindow = window;
        window.Show();

        if (settings.StartInTray || e.Args.Any(a => a.Equals("--tray", StringComparison.OrdinalIgnoreCase)))
        {
            window.HideToTray();
            AppLogger.Info("Приложение запущено в системном трее.");
        }
    }
}
