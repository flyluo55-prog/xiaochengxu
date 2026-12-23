@echo off
setlocal
pushd "%~dp0" || exit /b 1
node tools\local\release.cjs
set "rc=%errorlevel%"
popd
if not "%rc%"=="0" echo FAILED (%rc%)
pause
exit /b %rc%
