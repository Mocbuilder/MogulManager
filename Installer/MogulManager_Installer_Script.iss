
#define MyAppName "MogulManager"
#define MyAppVersion "0.1.0-beta"
#define MyAppPublisher "Mocbuilder"
#define MyAppURL "https://github.com/Mocbuilder/MogulManager"
#define MyAppExeName "MogulManager.exe"
#define DoubleAmp(Value) StringChange(Value, "&", "&&")

[Setup]
AppId={{6BF2DD36-739E-48F3-A25B-F9B77939DEF8}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}

; Install everything into LocalAppData
DefaultDirName={localappdata}\{#MyAppName}
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest

UninstallDisplayIcon={app}\{#MyAppExeName}
DefaultGroupName={#MyAppName}
AllowNoIcons=yes

LicenseFile=C:\Users\nicof\source\repos\MogulManager\LICENSE.txt

OutputDir=C:\Users\nicof\source\repos\MogulManager\Installer
OutputBaseFilename=MogulManager_Installer

SetupIconFile=C:\Users\nicof\Pictures\mocbuilder_images\mogulmanager\VERT_MineMogul_Icon.ico

SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
Source: "C:\Users\nicof\source\repos\MogulManager\bin\Release\net9.0-windows\publish\win-x86\MogulManager.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "C:\Users\nicof\source\repos\MogulManager\bin\Release\net9.0-windows\publish\win-x86\appsettings.json"; DestDir: "{app}"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "C:\Users\nicof\source\repos\MogulManager\LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "C:\Users\nicof\source\repos\MogulManager\README.md"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#DoubleAmp(MyAppName)}}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; Intentionally empty: preserve application files and configuration.
