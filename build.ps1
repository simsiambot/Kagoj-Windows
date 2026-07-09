$ErrorActionPreference = 'Stop'

# Define local .NET directory
$dotNetDir = Join-Path $PSScriptRoot ".dotnet"
$dotNetExe = Join-Path $dotNetDir "dotnet.exe"
$installScript = Join-Path $PSScriptRoot "dotnet-install.ps1"

# Download the install script if it doesn't exist
if (-not (Test-Path $installScript)) {
    Write-Host "Downloading dotnet-install.ps1..."
    Invoke-WebRequest -Uri "https://dot.net/v1/dotnet-install.ps1" -OutFile $installScript
}

# Install the .NET 8.0 SDK locally if not present
if (-not (Test-Path $dotNetExe)) {
    Write-Host "Installing local .NET 8.0 SDK..."
    & $installScript -Channel 8.0 -InstallDir $dotNetDir
}

# Build the project (self-contained so users don't need .NET either)
Write-Host "Building Kagoj as a self-contained executable..."
& $dotNetExe publish Papery.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o (Join-Path $PSScriptRoot "publish")

Write-Host "Build complete! Check the 'publish' folder for your executable."
