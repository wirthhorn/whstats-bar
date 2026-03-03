#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Build script for WHStats Bar Windows application
.DESCRIPTION
    Compiles the .NET project and generates a self-contained executable
.EXAMPLE
    ./build-app.ps1
.EXAMPLE
    ./build-app.ps1 -Configuration Release
#>

param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'

Write-Host "Building WHStats Bar for Windows..." -ForegroundColor Cyan
Write-Host "Configuration: $Configuration" -ForegroundColor Cyan

$projectPath = Join-Path $PSScriptRoot 'WHStatsBar.csproj'
$outputDir = Join-Path $PSScriptRoot 'bin' $Configuration

if (-not (Test-Path $projectPath)) {
    Write-Error "Project file not found at $projectPath"
    exit 1
}

# Check if .NET SDK is installed
try {
    $dotnetVersion = dotnet --version
    Write-Host "Using .NET SDK version: $dotnetVersion" -ForegroundColor Green
}
catch {
    Write-Error ".NET SDK not found. Please install .NET 8.0 or later from https://dotnet.microsoft.com/download"
    exit 1
}

# Clean previous builds
Write-Host "`nCleaning previous builds..." -ForegroundColor Cyan
dotnet clean $projectPath --configuration $Configuration --verbosity minimal

# Restore dependencies
Write-Host "`nRestoring dependencies..." -ForegroundColor Cyan
dotnet restore $projectPath

# Build the project
Write-Host "`nBuilding project..." -ForegroundColor Cyan
$buildArgs = @(
    'build',
    $projectPath,
    '--configuration', $Configuration,
    '--no-restore',
    '--verbosity', 'minimal'
)
dotnet @buildArgs

if ($LASTEXITCODE -ne 0) {
    Write-Error "Build failed with exit code $LASTEXITCODE"
    exit $LASTEXITCODE
}

# Publish as self-contained executable
Write-Host "`nPublishing as self-contained executable..." -ForegroundColor Cyan
$publishDir = Join-Path $PSScriptRoot 'dist'
if (Test-Path $publishDir) {
    Remove-Item $publishDir -Recurse -Force
}

$publishArgs = @(
    'publish',
    $projectPath,
    '--configuration', $Configuration,
    '--runtime', 'win-x64',
    '--self-contained',
    '--output', $publishDir,
    '--no-build',
    '--verbosity', 'minimal'
)
dotnet @publishArgs

if ($LASTEXITCODE -ne 0) {
    Write-Error "Publish failed with exit code $LASTEXITCODE"
    exit $LASTEXITCODE
}

$exePath = Join-Path $publishDir 'WHStatsBar.exe'
if (Test-Path $exePath) {
    Write-Host "`n✓ Build successful!" -ForegroundColor Green
    Write-Host "Executable: $exePath" -ForegroundColor Green
    Write-Host "`nYou can now run: & '$exePath'" -ForegroundColor Cyan
}
else {
    Write-Error "Executable not found at expected path: $exePath"
    exit 1
}
