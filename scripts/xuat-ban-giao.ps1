#Requires -Version 7.0
<#
.SYNOPSIS
Tạo bộ bàn giao Red River Entertainment trên máy dev: code, database, ảnh, tài khoản admin và script cài đặt cho máy chủ.

.DESCRIPTION
Chỉ dùng khi máy dev là bản gốc của nội dung (xem docs/van-hanh/deploy.md).
Chép có chọn lọc từ redriverco (scripts/xuat-ban-giao.ps1, commit 9a80ed4): lọc thêm đơn vé, hàng đợi thư, phiên đăng
nhập, tài khoản thử.
Các bước:
  1. ./build.ps1 đầy đủ (kiểm tra + test + publish) trừ khi có -SkipBuild.
  2. code.zip: bản publish, bỏ web.config, wwwroot/media, umbraco/Data, umbraco/Logs.
  3. media.zip: toàn bộ src/RedRiver.Entertainment.Web/wwwroot/media.
  4. database.dacpac: sao database dev (backup COPY_ONLY) sang database tạm, xóa dữ liệu khách, cấu hình SMTP và
     tài khoản thử, đặt compatibility level 160 (SQL Server 2022), xuất DACPAC kèm dữ liệu rồi xóa database tạm.
  5. TAI-KHOAN.txt, cai-ban-giao.ps1, web.config.mau, GHI-CHU-PHAT-HANH.md, thư mục sqlpackage (cần .NET 10 runtime), manifest.json.
Database dev không bị sửa.

.EXAMPLE
./scripts/xuat-ban-giao.ps1
./scripts/xuat-ban-giao.ps1 -SkipBuild -Output D:\ban-giao
#>
[CmdletBinding()]
param(
    [string]$Output,
    [switch]$SkipBuild,
    [string]$SqlPackage
)

$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Initialize-Environment.ps1"
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
$root = Split-Path $PSScriptRoot
$stamp = Get-Date -Format 'yyyyMMdd-HHmm'
if (-not $Output) { $Output = Join-Path $root "artifacts/ban-giao/RedRiverEnt-$stamp" }

function Write-Step([string]$Text) { Write-Host "`n== $Text" -ForegroundColor Cyan }

# Trả về thư mục SqlPackage chạy được độc lập (có sqlpackage.exe và sqlpackage.dll cho .NET 10) để chép vào bộ bàn
# giao. Bản cài kiểu dotnet tool chỉ có file mồi sqlpackage.exe; thư viện thật nằm trong .store/.../tools/net10.0/any.
function Find-SqlPackage {
    $candidates = @()
    if ($SqlPackage) { $candidates += $SqlPackage }
    $candidates += Join-Path $root 'artifacts/deploy/sqlpackage'
    $command = Get-Command sqlpackage -ErrorAction SilentlyContinue
    if ($command) { $candidates += Split-Path $command.Source }
    $candidates += Join-Path $HOME '.dotnet/tools'
    foreach ($candidate in $candidates) {
        if (-not (Test-Path -LiteralPath $candidate)) { continue }
        $directory = (Get-Item -LiteralPath $candidate).PSIsContainer ? $candidate : (Split-Path $candidate)
        if (Test-Path -LiteralPath (Join-Path $directory 'sqlpackage.dll')) { return $directory }
        $store = Join-Path $directory '.store/microsoft.sqlpackage'
        if (Test-Path -LiteralPath $store) {
            $dll = Get-ChildItem -LiteralPath $store -Recurse -Filter sqlpackage.dll |
                Where-Object { $_.DirectoryName -match 'tools[\\/]net10\.0[\\/]any$' } |
                Sort-Object FullName -Descending | Select-Object -First 1
            if ($dll) { return $dll.DirectoryName }
        }
    }
    throw 'Không tìm thấy SqlPackage. Cài: dotnet tool install microsoft.sqlpackage --tool-path artifacts/deploy/sqlpackage'
}

