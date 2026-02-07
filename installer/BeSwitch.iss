; BeSwitch Installer Script for Inno Setup
; Download Inno Setup from: https://jrsoftware.org/isdl.php

#define MyAppName "BeSwitch"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "BeSwitch"
#define MyAppURL "https://github.com/user/BeSwitch"
#define MyAppExeName "BeSwitch.exe"

[Setup]
AppId={{B3SW1TCH-D3F4-ULT8-R0WS-3R53L3CT0R}}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
; Require admin for registry access
PrivilegesRequired=admin
OutputDir=..\installer\output
OutputBaseFilename=BeSwitch-Setup-{#MyAppVersion}
SetupIconFile=..\publish\BeSwitch.exe
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "..\publish\BeSwitch.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\publish\*.dll"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
Source: "..\publish\*.json"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Registry]
; Register BeSwitch as a browser
Root: HKLM; Subkey: "SOFTWARE\Clients\StartMenuInternet\BeSwitch"; ValueType: string; ValueName: ""; ValueData: "BeSwitch - Browser Selector"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Clients\StartMenuInternet\BeSwitch\Capabilities"; ValueType: string; ValueName: "ApplicationName"; ValueData: "BeSwitch"
Root: HKLM; Subkey: "SOFTWARE\Clients\StartMenuInternet\BeSwitch\Capabilities"; ValueType: string; ValueName: "ApplicationDescription"; ValueData: "Choose your browser for each link"
Root: HKLM; Subkey: "SOFTWARE\Clients\StartMenuInternet\BeSwitch\Capabilities"; ValueType: string; ValueName: "ApplicationIcon"; ValueData: "{app}\{#MyAppExeName},0"
Root: HKLM; Subkey: "SOFTWARE\Clients\StartMenuInternet\BeSwitch\Capabilities\URLAssociations"; ValueType: string; ValueName: "http"; ValueData: "BeSwitch.Url"
Root: HKLM; Subkey: "SOFTWARE\Clients\StartMenuInternet\BeSwitch\Capabilities\URLAssociations"; ValueType: string; ValueName: "https"; ValueData: "BeSwitch.Url"
Root: HKLM; Subkey: "SOFTWARE\Clients\StartMenuInternet\BeSwitch\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\{#MyAppExeName},0"
Root: HKLM; Subkey: "SOFTWARE\Clients\StartMenuInternet\BeSwitch\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" ""%1"""

; Register ProgId
Root: HKCR; Subkey: "BeSwitch.Url"; ValueType: string; ValueName: ""; ValueData: "BeSwitch URL"; Flags: uninsdeletekey
Root: HKCR; Subkey: "BeSwitch.Url"; ValueType: string; ValueName: "URL Protocol"; ValueData: ""
Root: HKCR; Subkey: "BeSwitch.Url\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\{#MyAppExeName},0"
Root: HKCR; Subkey: "BeSwitch.Url\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" ""%1"""

; Register in RegisteredApplications
Root: HKLM; Subkey: "SOFTWARE\RegisteredApplications"; ValueType: string; ValueName: "BeSwitch"; ValueData: "SOFTWARE\Clients\StartMenuInternet\BeSwitch\Capabilities"

[Run]
; Open Default Apps settings after installation
Filename: "ms-settings:defaultapps"; Description: "Open Windows Settings to set BeSwitch as default browser"; Flags: postinstall shellexec nowait skipifsilent

[UninstallRun]
; Nothing special needed - registry cleanup handled by Flags: uninsdeletekey

[Code]
procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    // Notify shell of association changes
    // This refreshes the cached associations
  end;
end;
