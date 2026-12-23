# ConvertyAll

**A lightweight, local file converter for Windows 10 and 11.**

ConvertyAll is a desktop application built with C#, .NET 8, and WPF. It brings multiple file conversion tools together in one place, with a focus on simplicity, flexibility, and local file processing.

**Project status:** Under active development. Supported formats and conversion capabilities depend on the installed external CLI engines and their builds.

## Features

- **File Queue** — manage multiple conversion tasks in one place.
- **Drag \& Drop** — add files by dragging them into the application.
- **Format Detection** — identify file types using file signatures and extensions.
- **Modular Architecture** — extensible conversion engine adapters.
- **External Engines** — integrate third-party command-line conversion tools.
- **Task Cancellation** — cancel ongoing conversion tasks.
- **Logging** — keep track of application operations and errors.
- **Local Settings** — save application preferences on your computer.
- **System Tray** — minimize the application, restore its window, or exit completely.
- **Windows Startup** — launch automatically with Windows or start minimized to the system tray.

## Installation

### Option 1 — Download a Release

1. Open the [Releases](https://github.com/nuggetMain/ConvertyAll/releases) page.
2. Download the latest `Setup.exe` when a release is available.
3. Run the installer.
4. Follow the installation instructions.

If no release is available yet, use the build-from-source instructions below.

### Option 2 — Build from Source

**Requirements:**

- Windows 10 or Windows 11 (x64).
- .NET 8 SDK.
- Inno Setup 6 (required only for creating the installer).
- Git (optional, for cloning the repository).

Clone the repository:

```
git clone https://github.com/nuggetMain/ConvertyAll.git
cd ConvertyAll
```

Publish the application:

```
dotnet publish src\ConvertyAll\ConvertyAll.csproj -c Release -r win-x64 --self-contained true -o publish
```

The published application will be available in the `publish/` directory.

### Build the Installer

Make sure Inno Setup 6 is installed, then run:

```
scripts\build_installer.bat
```

The script publishes the self-contained application and creates:

```
dist\Setup.exe
```

## External Conversion Engines

ConvertyAll uses external command-line tools to provide additional format support.

Depending on your needs, you can install:

| **Tool** | **Purpose** |
| --- | --- |
| FFmpeg | Audio and video conversion |
| ImageMagick | Image processing and conversion |
| LibreOffice | Office documents |
| Pandoc | Document conversion |
| 7-Zip | Archive operations |
| Calibre | Ebook conversion |

External tools can be installed separately and added to your system `PATH`, or portable versions can be placed in the `tools/` directory.

**Note:** Do not include third-party binaries in the repository without checking their licenses and redistribution requirements.

## Application Settings

Open **Settings → General** to configure application behavior.

- **Start with Windows** — automatically launch ConvertyAll when you sign in.
- **Start in System Tray** — start the application without opening its main window.
- **Minimize to System Tray on Close** — clicking the window's close button hides the application instead of exiting.

The application can be restored by double-clicking its system tray icon or using the tray menu.

To fully exit the application, select **Exit** from the tray menu.

For reliable Windows startup registration, use the installed or published `ConvertyAll.exe`. When running through `dotnet run`, the process path may point to `dotnet.exe`.

## Data and Logs

Application data is stored locally:

| **Data** | **Location** |
| --- | --- |
| Settings | `%AppData%\ConvertyAll\settings.json` |
| Logs | `%LocalAppData%\ConvertyAll\Logs` |

These paths currently retain the previous internal application identifier and may be renamed in a future migration.

## Project Structure

```
ConvertyAll/
├── .github/
│   ├── ISSUE_TEMPLATE/
│   └── workflows/           # GitHub Actions CI
├── docs/                    # Documentation and project map
├── installer/               # Inno Setup configuration
├── scripts/                 # Build scripts
├── src/
│   └── ConvertyAll/          # Current application source directory
├── tools/                   # Optional portable CLI engines
├── .gitignore
├── CONTRIBUTING.md
├── LICENSE
└── README.md
```

## Limitations

ConvertyAll is an actively developed project and is not yet a full replacement for professional commercial conversion software.

- Available formats depend on installed conversion engines.
- Not every engine build supports every codec or container.
- Some formats require additional components.
- The application does not yet provide a complete conversion matrix editor or advanced profiles for every engine.

The presence of a file extension in an adapter does not guarantee that the installed engine can process it.

## Contributing

Contributions, bug reports, and feature suggestions are welcome.

Before submitting a Pull Request, please read [CONTRIBUTING.md](CONTRIBUTING.md).

You can report issues through the [GitHub Issues](https://github.com/nuggetMain/ConvertyAll/issues) page.

## License

ConvertyAll is licensed under the **PolyForm Noncommercial License 1.0.0**.

You may use, modify, and redistribute the project for noncommercial purposes under the terms of the license.

Commercial use and sale are not permitted.

See the [LICENSE](LICENSE) file for the complete license terms.

---

**ConvertyAll — One tool. Multiple formats. No unnecessary complexity.**
