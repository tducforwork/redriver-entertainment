[CmdletBinding()]
param([switch]$Check)

$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Initialize-Environment.ps1"
Push-Location (Split-Path $PSScriptRoot)
try {
    $arguments = @('format', 'RedRiver.Entertainment.sln', '--no-restore', '--severity', 'warn')
    if ($Check) { $arguments += '--verify-no-changes' }
    & dotnet @arguments
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    $razorArguments = @('scripts/format-razor.mjs')
    if ($Check) { $razorArguments += '--check' }
    & node @razorArguments
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    $mode = if ($Check) { '--check' } else { '--write' }
    & node node_modules/prettier/bin/prettier.cjs $mode .
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    $sqlArguments = @('scripts/format-sql.mjs')
    if ($Check) { $sqlArguments += '--check' }
    & node @sqlArguments
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    & "$PSScriptRoot/format-powershell.ps1" -Check:$Check
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
finally { Pop-Location }
