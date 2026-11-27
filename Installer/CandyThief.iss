; Candy Thief 0.1.0 per-user installer.
; Packages the Unity Mono Windows x64 player. No downloads, no Unity/Python/VS.

#define MyAppName "Candy Thief"
#define MyAppVersion "0.1.0"
#define MyAppExeName "CandyThief.exe"
#define PlayerDir "..\Dist\Windows"

[Setup]
AppId={{A7C3E1B4-6D28-4F5A-9B70-2E8C4D1A6F93}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher=Candy Thief
DefaultDirName={localappdata}\CandyThief
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=..\Dist
OutputBaseFilename=CandyThief_Setup_v0.1.0
Compression=lzma2
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest
MinVersion=10.0
WizardStyle=modern
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
CloseApplications=yes
RestartApplications=no

[Languages]
Name: "korean"; MessagesFile: "compiler:Languages\Korean.isl"

[Files]
Source: "{#PlayerDir}\*"; DestDir: "{app}"; Excludes: "CandyThief_BackUpThisFolder_ButDontShipItWithYourGame\*"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{userdesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{#MyAppName} 실행"; Flags: nowait postinstall skipifsilent
