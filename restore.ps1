#Requires -RunAsAdministrator
# Restores StudentManagementSystem from the latest .bak created by the app
$ErrorActionPreference = "Stop"
$backupFile = "C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\Backup\StudentManagementSystem.bak"
if (!(Test-Path $backupFile)) { throw "Backup file not found: $backupFile" }

Import-Module WebAdministration -ErrorAction SilentlyContinue
Write-Host "Stopping IIS pools..." -ForegroundColor Cyan
Stop-WebAppPool Demo1Pool -ErrorAction SilentlyContinue; Stop-Website -Name StudentManagement -ErrorAction SilentlyContinue
Stop-WebAppPool -Name StudentManagementPool -ErrorAction SilentlyContinue; Stop-WebAppPool DefaultAppPool -ErrorAction SilentlyContinue
Start-Sleep 2

Write-Host "Restoring database..." -ForegroundColor Cyan
sqlcmd -S "localhost\SQLEXPRESS" -E -Q "USE master; ALTER DATABASE [StudentManagementSystem] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; RESTORE DATABASE [StudentManagementSystem] FROM DISK = '$backupFile' WITH REPLACE, RECOVERY; ALTER DATABASE [StudentManagementSystem] SET MULTI_USER; PRINT 'Restore done';"
if ($LASTEXITCODE -ne 0) { throw "Restore failed" }

Write-Host "Starting IIS pools..." -ForegroundColor Cyan
Start-WebAppPool Demo1Pool -ErrorAction SilentlyContinue; Start-WebAppPool -Name StudentManagementPool -ErrorAction SilentlyContinue
Start-Website -Name StudentManagement -ErrorAction SilentlyContinue; Start-WebAppPool DefaultAppPool -ErrorAction SilentlyContinue

Write-Host "Done. Backup restored from $backupFile" -ForegroundColor Green
