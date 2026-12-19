#Requires -Version 7.0
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$userDotnet = Join-Path $env:LOCALAPPDATA 'Microsoft/dotnet'
if (-not (Test-Path (Join-Path $userDotnet 'sdk/10.0.404'))) {
    $installer = Join-Path ([IO.Path]::GetTempPath()) 'redriver-dotnet-install.ps1'
    Invoke-WebRequest 'https://dot.net/v1/dotnet-install.ps1' -OutFile $installer
    & $installer -Version 10.0.404 -InstallDir $userDotnet -NoPath
    if ($LASTEXITCODE -ne 0) { throw 'SDK installation failed.' }
}

if (-not (Get-Command node -ErrorAction SilentlyContinue)) {
    throw 'Install Node.js 24 LTS from nodejs.org, then reopen PowerShell.'
}
if (-not (Get-Command npm -ErrorAction SilentlyContinue)) {
    $npmDirectory = Join-Path $env:LOCALAPPDATA 'RedRiver/npm/11.21.3'
    if (-not (Test-Path (Join-Path $npmDirectory 'npm.cmd'))) {
        New-Item -ItemType Directory -Force $npmDirectory | Out-Null
        $archive = Join-Path ([IO.Path]::GetTempPath()) 'redriver-npm.tgz'
        Invoke-WebRequest 'https://registry.npmjs.org/npm/-/npm-11.21.3.tgz' -OutFile $archive
        & tar -xzf $archive -C $npmDirectory
        if ($LASTEXITCODE -ne 0) { throw 'npm extraction failed.' }
        [IO.File]::WriteAllText((Join-Path $npmDirectory 'npm.cmd'), '@node "%~dp0package\bin\npm-cli.js" %*')
    }
}
. "$PSScriptRoot/Initialize-Environment.ps1"
if (-not (Get-Module -ListAvailable PSScriptAnalyzer | Where-Object Version -EQ '1.25.0')) {
    Install-Module PSScriptAnalyzer -RequiredVersion 1.25.0 -Scope CurrentUser -Repository PSGallery -Force -AllowClobber
}

Push-Location $root
try {
    & npm ci --ignore-scripts
    if ($LASTEXITCODE -ne 0) { throw 'npm ci failed.' }
    & dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'Tool restore failed.' }
    & dotnet restore RedRiver.Entertainment.sln --locked-mode
    if ($LASTEXITCODE -ne 0) { throw 'Restore failed.' }
}
finally { Pop-Location }
