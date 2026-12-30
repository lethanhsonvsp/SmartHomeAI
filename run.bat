@echo off
rem Cai (lan dau) va mo SmartHomeAI tren Windows, khong can Docker. Chay lai nhieu lan cung an toan.
rem Dong cua so nay la tat ung dung.
setlocal
cd /d "%~dp0"
title SmartHomeAI
chcp 65001 >nul
set PYTHONUTF8=1
set PIP_DISABLE_PIP_VERSION_CHECK=1
set "APP=http://localhost:5037"

call :port 5037
if not errorlevel 1 (
  echo SmartHomeAI dang chay, mo trinh duyet.
  start "" %APP%
  exit /b 0
)

echo == 1/5 .NET SDK 10 va Python
dotnet --list-sdks 2>nul | findstr /b "10." >nul
if errorlevel 1 (
  winget install --id Microsoft.DotNet.SDK.10 -e --accept-source-agreements --accept-package-agreements
  set RESTART=1
)
set "PY="
for %%P in ("py -3" "python") do if not defined PY (
  %%~P -c "import sys,venv,ensurepip; sys.exit(sys.version_info < (3, 11))" >nul 2>&1 && set "PY=%%~P"
)
if not defined PY (
  winget install --id Python.Python.3.13 -e --accept-source-agreements --accept-package-agreements
  set RESTART=1
)
if defined RESTART (
  echo Vua cai them cong cu. Dong cua so nay roi chay lai run.bat.
  echo Neu winget bao loi: cai tay .NET SDK 10 va Python 3.13.
  pause
  exit /b 1
)

echo == 2/5 Thu vien Python (lan dau mat vai phut)
call :venv sim sim\requirements.txt || goto :fail
call :venv ai ai\pyproject.toml || goto :fail
call :venv . tapo || goto :fail
ai\.venv\Scripts\python.exe ai\tools\fetch_model.py yolov8m-pose || (
  echo.
  echo CANH BAO: chua tai duoc mo hinh AI nen chua bat duoc AI camera. Cac phan khac van chay.
  echo Neu loi CERTIFICATE_VERIFY_FAILED: tuong lua cua mang dang chan, doi sang mang khac roi chay lai run.bat.
  echo.
)

echo == 3/5 Mosquitto (MQTT, cong 1883)
call :port 1883
if not errorlevel 1 goto :build
set "MOSQ=%ProgramFiles%\mosquitto\mosquitto.exe"
if not exist "%MOSQ%" winget install --id EclipseFoundation.Mosquitto -e --accept-source-agreements --accept-package-agreements
rem Bo cai co the da tu bat dich vu Mosquitto
call :port 1883
if not errorlevel 1 goto :build
if not exist "%MOSQ%" (
  echo Khong tim thay Mosquitto. Cai tay tu https://mosquitto.org/download/ roi chay lai.
  goto :fail
)
start "" /b "%MOSQ%" -c infra\mosquitto\mosquitto.windows.conf

:build
echo == 4/5 Dung ma .NET
dotnet build src\SmartHomeAI.Hub -v q --nologo || goto :fail
dotnet build src\SmartHomeAI.Dashboard\SmartHomeAI.Dashboard -v q --nologo || goto :fail

echo == 5/5 Mo %APP% (dong cua so nay de tat)
set "Hub__Args=run --no-build --project src/SmartHomeAI.Hub --no-launch-profile"
if not defined NO_BROWSER start "" /b powershell -NoProfile -Command "for($i=0;$i -lt 60;$i++){try{$c=New-Object Net.Sockets.TcpClient('127.0.0.1',5037);$c.Close();Start-Process '%APP%';break}catch{Start-Sleep 1}}"
dotnet run --no-build --project src\SmartHomeAI.Dashboard\SmartHomeAI.Dashboard || goto :fail
exit /b 0

:fail
echo.
echo LOI: xem thong bao phia tren.
pause
exit /b 1

rem errorlevel 0 neu cong %1 tren may dang mo
:port
powershell -NoProfile -Command "try{$c=New-Object Net.Sockets.TcpClient('127.0.0.1',%1);$c.Close();exit 0}catch{exit 1}"
exit /b %errorlevel%

rem %1 = thu muc chua .venv, %2 = tep khai bao phu thuoc (hoac "tapo"); chi cai lai khi khai bao doi
:venv
set "VPY=%~1\.venv\Scripts\python.exe"
set "WANT=%TEMP%\smarthome-deps.txt"
if "%~2"=="tapo" (
  >"%WANT%" echo tapo==0.13.0
) else if /i "%~x2"==".toml" (
  %PY% -c "import sys,tomllib; print(*tomllib.load(open(sys.argv[1],'rb'))['project']['dependencies'], sep='\n')" "%~2" >"%WANT%" || exit /b 1
) else (
  copy /y "%~2" "%WANT%" >nul || exit /b 1
)
if exist "%VPY%" fc /b "%WANT%" "%~1\.venv\installed.txt" >nul 2>&1 && exit /b 0
if not exist "%VPY%" %PY% -m venv "%~1\.venv" || exit /b 1
"%VPY%" -m pip install -q -r "%WANT%" || exit /b 1
copy /y "%WANT%" "%~1\.venv\installed.txt" >nul
exit /b 0