# go-sqlcmd và một số bản SqlClient không phân giải được "(localdb)\...": đổi sang named pipe của instance.
function Resolve-LocalDb([string]$DataSource) {
    if ($DataSource -notmatch '^\(localdb\)\\(?<name>.+)$') { return $DataSource }
    $name = $Matches.name
    $exe = (Get-Command SqlLocalDB.exe -ErrorAction SilentlyContinue).Source
    if (-not $exe) {
        $exe = Get-ChildItem "$env:ProgramFiles/Microsoft SQL Server/*/Tools/Binn/SqlLocalDB.exe" -ErrorAction SilentlyContinue |
            Sort-Object FullName -Descending | Select-Object -First 1 -ExpandProperty FullName
    }
    if (-not $exe) { throw 'Không tìm thấy SqlLocalDB.exe.' }
    & $exe start $name 2>&1 | Out-Null
    $pipe = (& $exe info $name | Select-String 'np:\\\\.*').Matches.Value
    if (-not $pipe) {
        # SqlLocalDB đôi khi báo "Stopped" dù sqlservr của instance vẫn chạy: lấy pipe từ error.log của instance.
        $log = Join-Path $env:LOCALAPPDATA "Microsoft/Microsoft SQL Server Local DB/Instances/$name/error.log"
        $running = Get-Process sqlservr -ErrorAction SilentlyContinue | Where-Object { $_.Path -like '*LocalDB*' }
        if ($running -and (Test-Path -LiteralPath $log)) {
            $found = (Select-String -LiteralPath $log -Pattern '\\\\\.\\pipe\\LOCALDB#[^\\]+\\tsql\\query' | Select-Object -Last 1)
            if ($found) { $pipe = "np:$($found.Matches.Value)" }
        }
    }
    if (-not $pipe) { throw "Không lấy được named pipe của LocalDB '$name'." }
    return $pipe.Trim()
}

function Invoke-Sql([string]$ConnectionString, [string]$Sql) {
    $connection = [System.Data.SqlClient.SqlConnection]::new($ConnectionString)
    try {
        $connection.Open()
        $command = $connection.CreateCommand()
        $command.CommandTimeout = 600
        $command.CommandText = $Sql
        $table = [System.Data.DataTable]::new()
        $table.Load($command.ExecuteReader())
        return , $table
    }
    finally { $connection.Dispose() }
}

