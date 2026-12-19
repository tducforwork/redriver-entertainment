#Requires -Version 7.0
<#
.SYNOPSIS
Chạy website ở chế độ Development kèm HTTPS để đăng nhập Backoffice (/umbraco).
Dừng website đang chạy ở cổng 5180 trước. Mật khẩu được chép vào clipboard, không in ra màn hình.
#>
[CmdletBinding()]
param([ValidateRange(1024, 65535)][int]$HttpsPort = 44397, [ValidateRange(1024, 65535)][int]$Port = 5180)

$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Initialize-Environment.ps1"
$env:ASPNETCORE_ENVIRONMENT = 'Development'
Push-Location (Split-Path $PSScriptRoot)
try {
    & dotnet dev-certs https --check --quiet
    if ($LASTEXITCODE -ne 0) {
        Write-Host 'Chưa có chứng chỉ HTTPS dev; đang tạo và tin cậy (Windows sẽ hỏi xác nhận).'
        & dotnet dev-certs https --trust
    }

    $secretFile = Join-Path $env:APPDATA 'Microsoft/UserSecrets/redriver-entertainment-development/secrets.json'
    if (Test-Path -LiteralPath $secretFile) {
        $secrets = Get-Content -LiteralPath $secretFile -Raw | ConvertFrom-Json -AsHashtable
        Set-Clipboard -Value $secrets['Umbraco:CMS:Unattended:UnattendedUserPassword']
        Write-Host "Backoffice: https://localhost:$HttpsPort/umbraco"
        Write-Host "Email: $($secrets['Umbraco:CMS:Unattended:UnattendedUserEmail'])"
        Write-Host 'Mật khẩu đã chép vào clipboard: dán (Ctrl+V) vào ô mật khẩu.'
    }

    & dotnet run --project src/RedRiver.Entertainment.Web --configuration Release --no-build --no-launch-profile `
        --urls "https://localhost:$HttpsPort;http://localhost:$Port"
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
finally { Pop-Location }
