#define MyAppName "LocalForge"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "LocalForge"
#define ProjectRoot ".."
#define PublishDir ProjectRoot + "\publish"

[Setup]
AppId={{8A0B4B63-5D92-4C5B-AE39-11E10C5F9D42}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\LocalForge
DefaultGroupName=LocalForge
DisableProgramGroupPage=yes
OutputDir=..\dist
OutputBaseFilename=Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
ArchitecturesInstallIn64BitMode=x64
UninstallDisplayIcon={app}\LocalForge.exe

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Tasks]
Name: "desktopicon"; Description: "Создать ярлык на рабочем столе"; GroupDescription: "Дополнительные ярлыки:"

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "{#ProjectRoot}\tools\*"; DestDir: "{app}\tools"; Flags: ignoreversion recursesubdirs createallsubdirs skipifsourcedoesntexist

[Icons]
Name: "{group}\LocalForge"; Filename: "{app}\LocalForge.exe"
Name: "{autodesktop}\LocalForge"; Filename: "{app}\LocalForge.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\LocalForge.exe"; Description: "Запустить LocalForge"; Flags: nowait postinstall skipifsilent
