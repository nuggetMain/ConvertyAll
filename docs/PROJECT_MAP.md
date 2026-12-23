# Карта проекта LocalForge

## Исходный код

- `src/LocalForge/LocalForge.csproj` — WPF-проект .NET 8.
- `src/LocalForge/App.xaml(.cs)` — запуск приложения и тема.
- `src/LocalForge/MainWindow.xaml(.cs)` — главное окно, очередь, drag & drop и открытие папки логов.
- `src/LocalForge/SettingsWindow.xaml(.cs)` — окно настроек.
- `src/LocalForge/Models/ConversionJob.cs` — модели задач и результатов.
- `src/LocalForge/Engines/IConverterEngine.cs` — контракт движка.
- `src/LocalForge/Engines/*Engine.cs` — адаптеры форматов.
- `src/LocalForge/Infrastructure/FormatDetector.cs` — определение формата.
- `src/LocalForge/Infrastructure/ProcessRunner.cs` — запуск внешних процессов.
- `src/LocalForge/Infrastructure/AppLogger.cs` — журнал в `%LocalAppData%/LocalForge/Logs`.
- `src/LocalForge/Services/ConverterRegistry.cs` — поиск маршрута конвертации.
- `src/LocalForge/Services/QueueRunner.cs` — выполнение очереди.
- `src/LocalForge/Services/SettingsService.cs` — сохранение настроек и регистрация автозапуска Windows.
- `MainWindow.xaml.cs` — также управляет значком системного трея, восстановлением окна и полным выходом.

## Настройки запуска

`AppSettings` хранит `StartWithWindows`, `StartInTray` и `MinimizeToTrayOnClose`. `App.OnStartup` читает настройки и поддерживает аргумент `--tray`. `SettingsService.ApplyWindowsStartup` обновляет значение `LocalForge` в `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`. Иконка трея создаётся главным окном; закрытие через крестик может скрывать окно, а пункт «Выход» завершает приложение.

## Сборка и документация

- `scripts/build_installer.bat` — публикация приложения и сборка установщика.
- `installer/LocalForge.iss` — конфигурация Inno Setup.
- `.github/workflows/windows-build.yml` — автоматическая сборка в GitHub Actions.
- `tools/` — необязательные portable CLI-движки; бинарные файлы по умолчанию не коммитятся.
- `publish/` — временный результат `dotnet publish`, не коммитится.
- `dist/` — собранные установщики, не коммитятся.
