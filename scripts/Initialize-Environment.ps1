$ErrorActionPreference = 'Stop'

$userDotnet = Join-Path $env:LOCALAPPDATA 'Microsoft/dotnet'
if (Test-Path (Join-Path $userDotnet 'sdk/10.0.404')) {
    $env:DOTNET_ROOT = $userDotnet
    $env:PATH = "$userDotnet;$env:PATH"
}

if (-not (Get-Command npm -ErrorAction SilentlyContinue)) {
    $npmDirectory = Join-Path $env:LOCALAPPDATA 'RedRiver/npm/11.21.3'
    if (Test-Path (Join-Path $npmDirectory 'npm.cmd')) {
        $env:PATH = "$npmDirectory;$env:PATH"
    }
}

if (-not (Get-Command pwsh -ErrorAction SilentlyContinue)) {
    $env:PATH = "$(Split-Path (Get-Process -Id $PID).Path);$env:PATH"
}
