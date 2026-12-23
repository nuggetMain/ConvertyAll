using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using Forms = System.Windows.Forms;
using ConvertyAll.Infrastructure;
using ConvertyAll.Models;
using ConvertyAll.Services;

namespace ConvertyAll;

public sealed class QueueItem
{
    public string Path { get; set; } = "";
    public string Name => System.IO.Path.GetFileName(Path);
    public string Format { get; set; } = "";
    public string Size { get; set; } = "";
    public string Target { get; set; } = "";
    public string Engine { get; set; } = "";
    public string Status { get; set; } = "Ожидает";
    public string ResultSize { get; set; } = "";
}

public partial class MainWindow : Window
{
    readonly ConverterRegistry registry = new();
    readonly SettingsService settingsService = new();
    readonly AppSettings settings;
    readonly ObservableCollection<QueueItem> items = new();
    CancellationTokenSource? cts;
    Forms.NotifyIcon? trayIcon;
    bool allowExit;

    public MainWindow()
    {
        InitializeComponent();
        settings = settingsService.Load();
        InitializeTrayIcon();
        QueueGrid.ItemsSource = items;
        QueueGrid.LoadingRow += (_, e) => { };
        StatusText.Text = $"Доступно движков: {registry.Engines.Count}. Установите внешние инструменты для расширения форматов.";
        AppLogger.Info($"Главное окно открыто. Обнаружено адаптеров конвертации: {registry.Engines.Count}.");
    }

    void InitializeTrayIcon()
    {
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("Открыть ConvertyAll", null, (_, _) => ShowFromTray());
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add("Выход", null, (_, _) => ExitApplication());

        trayIcon = new Forms.NotifyIcon
        {
            Text = "ConvertyAll",
            Icon = System.Drawing.SystemIcons.Application,
            ContextMenuStrip = menu,
            Visible = true
        };
        trayIcon.DoubleClick += (_, _) => ShowFromTray();
    }

    public void HideToTray()
    {
        if (trayIcon == null) return;
        Hide();
        trayIcon.Visible = true;
        AppLogger.Info("Окно ConvertyAll скрыто в системный трей.");
    }

