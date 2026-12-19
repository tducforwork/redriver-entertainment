#Requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Instance = '(localdb)\MSSQLLocalDB',
    [ValidatePattern('^RedRiverEnt[A-Za-z0-9_]*$')][string]$Database = 'RedRiverEntDev',
    [switch]$CreateAdmin
)

$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Initialize-Environment.ps1"
$root = Split-Path $PSScriptRoot
$server = $Instance
if ($Instance -like '(localdb)*') {
    $localDb = Get-Command SqlLocalDB -ErrorAction SilentlyContinue
    if (-not $localDb) {
        $localDb = Get-ChildItem 'C:/Program Files/Microsoft SQL Server' -Filter SqlLocalDB.exe -Recurse -ErrorAction SilentlyContinue |
            Select-Object -First 1 -ExpandProperty FullName
    }
    if (-not $localDb) { throw 'Install SQL Server LocalDB before initializing the development database.' }
    $name = $Instance -replace '^\(localdb\)\\', ''
    & $localDb start $name
    if ($LASTEXITCODE -ne 0) { throw 'LocalDB could not start.' }
    # go-sqlcmd không hiểu tên (localdb): kết nối qua named pipe để tạo database, chuỗi kết nối vẫn dùng $Instance.
    $pipeLine = & $localDb info $name | Select-String 'Instance pipe name'
    if ($pipeLine) {
        $pipe = ($pipeLine.ToString() -split ':\s+', 2)[1].Trim()
        if ($pipe) { $server = $pipe }
    }
}
$query = "IF DB_ID(N'$Database') IS NULL CREATE DATABASE [$Database] COLLATE SQL_Latin1_General_CP1_CI_AS;"
& sqlcmd -S $server -E -C -b -Q $query
if ($LASTEXITCODE -ne 0) { throw 'Database initialization failed.' }

$values = @{
    'ConnectionStrings:umbracoDbDSN' = "Server=$Instance;Database=$Database;Integrated Security=true;TrustServerCertificate=true"
    'ConnectionStrings:umbracoDbDSN_ProviderName' = 'Microsoft.Data.SqlClient'
}
# Giữ nguyên khóa và mật khẩu đã có khi chạy lại.
$secretFile = Join-Path $env:APPDATA 'Microsoft/UserSecrets/redriver-entertainment-development/secrets.json'
$existing = if (Test-Path $secretFile) { Get-Content $secretFile -Raw | ConvertFrom-Json -AsHashtable } else { @{} }
# Đặt sẵn khóa ký ảnh để lần chạy đầu Umbraco không tự ghi vào appsettings.json.
$values['Umbraco:CMS:Imaging:HMACSecretKey'] = if ($existing['Umbraco:CMS:Imaging:HMACSecretKey']) {
    $existing['Umbraco:CMS:Imaging:HMACSecretKey']
}
else { [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(64)) }
if ($CreateAdmin) {
    $values['Umbraco:CMS:Unattended:InstallUnattended'] = 'true'
    $values['Umbraco:CMS:Unattended:UnattendedUserName'] = 'Red River Entertainment Development'
    $values['Umbraco:CMS:Unattended:UnattendedUserEmail'] = 'developer@redriver-entertainment.local'
    $values['Umbraco:CMS:Unattended:UnattendedUserPassword'] = if ($existing['Umbraco:CMS:Unattended:UnattendedUserPassword']) {
        $existing['Umbraco:CMS:Unattended:UnattendedUserPassword']
    }
    else { 'Rr!9' + [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(24)) }
    $values['Umbraco:CMS:Unattended:UnattendedTelemetryLevel'] = 'Minimal'
}
$values | ConvertTo-Json | & dotnet user-secrets set --project (Join-Path $root 'src/RedRiver.Entertainment.Web') | Out-Null
if ($LASTEXITCODE -ne 0) { throw 'User secrets configuration failed.' }
Write-Host "Development database configured: $Database. Secrets stored outside the repository; no values printed."
