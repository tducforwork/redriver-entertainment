#Requires -Version 7.0
[CmdletBinding()]
param(
    [ValidatePattern('^http://localhost:\d+$')][string]$BaseUrl = 'http://localhost:5180'
)

$ErrorActionPreference = 'Stop'
$health = Invoke-WebRequest "$BaseUrl/health/live" -TimeoutSec 20
if ($health.StatusCode -ne 200 -or $health.Content -ne 'Healthy') { throw 'Health check failed.' }
if ($health.Headers['X-Robots-Tag'] -notcontains 'noindex, nofollow') { throw 'Development indexing guard missing.' }
$robots = Invoke-WebRequest "$BaseUrl/robots.txt" -TimeoutSec 20
if ($robots.Content -notmatch 'Disallow: /') { throw 'Development robots policy missing.' }
$root = Invoke-WebRequest "$BaseUrl/?a=1" -MaximumRedirection 0 -SkipHttpErrorCheck -ErrorAction SilentlyContinue -TimeoutSec 20
if ($root.StatusCode -ne 302 -or "$($root.Headers['Location'])" -ne '/vi/?a=1') { throw 'Root redirect to /vi/ failed.' }
$page = Invoke-WebRequest "$BaseUrl/umbraco" -TimeoutSec 20
if ($page.StatusCode -ne 200) { throw 'Backoffice page failed.' }

$secretFile = Join-Path $env:APPDATA 'Microsoft/UserSecrets/redriver-entertainment-development/secrets.json'
$secrets = Get-Content -LiteralPath $secretFile -Raw | ConvertFrom-Json -AsHashtable
$session = [Microsoft.PowerShell.Commands.WebRequestSession]::new()
$body = @{
    username = $secrets['Umbraco:CMS:Unattended:UnattendedUserEmail']
    password = $secrets['Umbraco:CMS:Unattended:UnattendedUserPassword']
} | ConvertTo-Json
try {
    $login = Invoke-WebRequest "$BaseUrl/umbraco/management/api/v1/security/back-office/login" -Method Post -Body $body -ContentType application/json -WebSession $session -SkipHttpErrorCheck -TimeoutSec 20
    if ($login.StatusCode -ne 200 -or -not ($session.Cookies.GetAllCookies() | Where-Object Name -EQ 'RRENT_UCONTEXT')) {
        throw "Backoffice authentication failed (HTTP $($login.StatusCode))."
    }
}
finally {
    $body = $null
    $secrets = $null
}
Write-Host 'PASS: health 200, noindex/robots, Backoffice 200 and authenticated login cookie. Credentials not printed.'
