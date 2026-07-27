# GBLN CLI Installer for Windows
# Supports: Windows x64
#
# Usage:
#   irm https://raw.githubusercontent.com/ProVivianVossNet/gbln/main/start/install.ps1 | iex
#   iwr -useb https://raw.githubusercontent.com/ProVivianVossNet/gbln/main/start/install.ps1 | iex

$ErrorActionPreference = 'Stop'

# Configuration
$Repo = "ProVivianVossNet/gbln"
$InstallDir = if ($env:GBLN_INSTALL_DIR) { $env:GBLN_INSTALL_DIR } else { "$env:USERPROFILE\.gbln\bin" }
$Version = if ($env:GBLN_VERSION) { $env:GBLN_VERSION } else { "latest" }

# Helper functions
function Write-Info {
    param([string]$Message)
    Write-Host "==> " -ForegroundColor Blue -NoNewline
    Write-Host $Message
}

function Write-Success {
    param([string]$Message)
    Write-Host "✓ " -ForegroundColor Green -NoNewline
    Write-Host $Message
}

function Write-Error {
    param([string]$Message)
    Write-Host "✗ Error: " -ForegroundColor Red -NoNewline
    Write-Host $Message
    exit 1
}

function Write-Warn {
    param([string]$Message)
    Write-Host "⚠ " -ForegroundColor Yellow -NoNewline
    Write-Host $Message
}

# Detect platform
function Get-Platform {
    $arch = if ([Environment]::Is64BitOperatingSystem) { "x64" } else { Write-Error "32-bit Windows is not supported" }

    if (-not ($PSVersionTable.PSVersion.Major -ge 5)) {
        Write-Error "PowerShell 5.0 or higher is required"
    }

    return "windows-$arch"
}

# Get latest version from GitHub
function Get-LatestVersion {
    Write-Info "Fetching latest version from GitHub..."

    try {
        $response = Invoke-RestMethod -Uri "https://api.github.com/repos/$Repo/releases/latest"
        $version = $response.tag_name -replace '^v', ''

        if ([string]::IsNullOrEmpty($version)) {
            Write-Error "Failed to fetch latest version"
        }

        return $version
    }
    catch {
        Write-Error "Failed to fetch latest version: $_"
    }
}

# Download and install
function Install-GBLN {
    param(
        [string]$Platform,
        [string]$Version
    )

    $archiveName = "gbln-cli-$Version-$Platform.zip"
    $downloadUrl = "https://github.com/$Repo/releases/download/v$Version/$archiveName"
    $tempDir = [System.IO.Path]::GetTempPath()
    $archivePath = Join-Path $tempDir $archiveName
    $extractPath = Join-Path $tempDir "gbln-cli-extract"

    Write-Info "Detected platform: $Platform"
    Write-Info "Installing GBLN CLI v$Version..."

    # Download
    Write-Info "Downloading from $downloadUrl..."
    try {
        Invoke-WebRequest -Uri $downloadUrl -OutFile $archivePath -UseBasicParsing
    }
    catch {
        Write-Error "Download failed: $_"
    }

    # Extract
    Write-Info "Extracting archive..."
    try {
        if (Test-Path $extractPath) {
            Remove-Item $extractPath -Recurse -Force
        }
        Expand-Archive -Path $archivePath -DestinationPath $extractPath -Force
    }
    catch {
        Write-Error "Extraction failed: $_"
    }

    # Install
    Write-Info "Installing to $InstallDir..."
    try {
        if (-not (Test-Path $InstallDir)) {
            New-Item -ItemType Directory -Path $InstallDir -Force | Out-Null
        }

        $binaryPath = Join-Path $extractPath "gbln.exe"
        if (Test-Path $binaryPath) {
            Copy-Item $binaryPath -Destination (Join-Path $InstallDir "gbln.exe") -Force
        }
        else {
            Write-Error "Binary not found in archive"
        }
    }
    catch {
        Write-Error "Installation failed: $_"
    }

    # Cleanup
    Remove-Item $archivePath -Force -ErrorAction SilentlyContinue
    Remove-Item $extractPath -Recurse -Force -ErrorAction SilentlyContinue

    Write-Success "GBLN CLI v$Version installed successfully!"
}

# Check if already installed
function Test-ExistingInstallation {
    $existing = Get-Command gbln -ErrorAction SilentlyContinue

    if ($existing) {
        try {
            $currentVersion = & gbln --version 2>$null | Select-String -Pattern '\d+\.\d+\.\d+' | ForEach-Object { $_.Matches.Value }
            if (-not $currentVersion) { $currentVersion = "unknown" }
        }
        catch {
            $currentVersion = "unknown"
        }

        Write-Warn "GBLN CLI is already installed (version: $currentVersion)"
        $response = Read-Host "Do you want to reinstall? [y/N]"

        if ($response -notmatch '^[Yy]$') {
            Write-Info "Installation cancelled"
            exit 0
        }
    }
}

# Update PATH
function Update-Path {
    $currentPath = [Environment]::GetEnvironmentVariable("Path", "User")

    if ($currentPath -notlike "*$InstallDir*") {
        Write-Warn "$InstallDir is not in your PATH"
        Write-Info "Adding $InstallDir to user PATH..."

        try {
            $newPath = "$currentPath;$InstallDir"
            [Environment]::SetEnvironmentVariable("Path", $newPath, "User")
            $env:Path = "$env:Path;$InstallDir"
            Write-Success "PATH updated successfully"
            Write-Warn "You may need to restart your terminal for PATH changes to take effect"
        }
        catch {
            Write-Warn "Failed to update PATH automatically. Add this to your PATH manually:"
            Write-Host "    $InstallDir" -ForegroundColor Cyan
        }
    }
}

# Verify installation
function Test-Installation {
    Write-Info "Verifying installation..."

    $binaryPath = Join-Path $InstallDir "gbln.exe"

    if (Test-Path $binaryPath) {
        try {
            $installedVersion = & $binaryPath --version 2>$null | Select-String -Pattern '\d+\.\d+\.\d+' | ForEach-Object { $_.Matches.Value }
            Write-Success "Installation verified! (v$installedVersion)"
            Write-Host ""
            Write-Info "Quick start:"
            Write-Host "  gbln --help              # Show all commands" -ForegroundColor Cyan
            Write-Host "  gbln parse file.gbln     # Validate a GBLN file" -ForegroundColor Cyan
            Write-Host "  gbln format file.gbln    # Format a GBLN file" -ForegroundColor Cyan
            Write-Host "  gbln write file.gbln     # Generate optimized I/O format" -ForegroundColor Cyan
            Write-Host ""
        }
        catch {
            Write-Error "Installation verification failed: $_"
        }
    }
    else {
        Write-Error "Installation verification failed: binary not found"
    }
}

# Main
function Main {
    Write-Host ""
    Write-Info "GBLN CLI Installer for Windows"
    Write-Host ""

    # Check for existing installation
    Test-ExistingInstallation

    # Detect platform
    $platform = Get-Platform

    # Get version
    if ($Version -eq "latest") {
        $script:Version = Get-LatestVersion
    }

    # Install
    Install-GBLN -Platform $platform -Version $Version

    # Update PATH
    Update-Path

    # Verify
    Test-Installation

    Write-Success "Done! 🦇"
    Write-Host ""
}

# Run
Main
