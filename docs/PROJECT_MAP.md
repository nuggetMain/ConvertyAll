# Карта проекта ConvertyAll

## Исходный код

- `src/ConvertyAll/ConvertyAll.csproj` — WPF-проект .NET 8.
- `src/ConvertyAll/App.xaml(.cs)` — запуск приложения и тема.
- `src/ConvertyAll/MainWindow.xaml(.cs)` — главное окно, очередь, drag & drop и открытие папки логов.
- `src/ConvertyAll/SettingsWindow.xaml(.cs)` — окно настроек.
- `src/ConvertyAll/Models/ConversionJob.cs` — модели задач и результатов.
- `src/ConvertyAll/Engines/IConverterEngine.cs` — контракт движка.
- `src/ConvertyAll/Engines/*Engine.cs` — адаптеры форматов.
- `src/ConvertyAll/Infrastructure/FormatDetector.cs` — определение формата.
- `src/ConvertyAll/Infrastructure/ProcessRunner.cs` — запуск внешних процессов.
- `src/ConvertyAll/Infrastructure/AppLogger.cs` — журнал в `%LocalAppData%/ConvertyAll/Logs`.
- `src/ConvertyAll/Services/ConverterRegistry.cs` — поиск маршрута конвертации.
- `src/ConvertyAll/Services/QueueRunner.cs` — выполнение очереди.
- `src/ConvertyAll/Services/SettingsService.cs` — сохранение настроек и регистрация автозапуска Windows.
- `MainWindow.xaml.cs` — также управляет значком системного трея, восстановлением окна и полным выходом.

## Настройки запуска

`AppSettings` хранит `StartWithWindows`, `StartInTray` и `MinimizeToTrayOnClose`. `App.OnStartup` читает настройки и поддерживает аргумент `--tray`. `SettingsService.ApplyWindowsStartup` обновляет значение `ConvertyAll` в `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`. Иконка трея создаётся главным окном; закрытие через крестик может скрывать окно, а пункт «Выход» завершает приложение.

## Сборка и документация

- `scripts/build_installer.bat` — публикация приложения и сборка установщика.
- `installer/ConvertyAll.iss` — конфигурация Inno Setup.
- `.github/workflows/windows-build.yml` — автоматическая сборка в GitHub Actions.
- `tools/` — необязательные portable CLI-движки; бинарные файлы по умолчанию не коммитятся.
- `publish/` — временный результат `dotnet publish`, не коммитится.
- `dist/` — собранные установщики, не коммитятся.
