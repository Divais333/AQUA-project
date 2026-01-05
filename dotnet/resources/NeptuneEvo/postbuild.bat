@echo off
if not exist "%~dp0..\..\..\dotnet\resources\NeptuneEvo\meta.xml" (
	xcopy "%~dp0ServerConfigs" "%~dp0..\..\..\dotnet\resources\NeptuneEvo\" /E /I /Y
)
if not exist "%~dp0..\..\..\settings" (
	xcopy "%~dp0ServerConfigs\settings" "%~dp0..\..\..\settings" /E /I /Y
)
xcopy "%~dp0bin\Debug\netcoreapp3.1\*.dll" "%~dp0..\..\..\dotnet\resources\NeptuneEvo" /S /I /Y
xcopy "%~dp0bin\Debug\netcoreapp3.1\*.pdb" "%~dp0..\..\..\dotnet\resources\NeptuneEvo" /S /I /Y
xcopy "%~dp0bin\Debug\netcoreapp3.1\*.json" "%~dp0..\..\..\dotnet\resources\NeptuneEvo" /S /I /Y