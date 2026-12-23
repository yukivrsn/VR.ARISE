@echo off
echo =======================================================
echo    ARISE Care VR - Immersive Student Wellbeing Space
echo                 Full System Launcher
echo =======================================================
echo.

cd /d "%~dp0"

echo [1/3] Starting Authoritative Multiplayer Server on port 8085...
start "ARISE VR - Multiplayer Server" cmd /k "cd multiplayer-server && node server.js"

timeout /t 2 /nobreak >nul

echo [2/3] Starting Backend API Server on port 3001...
start "ARISE VR - Backend Mock" cmd /k "cd backend-mock && node server.js"

timeout /t 2 /nobreak >nul

echo [3/3] Starting Web Client Server on port 8080...
start "ARISE VR - Web Client Host" cmd /k "cd web-client && npx serve -l 8080 ."

timeout /t 2 /nobreak >nul

echo.
echo Launching Two Live Multiplayer Clients for Testing...
echo Instance 1 (Facilitator): http://localhost:8080/?room=calm-room-01&name=Dr.%20Elena&role=Facilitator
echo Instance 2 (Student):     http://localhost:8080/?room=calm-room-01&name=Student%20Maya&role=Student
echo Website Embed Demo:       http://localhost:8080/embed-widget.html
echo.

start "" "http://localhost:8080/?room=calm-room-01&name=Dr.%20Elena&role=Facilitator"
timeout /t 1 /nobreak >nul
start "" "http://localhost:8080/?room=calm-room-01&name=Student%20Maya&role=Student"

echo All services launched!
