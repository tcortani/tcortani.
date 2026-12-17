$ErrorActionPreference = "Stop"
$installer = Join-Path $PSScriptRoot "engine/installer/MasterHub.iss"
if (-not (Test-Path $installer)) { throw "Pinned engine installer script not found: $installer" }

$content = Get-Content $installer -Raw
$codeMarker = "(?ms)^\[Code\]\s*.*\z"
if ($content -notmatch $codeMarker) { throw "Could not locate the installer [Code] section." }

$cleanInstallCode = @'
[Code]
var
  CleanInstallBackupDir: String;
  CleanInstallCompleted: Boolean;
  CleanInstallStarted: Boolean;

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

function HasCleanDataBaseline(): Boolean;
var
  BaselineVersion: String;
begin
  Result := RegQueryStringValue(HKCU, 'Software\Master Control', 'DataBaselineVersion', BaselineVersion);
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  ExistingDataDir: String;
begin
  if (CurStep = ssInstall) and not HasCleanDataBaseline() then
  begin
    CleanInstallStarted := True;
    ExistingDataDir := ExpandConstant('{userappdata}\MasterHub');
    if DirExists(ExistingDataDir) then
    begin
      CleanInstallBackupDir := ExpandConstant('{userappdata}\MasterHub-backup-before-clean-install-' +
        GetDateTimeString('yyyymmdd-hhnnss', '-', '-'));
      if not RenameFile(ExistingDataDir, CleanInstallBackupDir) then
        RaiseException('Could not archive previous MasterHub data; setup has stopped without changing it.');
    end;

    if not RegWriteStringValue(HKCU, 'Software\Master Control', 'DataBaselineVersion', '{#AppVersion}') then
    begin
      if (CleanInstallBackupDir <> '') and DirExists(CleanInstallBackupDir) then
        RenameFile(CleanInstallBackupDir, ExistingDataDir);
      RaiseException('Could not record the clean data baseline; setup cannot safely continue.');
    end;
  end;

  if CurStep = ssInstall then
  begin
    BackupOneProfile('windows-controls.json');
    BackupOneProfile('star-citizen-cockpit.json');
    BackupOneProfile('personal-controls.json');
  end;

  if CurStep = ssPostInstall then
    CleanInstallCompleted := True;
end;

procedure DeinitializeSetup();
var
  ExistingDataDir, FailedDataDir: String;
begin
  if CleanInstallCompleted or not CleanInstallStarted then exit;
  ExistingDataDir := ExpandConstant('{userappdata}\MasterHub');

  if (CleanInstallBackupDir <> '') and DirExists(CleanInstallBackupDir) then
  begin
    if DirExists(ExistingDataDir) then
    begin
      FailedDataDir := ExpandConstant('{userappdata}\MasterHub-failed-setup-' +
        GetDateTimeString('yyyymmdd-hhnnss', '-', '-'));
      if not RenameFile(ExistingDataDir, FailedDataDir) then
        RaiseException('Setup failed. The previous data backup remains at: ' + CleanInstallBackupDir);
    end;

    if not RenameFile(CleanInstallBackupDir, ExistingDataDir) then
      RaiseException('Setup failed. Restore the previous data manually from: ' + CleanInstallBackupDir);
  end;

  RegDeleteValue(HKCU, 'Software\Master Control', 'DataBaselineVersion');
end;
'@

$content = [regex]::Replace($content, $codeMarker, $cleanInstallCode)
if ($content -notmatch "CleanInstallBackupDir" -or $content -notmatch "DeinitializeSetup" -or $content -notmatch "CleanInstallCompleted" -or $content -notmatch "CleanInstallStarted") {
    throw "Installer clean-install patch did not apply correctly."
}
[IO.File]::WriteAllText($installer, $content, [Text.UTF8Encoding]::new($false))
Write-Host "First install archives legacy data with rollback on failure; later updates preserve settings and profiles."
