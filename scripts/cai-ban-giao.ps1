#Requires -Version 7.0
<#
.SYNOPSIS
Cài bộ bàn giao Red River Entertainment lên máy chủ: GHI ĐÈ code, database và ảnh. Có sao lưu trước và chế độ khôi phục.

.DESCRIPTION
Chạy trên máy chủ, trong thư mục bộ bàn giao do scripts/xuat-ban-giao.ps1 tạo (cùng chỗ với code.zip, media.zip,
database.dacpac, thư mục sqlpackage, manifest.json). Chỉ dùng ở giai đoạn trước go-live: database và ảnh trên máy chủ bị
thay toàn bộ bằng bản trong bộ bàn giao (xem docs/van-hanh/deploy.md).
Chép có chọn lọc từ redriverco (scripts/cai-ban-giao.ps1, commit 9a80ed4): tự tạo web.config, từ chối ghi đè website hoặc
database của dự án khác.

Thứ tự khi cài:
  1. Kiểm tra bộ bàn giao (SHA-256), kết nối SQL, thư mục và database không thuộc website khác. Lần đầu: tạo web.config.
  2. Sao lưu: database hiện tại ra .bacpac, thư mục website ra .zip (trong -BackupRoot).
  3. Bật trang bảo trì (app_offline.htm).
  4. Xóa toàn bộ đối tượng trong database đích rồi nạp database.dacpac (chỉ cần quyền db_owner).
  5. Chép code (giữ web.config, wwwroot/media, umbraco/Data, umbraco/Logs), thay thư mục ảnh, xóa cache umbraco/Data/TEMP.
  6. Tắt trang bảo trì, kiểm tra /vi/, /en/, /umbraco nếu có -Url.
Lỗi giữa chừng: trang bảo trì được giữ lại; chạy lại với -KhoiPhuc <thư mục sao lưu> để quay về bản cũ.

.EXAMPLE
# Xem trước, không thay đổi gì:
./cai-ban-giao.ps1 -SitePath D:\Source\RedRiverEnt -SqlServer '<máy>,<cổng>' -Database <tên> -SqlUser <login> -Url https://<địa chỉ> -ChayThu
# Cài thật:
./cai-ban-giao.ps1 -SitePath D:\Source\RedRiverEnt -SqlServer '<máy>,<cổng>' -Database <tên> -SqlUser <login> -Url https://<địa chỉ>
# Quay về bản trước:
./cai-ban-giao.ps1 -SitePath D:\Source\RedRiverEnt -SqlServer '<máy>,<cổng>' -Database <tên> -SqlUser <login> -KhoiPhuc D:\Source\RedRiverEnt-sao-luu\<ngày-giờ>
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$SitePath,
    [Parameter(Mandatory)][string]$SqlServer,
    [Parameter(Mandatory)][string]$Database,
    # Bỏ trống để dùng Windows Authentication (Integrated Security).
    [string]$SqlUser,
    [string]$BanGiao = $PSScriptRoot,
    [string]$BackupRoot,
    # Địa chỉ website. Bắt buộc ở lần cài đầu (ghi vào web.config); các lần sau dùng để kiểm tra sau khi cài.
    [string]$Url,
    # Chỉ dùng khi tạo web.config lần đầu. Staging: bản chạy thử, công cụ tìm kiếm không lập chỉ mục.
    [ValidateSet('Staging', 'Production')][string]$MoiTruong = 'Staging',
    [string]$KhoiPhuc,
    [switch]$ChayThu,
    [switch]$KhongSaoLuu,
    # Bỏ bước gõ tên database để xác nhận (dùng khi chạy tự động có giám sát).
    [switch]$Force
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
$SitePath = [IO.Path]::GetFullPath($SitePath)
$BanGiao = [IO.Path]::GetFullPath($BanGiao)
if (-not $BackupRoot) { $BackupRoot = "$SitePath-sao-luu" }
$stamp = Get-Date -Format 'yyyyMMdd-HHmm'
$keep = @('wwwroot\media', 'umbraco\Data', 'umbraco\Logs', 'logs')

function Write-Step([string]$Text) { Write-Host "`n== $Text" -ForegroundColor Cyan }

function Invoke-Sql([string]$Sql) {
    $connection = [System.Data.SqlClient.SqlConnection]::new($script:connectionString)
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

function Invoke-SqlPackage([string[]]$Arguments) {
    & $script:sqlPackage @Arguments | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "SqlPackage lỗi (mã $LASTEXITCODE)." }
}

