[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
Get-Command docker -ErrorAction Stop | Out-Null
$secretDirectory = Join-Path $PSScriptRoot '.secrets'
$secretFile = Join-Path $secretDirectory 'postgres_password'

if (-not (Test-Path -LiteralPath $secretDirectory)) {
    New-Item -ItemType Directory -Path $secretDirectory | Out-Null
}
if (-not (Test-Path -LiteralPath $secretFile)) {
    $password = [Convert]::ToHexString([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
    [System.IO.File]::WriteAllText($secretFile, $password, [System.Text.UTF8Encoding]::new($false))
    $password = $null
}
if ([string]::IsNullOrWhiteSpace([System.IO.File]::ReadAllText($secretFile))) {
    throw 'Het bestaande PostgreSQL-secretbestand is leeg. Het wordt niet automatisch vervangen.'
}

$composeFile = Join-Path $PSScriptRoot 'compose.yaml'
& docker compose -f $composeFile up --build --detach --wait --wait-timeout 180
if ($LASTEXITCODE -ne 0) {
    throw 'Compose kon niet starten. Controleer docker compose logs.'
}

# Wacht tot de API haar eigen PostgreSQL-migraties heeft toegepast.
$ready = $false
for ($attempt = 0; $attempt -lt 60; $attempt++) {
    try {
        Invoke-RestMethod 'http://localhost:8086/api/projects' -TimeoutSec 5 | Out-Null
        $ready = $true
        break
    } catch {
        Start-Sleep -Seconds 2
    }
}
if (-not $ready) {
    throw 'De API is nog niet bereikbaar. Controleer docker compose logs api.'
}

Write-Host 'Opdracht 6 is klaar: http://localhost:8086'
Write-Host 'API: http://localhost:5260/api/projects'
