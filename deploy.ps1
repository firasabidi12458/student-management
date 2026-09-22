#Requires -RunAsAdministrator
param(
    [string]$Configuration = "Release",
    [string]$PublishDir = "D:\publish",
    [string]$SiteName = "StudentManagement",
    [string]$AppPoolName = "StudentManagementPool",
    [int]$Port = 8080
)

$ErrorActionPreference = "Stop"
$ProjectPath = Join-Path $PSScriptRoot "Student Management Student\Student Management Student.csproj"

Write-Host "=== 1. dotnet publish (csproj, not slnx) ===" -ForegroundColor Cyan
if (!(Test-Path $ProjectPath)) { throw "Project not found: $ProjectPath" }
# FIX: publish the actual ASP.NET Core csproj, not the .slnx
dotnet publish $ProjectPath -c $Configuration -o $PublishDir
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed" }

Write-Host "`n=== 2. Check IIS ===" -ForegroundColor Cyan
Import-Module WebAdministration -ErrorAction SilentlyContinue
if (!(Get-WindowsFeature -Name Web-Server -ErrorAction SilentlyContinue | Where-Object Installed)) {
    Write-Host "Installing IIS..." -ForegroundColor Yellow
    Install-WindowsFeature -Name Web-Server -IncludeManagementTools | Out-Null
}

Write-Host "`n=== 3. Check Hosting Bundle ===" -ForegroundColor Cyan
$hostBundle = Get-ItemProperty "HKLM:\SOFTWARE\Microsoft\ASP.NET Core\*" -ErrorAction SilentlyContinue
if (!$hostBundle) {
    Write-Host "ASP.NET Core Hosting Bundle not detected. Install it from https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
    Write-Host "After installing, reboot and re-run this script." -ForegroundColor Yellow
}

Write-Host "`n=== 4. Create folder ===" -ForegroundColor Cyan
New-Item -ItemType Directory -Force -Path $PublishDir | Out-Null

Write-Host "`n=== 5. Copy published files ===" -ForegroundColor Cyan
# publish already wrote to $PublishDir, nothing extra to copy

Write-Host "`n=== 6. Create App Pool ===" -ForegroundColor Cyan
if (Test-Path "IIS:\AppPools\$AppPoolName") { Remove-WebAppPool $AppPoolName -ErrorAction SilentlyContinue }
New-WebAppPool -Name $AppPoolName | Out-Null
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name managedRuntimeVersion -Value ""
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name managedPipelineMode -Value 0
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name autoStart -Value $true
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name startMode -Value "AlwaysRunning"
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name processModel.identityType -Value 2  # ApplicationPoolIdentity

Write-Host "`n=== 7. Create IIS Website ===" -ForegroundColor Cyan
if (Get-Website -Name $SiteName -ErrorAction SilentlyContinue) { Remove-Website -Name $SiteName }
if (Get-WebBinding -Name $SiteName -ErrorAction SilentlyContinue) { Remove-WebBinding -Name $SiteName -Port $Port -Protocol http }
New-Website -Name $SiteName -PhysicalPath $PublishDir -ApplicationPool $AppPoolName -Port $Port -Force | Out-Null
Set-ItemProperty "IIS:\Sites\$SiteName" -Name applicationDefaults.preloadEnabled -Value $true

Write-Host "`n=== 8. Configure permissions ===" -ForegroundColor Cyan
$aclUser = "IIS AppPool\$AppPoolName"
icacls $PublishDir /grant "$aclUser:(OI)(CI)RX" /T | Out-Null
icacls $PublishDir /grant "IIS_IUSRS:(OI)(CI)RX" /T | Out-Null
# SQL Express permission for the app pool (needs db_owner on StudentManagementSystem)
try {
    sqlcmd -S "localhost\SQLEXPRESS" -E -Q "IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'IIS AppPool\$AppPoolName') CREATE LOGIN [IIS AppPool\$AppPoolName] FROM WINDOWS; ALTER SERVER ROLE dbcreator ADD MEMBER [IIS AppPool\$AppPoolName];" 2>$null | Out-Null
} catch {}

Write-Host "`n=== 9. Start App Pool ===" -ForegroundColor Cyan
Start-WebAppPool -Name $AppPoolName -ErrorAction SilentlyContinue

Write-Host "`n=== 10. Start Website ===" -ForegroundColor Cyan
Start-Website -Name $SiteName -ErrorAction SilentlyContinue

Write-Host "`n=== 11. Open browser ===" -ForegroundColor Cyan
Start-Sleep 2
Start-Process "http://localhost:$Port"

Write-Host "`nDeploy done. Site: http://localhost:$Port  AppPool: $AppPoolName  Folder: $PublishDir" -ForegroundColor Green
