@echo off
echo Publishing ASP.NET app...
dotnet publish "Student Management Student/Student Management Student.csproj" -c Release -o D:\publish
if errorlevel 1 exit /b 1
echo Installing python deps...
pip install pywebview requests pyinstaller
echo Building desktop exe with PyInstaller...
pyinstaller --noconfirm --windowed --name StudentManagement --icon "Student Management Student\wwwroot\favicon.ico" --add-data "D:/publish;webapp" launcher.py
echo Done. Exe at dist\StudentManagement\StudentManagement.exe  (one-folder) or dist\StudentManagement.exe if --onefile
pause
