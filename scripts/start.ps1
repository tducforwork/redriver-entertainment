[CmdletBinding()]
param([ValidateRange(1024, 65535)][int]$Port = 5180)

$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Initialize-Environment.ps1"
$env:ASPNETCORE_ENVIRONMENT = 'Development'
Push-Location (Split-Path $PSScriptRoot)
try {
    & dotnet run --project src/RedRiver.Entertainment.Web --configuration Release --no-build --no-launch-profile --urls "http://localhost:$Port"
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
finally { Pop-Location }
