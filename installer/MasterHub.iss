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
AppPublisherURL=https://github.com/tcortani/tcortani.
AppSupportURL=https://github.com/tcortani/tcortani./issues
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
Name: "cleanprofiledata"; Description: "Start fresh: archive previous Master Control profiles and settings"; Check: not FileExists(ExpandConstant('{app}\MasterHub.Avalonia.exe'))

[Files]
Source: "{#SourceDir}\MasterHub.Avalonia.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SourceDir}\masterhub-cli.exe"; DestDir: "{app}"; Flags: ignoreversion
; Seed the built-in defaults only when the profile does not exist. Never overwrite a user's edited profile on update.
; The first-install task archives the old %APPDATA%\MasterHub folder before these defaults are copied.
Source: "{#SourceDir}\profiles\*.json"; DestDir: "{userappdata}\MasterHub\profiles"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#SourceDir}\assets\StarCitizen\*"; DestDir: "{userappdata}\MasterHub\assets\StarCitizen"; Flags: ignoreversion recursesubdirs createallsubdirs uninsneveruninstall
Source: "{#SourceDir}\settings.json"; DestDir: "{userappdata}\MasterHub"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#SourceDir}\MIGRATE-PROFILE-ARTWORK.ps1"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SourceDir}\Artwork\ARTWORK-MANIFEST.json"; DestDir: "{app}\Artwork"; Flags: ignoreversion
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
  ExistingPath := ExpandConstant('{userappdata}\MasterHub\profiles\') + FileName;
  if not FileExists(ExistingPath) then exit;
  BackupDir := ExpandConstant('{userappdata}\MasterHub\profiles\backup-before-setup');
  if not ForceDirectories(BackupDir) then
    RaiseException('Could not create profile backup folder: ' + BackupDir);
  BackupPath := BackupDir + '\' + FileName + '.' + GetDateTimeString('yyyymmdd-hhnnss', '-', '-');
  if not CopyFile(ExistingPath, BackupPath, False) then
    RaiseException('Could not back up existing profile: ' + ExistingPath);
end;

procedure ArchivePreviousMasterHubData;
var
  DataDir, BackupDir: String;
begin
  DataDir := ExpandConstant('{userappdata}\MasterHub');
  if not DirExists(DataDir) then exit;
  BackupDir := ExpandConstant('{userappdata}\MasterHub-backup-before-clean-install-') +
    GetDateTimeString('yyyymmdd-hhnnss', '-', '-');
  if not RenameFile(DataDir, BackupDir) then
    RaiseException('Could not archive existing Master Control data: ' + DataDir);
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  ResultCode: Integer;
  PowerShellPath, MigrationScript, ManifestPath, Parameters: String;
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

  if CurStep = ssPostInstall then
  begin
    PowerShellPath := ExpandConstant('{sys}\WindowsPowerShell\v1.0\powershell.exe');
    MigrationScript := ExpandConstant('{app}\MIGRATE-PROFILE-ARTWORK.ps1');
    ManifestPath := ExpandConstant('{app}\Artwork\ARTWORK-MANIFEST.json');
    Parameters := '-NoProfile -ExecutionPolicy Bypass -File "' + MigrationScript +
      '" -ManifestPath "' + ManifestPath + '" -DataRoot "' +
      ExpandConstant('{userappdata}\MasterHub') + '"';
    if not Exec(PowerShellPath, Parameters, '', SW_HIDE, ewWaitUntilTerminated, ResultCode) then
      RaiseException('Could not launch the Master Control artwork migration.');
    if ResultCode <> 0 then
      RaiseException('Master Control artwork migration failed with exit code ' + IntToStr(ResultCode) + '.');
  end;
end;
