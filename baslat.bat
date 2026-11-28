@echo off
cd /d "%~dp0"
dotnet build ChatServer\ChatServer.csproj
if errorlevel 1 goto hata
dotnet build ChatClient\ChatClient.csproj
if errorlevel 1 goto hata
start "" "ChatServer\bin\Debug\net8.0-windows\ChatServer.exe"
start "" "ChatClient\bin\Debug\net8.0-windows\ChatClient.exe"
exit /b 0

:hata
echo.
echo Derleme basarisiz oldu. Yukaridaki hata mesajini kontrol edin.
pause
exit /b 1