function Invoke-Robocopy([string]$Source, [string]$Target, [string[]]$ExcludeFiles = @(), [string[]]$ExcludeDirs = @()) {
    # /MIR xóa nguyên thư mục chỉ có ở đích mà không xét /XD của thư mục con (gói code không có thư mục umbraco thì
    # umbraco\Data, umbraco\Logs bị xóa theo). Tạo sẵn thư mục rỗng tương ứng ở nguồn để robocopy đi vào và bỏ qua.
    foreach ($directory in $ExcludeDirs) {
        if ($directory.StartsWith($Target.TrimEnd('\') + '\', 'OrdinalIgnoreCase')) {
            $sourceDirectory = Join-Path $Source $directory.Substring($Target.TrimEnd('\').Length + 1)
            New-Item -ItemType Directory -Force $sourceDirectory | Out-Null
            # Loại cả phía nguồn: chỉ loại phía đích thì robocopy vẫn đi vào thư mục rỗng ở nguồn và xóa nội dung ở đích.
            $ExcludeDirs += $sourceDirectory
        }
    }
    $arguments = @($Source, $Target, '/MIR', '/R:5', '/W:3', '/NFL', '/NDL', '/NJH', '/NP')
    if ($ExcludeFiles) { $arguments += @('/XF') + $ExcludeFiles }
    if ($ExcludeDirs) { $arguments += @('/XD') + $ExcludeDirs }
    & robocopy @arguments | Out-Host
    if ($LASTEXITCODE -ge 8) { throw "Robocopy lỗi (mã $LASTEXITCODE) khi chép $Source -> $Target." }
    $global:LASTEXITCODE = 0
}

function Expand-ToTemp([string]$Zip) {
    $target = Join-Path ([IO.Path]::GetTempPath()) "redriver-ent-$([guid]::NewGuid().ToString('n'))"
    [System.IO.Compression.ZipFile]::ExtractToDirectory($Zip, $target)
    return $target
}

# Bỏ log và cache đang bị website khóa; các thư mục này tự tạo lại.
function New-Zip([string]$Source, [string]$Target, [string[]]$Exclude = @('umbraco/Logs', 'umbraco/Data/TEMP', 'logs')) {
    $zip = [System.IO.Compression.ZipFile]::Open($Target, 'Create')
    try {
        foreach ($file in Get-ChildItem -LiteralPath $Source -Recurse -File -Force) {
            $relative = $file.FullName.Substring($Source.TrimEnd('\').Length + 1).Replace('\', '/')
            if ($Exclude | Where-Object { $relative.StartsWith("$_/", 'OrdinalIgnoreCase') }) { continue }
            if ($relative -eq 'app_offline.htm') { continue }
            [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $file.FullName, $relative, 'Optimal')
        }
    }
    finally { $zip.Dispose() }
}

# Xóa mọi đối tượng người dùng trong database (giữ database, user, quyền) để nạp bản mới.
function Clear-Database {
    Invoke-Sql @'
DECLARE @sql nvarchar(max);
WHILE 1 = 1
BEGIN
    SET @sql = N'';
    SELECT @sql += N'ALTER TABLE ' + QUOTENAME(SCHEMA_NAME(t.schema_id)) + N'.' + QUOTENAME(t.name)
        + N' DROP CONSTRAINT ' + QUOTENAME(f.name) + N';'
    FROM sys.foreign_keys f JOIN sys.tables t ON t.object_id = f.parent_object_id;
    SELECT @sql += N'DROP ' + CASE o.type WHEN 'V' THEN N'VIEW' WHEN 'P' THEN N'PROCEDURE' WHEN 'U' THEN N'TABLE'
        WHEN 'SO' THEN N'SEQUENCE' WHEN 'SN' THEN N'SYNONYM' ELSE N'FUNCTION' END
        + N' ' + QUOTENAME(SCHEMA_NAME(o.schema_id)) + N'.' + QUOTENAME(o.name) + N';'
    FROM sys.objects o
    WHERE o.is_ms_shipped = 0 AND o.parent_object_id = 0
      AND o.type IN ('V', 'P', 'U', 'SO', 'SN', 'FN', 'IF', 'TF');
    IF @sql = N'' BREAK;
    EXEC sys.sp_executesql @sql;
END
SELECT @sql = N'';
SELECT @sql += N'DROP TYPE ' + QUOTENAME(SCHEMA_NAME(schema_id)) + N'.' + QUOTENAME(name) + N';'
FROM sys.types WHERE is_user_defined = 1;
IF @sql <> N'' EXEC sys.sp_executesql @sql;
IF SCHEMA_ID(N'ticketing') IS NOT NULL EXEC (N'DROP SCHEMA ticketing');
'@ | Out-Null
}

function Set-Offline {
    $html = '<!DOCTYPE html><html lang="vi"><meta charset="utf-8"><title>Red River Entertainment</title>' +
    '<body style="font-family:sans-serif;text-align:center;padding:4rem">' +
    '<h1>Website đang được cập nhật</h1><p>Vui lòng quay lại sau ít phút.</p></body></html>'
    Set-Content -LiteralPath (Join-Path $SitePath 'app_offline.htm') -Value $html -Encoding utf8
    Start-Sleep -Seconds 5
}

function Clear-UmbracoCache {
    $temp = Join-Path $SitePath 'umbraco\Data\TEMP'
    if (Test-Path -LiteralPath $temp) { Remove-Item -LiteralPath $temp -Recurse -Force }
}

function Test-Site {
    if (-not $Url) {
        Write-Host 'Không có -Url: tự mở website và /umbraco để kiểm tra.'
        return
    }
    $base = $Url.TrimEnd('/')
    $deadline = (Get-Date).AddMinutes(3)
    do {
        try { $status = (Invoke-WebRequest "$base/vi/" -SkipHttpErrorCheck -SkipCertificateCheck -TimeoutSec 60).StatusCode }
        catch { $status = 0 }
        if ($status -ne 200) { Start-Sleep -Seconds 5 }
    } while ($status -ne 200 -and (Get-Date) -lt $deadline)
    $failed = $false
    foreach ($path in '/vi/', '/en/', '/umbraco') {
        $code = (Invoke-WebRequest "$base$path" -SkipHttpErrorCheck -SkipCertificateCheck -TimeoutSec 60).StatusCode
        $ok = $code -eq 200
        if (-not $ok) { $failed = $true }
        Write-Host ('{0,-10} {1} {2}' -f $path, $code, ($ok ? 'ĐẠT' : 'LỖI'))
    }
    if ($failed) { throw 'Kiểm tra sau cài đặt có trang lỗi: xem umbraco/Logs trong thư mục website.' }
}

# Cấu hình riêng của máy chủ, tạo một lần; các lần cài và cập nhật sau giữ nguyên file này.
function New-WebConfig {
    $base = $Url.TrimEnd('/')
    [xml]$config = Get-Content -LiteralPath (Join-Path $BanGiao 'web.config.mau') -Raw
    $location = $config.configuration.location
    # Đặt false thì /umbraco báo 404 khi máy chủ có cấu hình riêng (chặn IP) cho đường dẫn đó.
    $location.SetAttribute('inheritInChildApplications', 'true')
    $variables = $config.CreateElement('environmentVariables')
    $values = [ordered]@{
        ASPNETCORE_ENVIRONMENT = $MoiTruong
        ConnectionStrings__umbracoDbDSN = $script:connectionString
        ConnectionStrings__umbracoDbDSN_ProviderName = 'Microsoft.Data.SqlClient'
        Umbraco__CMS__WebRouting__UmbracoApplicationUrl = "$base/"
        Umbraco__CMS__Imaging__HMACSecretKey = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(64))
        Seo__PublicBaseUrl = $base
        Ticketing__PublicBaseUrl = $base
        Ticketing__StaffBaseUrl = $base
        Consult__AcceptSubmissions = 'true'
        Ticketing__AcceptBookings = 'false'
    }
    foreach ($entry in $values.GetEnumerator()) {
        $variable = $config.CreateElement('environmentVariable')
        $variable.SetAttribute('name', $entry.Key)
        $variable.SetAttribute('value', $entry.Value)
        [void]$variables.AppendChild($variable)
    }
    [void]$location.'system.webServer'.aspNetCore.AppendChild($variables)
    $config.Save($webConfig)
}

# ---- Kiểm tra đầu vào -------------------------------------------------------------------------------------------
$script:sqlPackage = Join-Path $BanGiao 'sqlpackage\sqlpackage.exe'
if (-not (Test-Path -LiteralPath $script:sqlPackage)) {
    $command = Get-Command sqlpackage -ErrorAction SilentlyContinue
    if (-not $command) { throw "Không thấy sqlpackage\sqlpackage.exe trong $BanGiao." }
    $script:sqlPackage = $command.Source
}
$sqlPackageVersion = & $script:sqlPackage /version 2>&1
if ($LASTEXITCODE -ne 0) {
    throw 'SqlPackage không chạy được: cần .NET runtime 10.0.15 trở lên. Cài bản mới nhất "ASP.NET Core Hosting Bundle 10", khởi động lại IIS rồi chạy lại.'
}
Write-Host "SqlPackage $($sqlPackageVersion | Select-Object -Last 1)."
$webConfig = Join-Path $SitePath 'web.config'
$firstInstall = -not (Test-Path -LiteralPath $webConfig)
if ($firstInstall -and $KhoiPhuc) { throw "Không thấy $webConfig để khôi phục." }
if ($firstInstall -and $Url -notmatch '^https://[^/]+/?$') { throw 'Lần cài đầu cần -Url dạng https://<tên miền>[:<cổng>].' }

# Máy chủ dùng chung với website khác của tập đoàn: chỉ nhận thư mục trống hoặc thư mục của chính website này.
if ((Test-Path -LiteralPath $SitePath) -and -not (Test-Path -LiteralPath (Join-Path $SitePath 'RedRiver.Entertainment.Web.dll'))) {
    $others = Get-ChildItem -LiteralPath $SitePath -Force | Where-Object Name -NotIn 'web.config', 'app_offline.htm'
    if ($others) { throw "$SitePath đang có dữ liệu không phải của Red River Entertainment. Đã dừng, chưa thay đổi gì." }
}

# LocalDB (chỉ dùng khi diễn tập trên máy dev) không hỗ trợ mã hóa kết nối; SQL Server thật thì luôn mã hóa.
$encrypt = $SqlServer -notmatch '^(np:|\(localdb\))'
if ($SqlUser) {
    $secure = Read-Host "Mật khẩu SQL của login '$SqlUser'" -AsSecureString
    $password = [System.Net.NetworkCredential]::new('', $secure).Password
}
$builder = [System.Data.SqlClient.SqlConnectionStringBuilder]::new()
$builder['Data Source'] = $SqlServer
$builder['Initial Catalog'] = $Database
$builder['Encrypt'] = $encrypt
$builder['TrustServerCertificate'] = $true
if ($SqlUser) {
    $builder['User ID'] = $SqlUser
    $builder['Password'] = $password
}
else { $builder['Integrated Security'] = $true }
$script:connectionString = $builder.ConnectionString
$tableCount = (Invoke-Sql 'SELECT COUNT(*) AS n FROM sys.tables WHERE is_ms_shipped = 0').Rows[0].n
Write-Host "Kết nối SQL đạt: database '$Database' đang có $tableCount bảng."
if ($tableCount -gt 0) {
    $own = (Invoke-Sql @'
IF OBJECT_ID(N'dbo.umbracoKeyValue') IS NULL SELECT 0 AS n
ELSE EXEC (N'SELECT COUNT(*) AS n FROM dbo.umbracoKeyValue WHERE [key] = N''Umbraco.Core.Upgrader.State+RedRiver.Entertainment.Web''')
'@).Rows[0].n
    if ($own -eq 0 -and -not $KhoiPhuc) {
        throw "Database '$Database' đang chứa dữ liệu không phải của Red River Entertainment. Đã dừng, chưa thay đổi gì."
    }
}

if ($KhoiPhuc) {
    $KhoiPhuc = [IO.Path]::GetFullPath($KhoiPhuc)
    foreach ($name in 'site.zip', 'database.bacpac') {
        if (-not (Test-Path -LiteralPath (Join-Path $KhoiPhuc $name))) { throw "Bản sao lưu thiếu $name : $KhoiPhuc" }
    }
    Write-Host "Sẽ KHÔI PHỤC website và database '$Database' từ $KhoiPhuc."
}
else {
    $manifest = Get-Content -LiteralPath (Join-Path $BanGiao 'manifest.json') -Raw | ConvertFrom-Json -AsHashtable
    foreach ($entry in $manifest.sha256.GetEnumerator()) {
        $hash = (Get-FileHash -LiteralPath (Join-Path $BanGiao $entry.Key) -Algorithm SHA256).Hash
        if ($hash -ne $entry.Value) { throw "File $($entry.Key) bị hỏng hoặc chép thiếu (SHA-256 không khớp)." }
    }
    Write-Host "Bộ bàn giao hợp lệ: commit $($manifest.commit), tạo lúc $($manifest.createdAt)."
    Write-Host "Database mới: $($manifest.database.nodes) node, $($manifest.database.media) media, $($manifest.database.users) tài khoản."
    Write-Host "Sẽ GHI ĐÈ database '$Database' trên $SqlServer, code và ảnh trong $SitePath."
    if ($firstInstall) { Write-Host "Lần cài đầu: sẽ tạo web.config, môi trường $MoiTruong, địa chỉ $Url." }
}
if ($ChayThu) {
    Write-Host "`nChạy thử xong: chưa thay đổi gì. Bỏ -ChayThu để thực hiện." -ForegroundColor Green
    return
}
if (-not $Force) {
    $typed = Read-Host "Gõ đúng tên database ('$Database') để tiếp tục"
    if ($typed -cne $Database) { throw 'Tên không khớp; đã dừng, chưa thay đổi gì.' }
}

New-Item -ItemType Directory -Force $SitePath, $BackupRoot | Out-Null
Start-Transcript -LiteralPath (Join-Path $BackupRoot "nhat-ky-$stamp.txt") | Out-Null
$temps = @()
try {
    # ---- Sao lưu -----------------------------------------------------------------------------------------------
    if (-not $KhongSaoLuu) {
        $backup = Join-Path $BackupRoot $stamp
        Write-Step "Sao lưu bản đang chạy vào $backup"
        New-Item -ItemType Directory -Force $backup | Out-Null
        if ($tableCount -gt 0) {
            Invoke-SqlPackage @('/Action:Export', "/SourceConnectionString:$script:connectionString",
                "/TargetFile:$(Join-Path $backup 'database.bacpac')", '/Quiet:True')
        }
        if (-not $firstInstall) {
            New-Zip $SitePath (Join-Path $backup 'site.zip')
        }
        Write-Host "Đã sao lưu. Khôi phục khi cần: -KhoiPhuc $backup"
    }

    Write-Step 'Bật trang bảo trì'
    Set-Offline

    if ($KhoiPhuc) {
        Write-Step 'Khôi phục database'
        Clear-Database
        Invoke-SqlPackage @('/Action:Import', "/TargetConnectionString:$script:connectionString",
            "/SourceFile:$(Join-Path $KhoiPhuc 'database.bacpac')", '/Quiet:True')
        Write-Step 'Khôi phục thư mục website (giữ web.config hiện tại)'
        $temps += ($site = Expand-ToTemp (Join-Path $KhoiPhuc 'site.zip'))
        Invoke-Robocopy $site $SitePath @('web.config', 'app_offline.htm') @((Join-Path $SitePath 'umbraco\Logs'))
    }
    else {
        if ($firstInstall) {
            Write-Step 'Tạo web.config'
            New-WebConfig
        }

        Write-Step 'Nạp database mới'
        Clear-Database
        Invoke-SqlPackage @('/Action:Publish', "/TargetConnectionString:$script:connectionString",
            "/SourceFile:$(Join-Path $BanGiao 'database.dacpac')", '/p:AllowIncompatiblePlatform=True',
            '/p:ScriptDatabaseOptions=False', '/p:DropObjectsNotInSource=False', '/p:BlockOnPossibleDataLoss=False', '/Quiet:True')

        Write-Step 'Chép code'
        $temps += ($code = Expand-ToTemp (Join-Path $BanGiao 'code.zip'))
        Invoke-Robocopy $code $SitePath @('web.config', 'app_offline.htm') ($keep | ForEach-Object { Join-Path $SitePath $_ })

        Write-Step 'Thay thư mục ảnh'
        $temps += ($media = Expand-ToTemp (Join-Path $BanGiao 'media.zip'))
        $mediaTarget = Join-Path $SitePath 'wwwroot\media'
        New-Item -ItemType Directory -Force $mediaTarget | Out-Null
        Invoke-Robocopy $media $mediaTarget
    }

    Write-Step 'Xóa cache Umbraco, tắt trang bảo trì'
    Clear-UmbracoCache
    Remove-Item -LiteralPath (Join-Path $SitePath 'app_offline.htm') -Force

    Write-Step 'Kiểm tra website'
    Test-Site
    Write-Host "`nHOÀN TẤT." -ForegroundColor Green
    if (-not $KhoiPhuc) { Write-Host 'Làm tiếp các việc tay trong GHI-CHU-PHAT-HANH.md.' }
}
catch {
    Write-Host "`nLỖI: $($_.Exception.Message)" -ForegroundColor Red
    if (Test-Path -LiteralPath (Join-Path $SitePath 'app_offline.htm')) {
        Write-Host 'Trang bảo trì vẫn bật. Sửa lỗi rồi chạy lại, hoặc khôi phục bằng -KhoiPhuc <thư mục sao lưu>.'
    }
    throw
}
finally {
    $temps | Where-Object { $_ -and (Test-Path -LiteralPath $_) } | ForEach-Object { Remove-Item -LiteralPath $_ -Recurse -Force }
    Stop-Transcript | Out-Null
}