    void ShowFromTray()
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
        AppLogger.Info("Окно ConvertyAll восстановлено из системного трея.");
    }

    void ExitApplication()
    {
        allowExit = true;
        AppLogger.Info("Запрошен полный выход через меню системного трея.");
        trayIcon?.Dispose();
        trayIcon = null;
        Application.Current.Shutdown();
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        if (!allowExit && settings.MinimizeToTrayOnClose)
        {
            e.Cancel = true;
            HideToTray();
            return;
        }

        base.OnClosing(e);
    }

    void AddPaths(IEnumerable<string> paths)
    {
        int added = 0;
        foreach (var path in paths)
        {
            AppLogger.Info($"Добавлен путь в обработку: {path}");
            var files = File.Exists(path) ? new[] { path } : Directory.Exists(path) ? Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories) : Array.Empty<string>();
            foreach (var f in files)
            {
                if (items.Any(x => x.Path.Equals(f, StringComparison.OrdinalIgnoreCase)))
                {
                    AppLogger.Info($"Пропуск дубликата в очереди: {f}");
                    continue;
                }

                try
                {
                    var fmt = FormatDetector.Detect(f);
                    var targets = registry.Targets(fmt);
                    if (targets.Count == 0)
                    {
                        AppLogger.Warn($"Для файла не найден поддерживаемый маршрут: {f}; определённый формат: {fmt}");
                        continue;
                    }
                    var q = new QueueItem { Path = f, Format = fmt, Size = FormatSize(new FileInfo(f).Length), Target = targets.First() };
                    q.Engine = registry.FindPlan(fmt, q.Target)?.Description ?? "";
                    items.Add(q);
                    added++;
                    AppLogger.Info($"Файл добавлен: {f}; формат={fmt}; доступные цели={string.Join(",", targets)}; выбрана={q.Target}");
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"Не удалось добавить файл в очередь: {f}", ex);
                }
            }
        }
        StatusText.Text = $"Добавлено файлов: {added}. В очереди: {items.Count}.";
        AppLogger.Info($"Добавление завершено. Новых файлов: {added}; всего в очереди: {items.Count}.");
    }

    static string FormatSize(long n) => n < 1024 ? $"{n} B" : n < 1048576 ? $"{n / 1024d:0.0} KB" : $"{n / 1048576d:0.0} MB";

    void AddFiles_Click(object s, RoutedEventArgs e)
    {
        var d = new OpenFileDialog { Multiselect = true, Title = "Выберите файлы" };
        if (d.ShowDialog() == true) AddPaths(d.FileNames);
    }

    void AddFolder_Click(object s, RoutedEventArgs e)
    {
        using var d = new System.Windows.Forms.FolderBrowserDialog();
        if (d.ShowDialog() == System.Windows.Forms.DialogResult.OK) AddPaths(new[] { d.SelectedPath });
    }

    void Window_DragOver(object s, System.Windows.DragEventArgs e) => e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;

    void Window_Drop(object s, System.Windows.DragEventArgs e)
    {
        if (e.Data.GetData(DataFormats.FileDrop) is string[] a)
        {
            AppLogger.Info($"Drag-and-drop: получено элементов: {a.Length}.");
            AddPaths(a);
        }
    }

    void Clear_Click(object s, RoutedEventArgs e)
    {
        AppLogger.Info($"Очередь очищена. Удалено элементов: {items.Count}.");
        items.Clear();
    }

    async void Convert_Click(object s, RoutedEventArgs e)
    {
        if (items.Count == 0)
        {
            AppLogger.Warn("Запрошена конвертация, но очередь пуста.");
            return;
        }

        cts = new CancellationTokenSource();
        var token = cts.Token;
        int done = 0, failed = 0, cancelled = 0;
        AppLogger.Info($"Начата пакетная конвертация. Файлов в очереди: {items.Count}.");

        try
        {
            foreach (var item in items)
            {
                if (token.IsCancellationRequested) break;
                try
                {
                    var plan = registry.FindPlan(item.Format, item.Target);
                    if (plan == null) throw new NotSupportedException("Нет доступного конвертера.");
                    item.Engine = plan.Description;
                    item.Status = "В работе";
                    var dir = settings.OutputBesideSource ? System.IO.Path.GetDirectoryName(item.Path)! : settings.OutputDirectory;
                    if (string.IsNullOrWhiteSpace(dir)) dir = System.IO.Path.GetDirectoryName(item.Path)!;
                    Directory.CreateDirectory(dir);
                    var output = System.IO.Path.Combine(dir, System.IO.Path.GetFileNameWithoutExtension(item.Path) + "." + item.Target.ToLowerInvariant());
                    if (File.Exists(output) && settings.ConflictPolicy == "Suffix")
                        output = System.IO.Path.Combine(dir, System.IO.Path.GetFileNameWithoutExtension(item.Path) + "_converted." + item.Target.ToLowerInvariant());

                    var job = new ConversionJob { SourcePath = item.Path, TargetFormat = item.Target, OutputPath = output, DetectedFormat = item.Format };
                    AppLogger.Info($"Конвертация начата: {item.Path} -> {output}; маршрут={plan.Description}");
                    var progress = new Progress<double>(p => StatusText.Text = $"{item.Name}: {p:P0}");
                    await new QueueRunner(registry).RunAsync(job, progress, token);
                    item.Status = "Готово";
                    item.ResultSize = File.Exists(output) ? FormatSize(new FileInfo(output).Length) : "";
                    done++;
                    AppLogger.Info($"Конвертация завершена: {item.Path} -> {output}; размер результата={item.ResultSize}");
                }
                catch (OperationCanceledException)
                {
                    item.Status = "Отменено";
                    cancelled++;
                    AppLogger.Warn($"Конвертация отменена: {item.Path}");
                    break;
                }
                catch (Exception ex)
                {
                    item.Status = "Ошибка: " + ex.Message;
                    failed++;
                    AppLogger.Error($"Ошибка конвертации файла: {item.Path}; цель={item.Target}", ex);
                    MessageBox.Show(ex.Message, $"Ошибка: {item.Name}", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
        catch (Exception ex)
        {
            AppLogger.Error("Критическая ошибка пакетной конвертации.", ex);
            MessageBox.Show(ex.Message, "Ошибка ConvertyAll", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            StatusText.Text = $"Завершено: {done} · ошибок: {failed} · отменено: {cancelled}";
            AppLogger.Info($"Пакетная конвертация завершена. Успешно: {done}; ошибок: {failed}; отменено: {cancelled}.");
            cts.Dispose();
            cts = null;
        }
    }

    void Cancel_Click(object s, RoutedEventArgs e)
    {
        if (cts == null) return;
        AppLogger.Warn("Пользователь запросил отмену конвертации.");
        cts.Cancel();
    }

    void Settings_Click(object s, RoutedEventArgs e)
    {
        AppLogger.Info("Открыто окно настроек.");
        var w = new SettingsWindow(settings, settingsService) { Owner = this };
        w.ShowDialog();
    }

    void OpenLogs_Click(object s, RoutedEventArgs e)
    {
        try
        {
            Directory.CreateDirectory(AppLogger.DirectoryPath);
            AppLogger.Info("Пользователь открыл папку журналов.");
            Process.Start(new ProcessStartInfo("explorer.exe", AppLogger.DirectoryPath) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            AppLogger.Error("Не удалось открыть папку журналов.", ex);
            MessageBox.Show($"Не удалось открыть папку журналов:\n{AppLogger.DirectoryPath}\n\n{ex.Message}", "ConvertyAll", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        trayIcon?.Dispose();
        trayIcon = null;
        AppLogger.Info("Главное окно закрыто.");
        base.OnClosed(e);
    }
}
