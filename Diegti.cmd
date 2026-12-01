@echo off
rem Monolito_Armavimas - idiegimas lokaliai (Tekla turi buti uzdaryta)
set SRC=%~dp0bin\Debug\Monolito_Armavimas.dll
set DST=C:\ProgramData\Trimble\Tekla Structures\2026.0\environments\common\extensions\Monolito_Armavimas
if not exist "%SRC%" (
  echo Nerastas %SRC%
  echo Pirma Visual Studio paspauskite Build - Rebuild Solution.
  pause
  exit /b 1
)
tasklist /FI "IMAGENAME eq TeklaStructures.exe" | find /I "TeklaStructures.exe" >nul
if not errorlevel 1 (
  echo Tekla dar atidaryta - uzdarykite ja ir paleiskite dar karta.
  pause
  exit /b 1
)
if not exist "%DST%" mkdir "%DST%"
copy /Y "%SRC%" "%DST%\" >nul
if errorlevel 1 (
  echo Nepavyko nukopijuoti i %DST%
  pause
  exit /b 1
)
echo Idiegta: %DST%\Monolito_Armavimas.dll
rem Piktogramos (v1.3): Bitmaps\et_element_<komponentas>.bmp - Tekla jas kesuoja, matoma perkrovus Tekla
set BMP=C:\ProgramData\Trimble\Tekla Structures\2026.0\Bitmaps
if not exist "%BMP%" mkdir "%BMP%"
copy /Y "%~dp0Piktogramos\Uzpildymo_Betono_Armavimas.bmp" "%BMP%\et_element_Uzpildymo_Betono_Armavimas.bmp" >nul
copy /Y "%~dp0Piktogramos\Monolitiniu_Ruozu_Kampu_Armavimas.bmp" "%BMP%\et_element_Monolitiniu_Ruozu_Kampu_Armavimas.bmp" >nul
if errorlevel 1 (echo Piktogramu nukopijuoti nepavyko - galima pridet ranka: Add thumbnail) else (echo Piktogramos: %BMP%)
echo HcDiafragmaC.dll palikite, kol modeliuose yra senu HC_Diafragma_C komponentu.
echo Paleiskite Tekla ir patikrinkite versija lango antrasteje.
pause
