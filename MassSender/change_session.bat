@echo off
chcp 65001 >nul

echo 📱 Доступные сессии:
echo.

REM Читаем файл с сессиями и показываем доступные
if exist "sessions\sessions.txt" (
    for /f "tokens=1 delims==" %%i in ('findstr /v "^#" sessions\sessions.txt ^| findstr /v "^$"') do (
        if not "%%i"=="" echo   - %%i
    )
) else (
    echo ❌ Файл sessions\sessions.txt не найден!
    pause
    exit /b 1
)

echo.
set /p session_name="Введите имя сессии для активации: "

REM Проверяем, существует ли сессия
findstr /b "%session_name%=" sessions\sessions.txt >nul
if %errorlevel% equ 0 (
    echo %session_name% > active_session.txt
    echo ✅ Сессия '%session_name%' активирована!
    echo 📱 Теперь программа будет использовать эту сессию для рассылки.
) else (
    echo ❌ Сессия '%session_name%' не найдена в конфигурации!
)

pause
