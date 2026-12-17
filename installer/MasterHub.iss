; Inno Setup script. Built by .github/workflows/release.yml:
;   ISCC.exe /DAppVersion=0.1.2 /DSourceDir=<folder with the two exe files> installer\MasterHub.iss
#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif
#ifndef SourceDir
  #define SourceDir "..\publish"
#endif

[Setup]
AppId={{6F0B1B7B-5E0C-4C57-9B52-7A4D3E2C9A11}
AppName=Master Control
AppVersion={#AppVersion}
AppPublisher=Master Control
AppPublisherURL=https://github.com/tcortani/MasterHub
AppSupportURL=https://github.com/tcortani/MasterHub/issues
DefaultDirName={autopf}\Master Control
DefaultGroupName=Master Control
DisableProgramGroupPage=yes
; Installs for the current user only (no administrator prompt); the person can pick "all users" in the dialog.
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
LicenseFile=..\LICENSE
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
CloseApplications=yes
RestartApplications=no
UninstallDisplayIcon={app}\MasterHub.Avalonia.exe
OutputDir=..\installer-out
OutputBaseFilename=Master-Control-Setup-{#AppVersion}

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; Flags: unchecked
; On a first install, archive any orphaned/incomplete prior data and start with clean product defaults.
; On an in-place upgrade, this task is hidden and existing profiles/settings are preserved.
Name: "cleanprofiledata"; Description: "Start fresh: archive previous Master Control profiles and settings"; Check: not FileExists(ExpandConstant('{app}\\MasterHub.Avalonia.exe'))

[Files]
Source: "{#SourceDir}\MasterHub.Avalonia.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SourceDir}\masterhub-cli.exe"; DestDir: "{app}"; Flags: ignoreversion
; Seed the built-in defaults only when the profile does not exist. Never overwrite a user's edited profile on update.
; The clean-install workflow archives the old %APPDATA%\MasterHub folder first, so a clean install still gets fresh defaults.
Source: "{#SourceDir}\profiles\star-citizen-cockpit.json"; DestDir: "{userappdata}\MasterHub\profiles"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#SourceDir}\profiles\windows-controls.json"; DestDir: "{userappdata}\MasterHub\profiles"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#SourceDir}\assets\StarCitizen\*"; DestDir: "{userappdata}\MasterHub\assets\StarCitizen"; Flags: ignoreversion recursesubdirs createallsubdirs uninsneveruninstall
Source: "{#SourceDir}\profiles\personal-controls.json"; DestDir: "{userappdata}\MasterHub\profiles"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#SourceDir}\settings.json"; DestDir: "{userappdata}\MasterHub"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "..\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\NOTICE.md"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\Master Control"; Filename: "{app}\MasterHub.Avalonia.exe"
Name: "{autodesktop}\Master Control"; Filename: "{app}\MasterHub.Avalonia.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\MasterHub.Avalonia.exe"; Description: "Start Master Control"; Flags: nowait postinstall skipifsilent

; The installer updates program files but preserves %APPDATA%\MasterHub profiles and settings.
; Uninstalling removes only program files; profiles and settings stay in %APPDATA%\MasterHub.

[Code]
procedure BackupOneProfile(const FileName: String);
var
  ExistingPath, BackupDir, BackupPath: String;
begin
  ExistingPath := ExpandConstant('{userappdata}\\MasterHub\\profiles\\') + FileName;
  if not FileExists(ExistingPath) then exit;
  BackupDir := ExpandConstant('{userappdata}\\MasterHub\\profiles\\backup-before-setup');
  if not ForceDirectories(BackupDir) then
    RaiseException('Could not create profile backup folder: ' + BackupDir);
  BackupPath := BackupDir + '\\' + FileName + '.' + GetDateTimeString('yyyymmdd-hhnnss', '-', '-');
  if not CopyFile(ExistingPath, BackupPath, False) then
    RaiseException('Could not back up existing profile: ' + ExistingPath);
end;

procedure ArchivePreviousMasterHubData;
var
  DataDir, BackupDir: String;
begin
  DataDir := ExpandConstant('{userappdata}\\MasterHub');
  if not DirExists(DataDir) then exit;
  BackupDir := ExpandConstant('{userappdata}\\MasterHub-backup-before-clean-install-') +
    GetDateTimeString('yyyymmdd-hhnnss', '-', '-');
  if not RenameFile(DataDir, BackupDir) then
    RaiseException('Could not archive existing Master Control data: ' + DataDir);
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssInstall then
  begin
    if WizardIsTaskSelected('cleanprofiledata') then
      ArchivePreviousMasterHubData
    else
    begin
      BackupOneProfile('windows-controls.json');
      BackupOneProfile('star-citizen-cockpit.json');
      BackupOneProfile('personal-controls.json');
    end;
  end;
end;