function New-Zip([string]$Source, [string]$Target, [string[]]$Exclude = @()) {
    $base = (Resolve-Path -LiteralPath $Source).Path.TrimEnd('\', '/')
    $zip = [System.IO.Compression.ZipFile]::Open($Target, 'Create')
    try {
        foreach ($file in Get-ChildItem -LiteralPath $base -Recurse -File) {
            $relative = $file.FullName.Substring($base.Length + 1).Replace('\', '/')
            if ($Exclude | Where-Object { $relative -eq $_ -or $relative.StartsWith("$_/", 'OrdinalIgnoreCase') }) { continue }
            [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $file.FullName, $relative, 'Optimal')
        }
    }
    finally { $zip.Dispose() }
}

$secretFile = Join-Path $env:APPDATA 'Microsoft/UserSecrets/redriver-entertainment-development/secrets.json'
if (-not (Test-Path -LiteralPath $secretFile)) { throw "Không thấy user secrets dev: $secretFile" }
$secrets = Get-Content -LiteralPath $secretFile -Raw | ConvertFrom-Json -AsHashtable
$sqlPackageDir = Find-SqlPackage
$sqlPackageExe = Join-Path $sqlPackageDir 'sqlpackage.exe'
if (Test-Path -LiteralPath $Output) { throw "Thư mục đích đã tồn tại: $Output" }

Push-Location $root
try {
    $commit = (git rev-parse --short HEAD).Trim()
    $dirty = [bool](git status --porcelain)
    if ($dirty) { Write-Warning 'Có thay đổi chưa commit: bộ bàn giao lấy theo mã đang có trên máy, không đúng hẳn commit.' }

    if (-not $SkipBuild) {
        Write-Step 'Build, kiểm tra và publish (./build.ps1)'
        & ./build.ps1
        if ($LASTEXITCODE -ne 0) { throw 'build.ps1 lỗi; dừng.' }
    }
    $publish = Join-Path $root 'artifacts/publish'
    if (-not (Test-Path -LiteralPath (Join-Path $publish 'RedRiver.Entertainment.Web.dll'))) { throw 'Chưa có artifacts/publish; bỏ -SkipBuild.' }

    New-Item -ItemType Directory -Force $Output | Out-Null
    Write-Step 'Nén code (code.zip)'
    New-Zip $publish (Join-Path $Output 'code.zip') @('web.config', 'wwwroot/media', 'umbraco/Data', 'umbraco/Logs')
    Copy-Item -LiteralPath (Join-Path $publish 'web.config') (Join-Path $Output 'web.config.mau')

    Write-Step 'Nén ảnh (media.zip)'
    $media = Join-Path $root 'src/RedRiver.Entertainment.Web/wwwroot/media'
    if (-not (Test-Path -LiteralPath $media)) { throw "Không thấy thư mục ảnh: $media" }
    New-Zip $media (Join-Path $Output 'media.zip')

    Write-Step 'Xuất database (database.dacpac)'
    $builder = [System.Data.SqlClient.SqlConnectionStringBuilder]::new($secrets['ConnectionStrings:umbracoDbDSN'])
    $sourceDb = $builder['Initial Catalog']
    $builder['Data Source'] = Resolve-LocalDb $builder['Data Source']
    $builder['Initial Catalog'] = 'master'
    $master = $builder.ConnectionString
    $tempDb = "RedRiverEntBanGiao_$($stamp.Replace('-', '_'))"
    $bak = Join-Path ([IO.Path]::GetTempPath()) "$tempDb.bak"
    try {
        Invoke-Sql $master "BACKUP DATABASE [$sourceDb] TO DISK = N'$bak' WITH COPY_ONLY, INIT" | Out-Null
        $dataDir = (Invoke-Sql $master "SELECT CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS nvarchar(4000)) AS p").Rows[0].p
        $moves = (Invoke-Sql $master "RESTORE FILELISTONLY FROM DISK = N'$bak'").Rows | ForEach-Object {
            $extension = if ($_.Type -eq 'L') { '_log.ldf' } else { '.mdf' }
            "MOVE N'$($_.LogicalName)' TO N'$(Join-Path $dataDir "$tempDb$extension")'"
        }
        Invoke-Sql $master "RESTORE DATABASE [$tempDb] FROM DISK = N'$bak' WITH $($moves -join ', ')" | Out-Null
        $builder['Initial Catalog'] = $tempDb
        $temp = $builder.ConnectionString
        # Không mang dữ liệu khách, cấu hình SMTP (mật khẩu mã hóa bằng khóa riêng của máy dev, máy chủ không đọc được) và
        # phiên đăng nhập. Tài khoản ngoài tài khoản quản trị của máy dev bị khóa và đổi email, chỉ giữ để tham chiếu.
        $admin = $secrets['Umbraco:CMS:Unattended:UnattendedUserEmail'].Replace("'", "''")
        Invoke-Sql $temp @"
DELETE FROM ticketing.BookingEvents;
DELETE FROM ticketing.BookingItems;
DELETE FROM ticketing.Bookings;
DELETE FROM dbo.rrConsultRequest;
DELETE FROM dbo.rrEmailOutbox;
DELETE FROM dbo.rrMailSettings;
DELETE FROM dbo.umbracoOpenIddictTokens;
DELETE FROM dbo.umbracoOpenIddictAuthorizations;
DELETE FROM dbo.umbracoUserLogin;
IF NOT EXISTS (SELECT 1 FROM dbo.umbracoUser WHERE userEmail = N'$admin' AND userDisabled = 0)
    THROW 50000, N'Không thấy tài khoản quản trị của máy dev trong database.', 1;
UPDATE dbo.umbracoUser
SET userDisabled = 1, userPassword = N'', userEmail = CONCAT(N'da-khoa-', id, N'@example.invalid'),
    userLogin = CONCAT(N'da-khoa-', id, N'@example.invalid')
WHERE userEmail <> N'$admin';
"@ | Out-Null
        Invoke-Sql $master "ALTER DATABASE [$tempDb] SET COMPATIBILITY_LEVEL = 160" | Out-Null
        $counts = (Invoke-Sql $temp @'
SELECT (SELECT COUNT(*) FROM umbracoNode) AS nodes,
       (SELECT COUNT(*) FROM umbracoUser) AS users,
       (SELECT COUNT(*) FROM umbracoNode WHERE nodeObjectType = 'B796F64C-1F99-4FFB-B886-4BF4BC011A9C') AS media
'@).Rows[0]
        & $sqlPackageExe /Action:Extract "/SourceConnectionString:$temp" "/TargetFile:$(Join-Path $Output 'database.dacpac')" `
            /p:ExtractAllTableData=True /p:VerifyExtraction=False /Quiet:True
        if ($LASTEXITCODE -ne 0) { throw 'SqlPackage Extract lỗi.' }
    }
    finally {
        Invoke-Sql $master "IF DB_ID(N'$tempDb') IS NOT NULL BEGIN ALTER DATABASE [$tempDb] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$tempDb]; END" | Out-Null
        Remove-Item -LiteralPath $bak -Force -ErrorAction SilentlyContinue
    }

    Write-Step 'Tài khoản, script cài đặt, ghi chú'
    @"
TÀI KHOẢN QUẢN TRỊ WEBSITE RED RIVER ENTERTAINMENT (Backoffice: <địa chỉ website>/umbraco)

Email:    $($secrets['Umbraco:CMS:Unattended:UnattendedUserEmail'])
Mật khẩu: $($secrets['Umbraco:CMS:Unattended:UnattendedUserPassword'])

Đây là tài khoản admin của máy dev, đi kèm database trong bộ bàn giao này.
Nếu đã đổi mật khẩu trong Backoffice của máy dev thì mật khẩu đúng là mật khẩu đã đổi.
Sau khi website chạy trên máy chủ: đăng nhập, đổi mật khẩu ngay, rồi XÓA file này.
File này không được đưa vào Git.
"@ | Set-Content -LiteralPath (Join-Path $Output 'TAI-KHOAN.txt') -Encoding utf8

    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'cai-ban-giao.ps1') $Output
    Copy-Item -LiteralPath (Join-Path $root 'docs/van-hanh/ghi-chu-phat-hanh.md') (Join-Path $Output 'GHI-CHU-PHAT-HANH.md')
    Copy-Item -LiteralPath $sqlPackageDir (Join-Path $Output 'sqlpackage') -Recurse

    $files = [ordered]@{}
    foreach ($name in 'code.zip', 'media.zip', 'database.dacpac') {
        $files[$name] = (Get-FileHash -LiteralPath (Join-Path $Output $name) -Algorithm SHA256).Hash
    }
    [ordered]@{
        commit = $commit
        uncommittedChanges = $dirty
        createdAt = (Get-Date).ToString('yyyy-MM-ddTHH:mm:sszzz')
        database = [ordered]@{ nodes = $counts.nodes; media = $counts.media; users = $counts.users }
        sha256 = $files
    } | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $Output 'manifest.json') -Encoding utf8

    Write-Step 'Xong'
    Get-ChildItem -LiteralPath $Output | ForEach-Object { '{0,-24} {1,10:N1} MB' -f $_.Name, ($_.Length / 1MB) }
    Write-Host "`nBộ bàn giao: $Output"
    Write-Host 'Chép cả thư mục lên máy chủ rồi làm theo docs/van-hanh/deploy.md (mục 2).'
}
finally { Pop-Location }
