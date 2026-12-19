[CmdletBinding()]
param([switch]$Check)

$ErrorActionPreference = 'Stop'
Import-Module PSScriptAnalyzer -RequiredVersion 1.25.0
$root = Split-Path $PSScriptRoot
$settings = @{
    IncludeRules = @('PSUseConsistentIndentation', 'PSUseConsistentWhitespace', 'PSPlaceOpenBrace', 'PSPlaceCloseBrace')
    Rules = @{
        PSUseConsistentIndentation = @{ Enable = $true; Kind = 'space'; IndentationSize = 4 }
        PSUseConsistentWhitespace = @{ Enable = $true; CheckOpenBrace = $true; CheckInnerBrace = $true; CheckOperator = $true; CheckSeparator = $true }
        PSPlaceOpenBrace = @{ Enable = $true; OnSameLine = $true; NewLineAfter = $true }
        PSPlaceCloseBrace = @{ Enable = $true; NewLineAfter = $true }
    }
}
$failed = $false
Get-ChildItem -LiteralPath $root -Recurse -File -Include *.ps1, *.psm1 |
    Where-Object { $_.FullName -notmatch '[\\/](node_modules|bin|obj|artifacts|\.tools|\.git)[\\/]' } |
    ForEach-Object {
        $source = [IO.File]::ReadAllText($_.FullName)
        $formatted = (Invoke-Formatter -ScriptDefinition $source -Settings $settings).Replace("`r`n", "`n").TrimEnd() + "`n"
        if ($source -cne $formatted) {
            if ($Check) {
                Write-Host "PowerShell format required: $($_.FullName)"
                $failed = $true
            }
            else {
                [IO.File]::WriteAllText($_.FullName, $formatted, [Text.UTF8Encoding]::new($false))
            }
        }
    }
if ($failed) { exit 1 }
