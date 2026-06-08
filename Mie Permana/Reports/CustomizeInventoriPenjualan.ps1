Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$scriptRoot = Split-Path -Parent $PSCommandPath
Write-Host "Delegating report customization to GenerateCrystalDesigns.ps1..." -ForegroundColor Cyan

& (Join-Path $scriptRoot "GenerateCrystalDesigns.ps1")
