@echo off
rem Sohbet botunun kullandigi Ollama programini ve dil modelini kurar.
set OLLAMA=%LOCALAPPDATA%\Programs\Ollama\ollama.exe

if not exist "%OLLAMA%" (
    echo Ollama kuruluyor...
    winget install --id Ollama.Ollama -e --accept-package-agreements --accept-source-agreements
)
if not exist "%OLLAMA%" (
    echo Ollama kurulamadi. https://ollama.com/download adresinden elle kurup tekrar deneyin.
    pause
    exit /b 1
)

echo.
echo 1 - gemma3:4b  (3,3 GB, onerilen)
echo 2 - gemma3:1b  (0,8 GB, zayif bilgisayarlar icin)
set MODEL=gemma3:4b
choice /c 12 /m "Indirilecek model"
if errorlevel 2 set MODEL=gemma3:1b

"%OLLAMA%" pull %MODEL%
if errorlevel 1 (
    echo Model indirilemedi. Internet baglantinizi ve Ollama'nin acik oldugunu kontrol edin.
    pause
    exit /b 1
)

echo.
echo Kurulum tamam. Uygulamayi baslatmak icin: dotnet run --project Chatbot
pause
