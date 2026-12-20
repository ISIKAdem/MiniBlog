@echo off
REM ===================================================
REM  MiniBlogDb veritabanini SQL Server Express'e kurar
REM  (MiniBlogDb.sql dosyasini sqlcmd ile calistirir)
REM ===================================================
setlocal
set SQLCMD=sqlcmd
where sqlcmd >nul 2>nul
if errorlevel 1 set SQLCMD="C:\Program Files\Microsoft SQL Server\Client SDK\ODBC\170\Tools\Binn\SQLCMD.EXE"

echo MiniBlogDb veritabani olusturuluyor (.\SQLEXPRESS)...
echo.
%SQLCMD% -S .\SQLEXPRESS -E -f 65001 -b -i "%~dp0MiniBlogDb.sql"

if errorlevel 1 (
    echo.
    echo [HATA] Script calistirilamadi.
    echo  - SQL Server Express kurulu ve calisiyor mu?
    echo  - Sunucu adi .\SQLEXPRESS mi?
) else (
    echo.
    echo [TAMAM] Veritabani hazir. Simdi Visual Studio'da MiniBlog.sln dosyasini acabilirsin.
)
echo.
pause
