# Build script for OpenWithSourceGit VSIX extension
# This script loads the Visual Studio Developer environment and builds the solution

param(
    [string]$Configuration = "Debug"
)

$ErrorActionPreference = "Stop"

# Find Visual Studio installation
$vsPath = "C:\Program Files\Microsoft Visual Studio\18\Professional"
if (-not (Test-Path $vsPath)) {
    $vsPath = "C:\Program Files\Microsoft Visual Studio\2022\Professional"
    if (-not (Test-Path $vsPath)) {
        $vsPath = "C:\Program Files\Microsoft Visual Studio\2022\Enterprise"
    }
}

$msbuildPath = "$vsPath\MSBuild\Current\Bin\MSBuild.exe"
if (-not (Test-Path $msbuildPath)) {
    Write-Error "MSBuild not found at: $msbuildPath"
    exit 1
}

Write-Host "Using MSBuild from: $msbuildPath" -ForegroundColor Green
Write-Host "Building configuration: $Configuration" -ForegroundColor Green
Write-Host ""

# Build the solution
& $msbuildPath /restore /t:Build /p:Configuration=$Configuration /verbosity:minimal /nologo

if ($LASTEXITCODE -eq 0) {
    Write-Host "`nBuild succeeded!" -ForegroundColor Green
} else {
    Write-Host "`nBuild failed with exit code: $LASTEXITCODE" -ForegroundColor Red
    exit $LASTEXITCODE
}
