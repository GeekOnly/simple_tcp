@echo off
echo Building Rust DLL for Unity...
echo.

REM Build the Rust library as a Windows DLL
cargo build --release --lib

REM Check if build was successful
if %ERRORLEVEL% NEQ 0 (
    echo.
    echo Build failed!
    pause
    exit /b 1
)

REM Copy the DLL to Unity plugins folder (adjust path as needed)
set "SOURCE_DLL=target\release\simple_tcp.dll"
set "UNITY_PLUGINS=unity\Plugins"

if exist "%SOURCE_DLL%" (
    if not exist "%UNITY_PLUGINS%" (
        mkdir "%UNITY_PLUGINS%"
    )
    
    copy "%SOURCE_DLL%" "%UNITY_PLUGINS%\"
    echo.
    echo DLL copied to %UNITY_PLUGINS%\simple_tcp.dll
    echo.
    echo Build complete! You can now use the DLL in Unity.
    echo.
    echo Instructions:
    echo 1. Copy the unity folder to your Unity project's Assets folder
    echo 2. Make sure simple_tcp.dll is in Assets/Plugins/
    echo 3. Attach TcpClient.cs or TcpManager.cs to a GameObject
    echo 4. Run your Rust server: cargo run --bin tcp_demo server
    echo 5. Test the Unity TCP client
) else (
    echo.
    echo Error: DLL not found at %SOURCE_DLL%
    echo Make sure the build completed successfully.
)

echo.
pause
