#Requires -Version 7.0
<#
.SYNOPSIS
Cập nhật CODE website Red River Entertainment trên máy chủ từ bản build mới nhất của nhánh main trên GitHub.

.DESCRIPTION
Chỉ thay code. Không đụng database, ảnh (wwwroot/media), web.config, umbraco/Data, umbraco/Logs: nội dung sửa trên
website máy chủ được giữ nguyên. GitHub Actions (.github/workflows/build.yml) build sẵn mỗi khi push lên main và đặt
gói vào GitHub Release "ban-moi-nhat" (redriver-entertainment-publish.zip + ban.json), nên máy chủ không cần Git, .NET SDK hay Node.

Chép có chọn lọc từ redriverco (scripts/cap-nhat.ps1, commit 9a80ed4), đổi tên website, repo và nơi lưu token.

Thứ tự:
  1. Đọc ban.json của Release để biết commit mới nhất, tải redriver-entertainment-publish.zip.
  2. Sao lưu code đang chạy vào <BackupRoot>\code-<ngày-giờ> (giữ 5 bản gần nhất).
  3. Bật trang bảo trì (app_offline.htm), chép code mới, tắt trang bảo trì.
  4. Kiểm tra /vi/, /en/, /umbraco. Lỗi thì tự chép lại code cũ.

Lần đầu trên máy chủ: chạy với -LuuToken để lưu GitHub token chỉ đọc (mã hóa theo tài khoản Windows đang chạy).

.EXAMPLE
D:\Source\cap-nhat-ent.ps1 -LuuToken      # một lần: lưu token
D:\Source\cap-nhat-ent.ps1 -ChayThu       # xem bản đang chạy và bản mới nhất, không thay đổi gì
D:\Source\cap-nhat-ent.ps1                # cập nhật
D:\Source\cap-nhat-ent.ps1 -KhoiPhuc D:\Source\RedRiverEnt-sao-luu\code-20261210-0900
#>
[CmdletBinding()]
param(
    [string]$SitePath = 'D:\Source\RedRiverEnt',
    [string]$BackupRoot,
    [string]$Repo = 'tducforwork/redriver-entertainment',
    [string]$Tag = 'ban-moi-nhat',
    # Bỏ trống: lấy UmbracoApplicationUrl trong web.config.
    [string]$Url,
    [string]$KhoiPhuc,
    [switch]$LuuToken,
    [switch]$ChayThu,
    # Cài lại kể cả khi máy chủ đã chạy đúng bản mới nhất.
    [switch]$Force,
    [switch]$KhongKiemTra
)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$SitePath = [IO.Path]::GetFullPath($SitePath)
if (-not $BackupRoot) { $BackupRoot = "$SitePath-sao-luu" }
$tokenFile = Join-Path $env:LOCALAPPDATA 'RedRiverEnt\github-token.xml'
$versionFile = Join-Path $BackupRoot 'ban-dang-chay.json'
$keep = @('wwwroot\media', 'umbraco\Data', 'umbraco\Logs', 'logs')
$keepFiles = @('web.config', 'app_offline.htm', 'ban-dang-chay.json')

function Write-Step([string]$Text) { Write-Host "`n== $Text" -ForegroundColor Cyan }

function Invoke-Robocopy([string]$Source, [string]$Target) {
    # /MIR xóa nguyên thư mục chỉ có ở đích mà không xét /XD của thư mục con: gói code không có thư mục umbraco thì
    # umbraco\Data, umbraco\Logs bị xóa theo. Tạo sẵn các thư mục giữ lại (rỗng) ở nguồn để robocopy đi vào và bỏ qua.
    $keep | ForEach-Object { New-Item -ItemType Directory -Force (Join-Path $Source $_) | Out-Null }
    $arguments = @($Source, $Target, '/MIR', '/R:5', '/W:3', '/NFL', '/NDL', '/NJH', '/NP', '/XF') + $keepFiles
    $arguments += @('/XD') + ($keep | ForEach-Object { Join-Path $Target $_ }) + ($keep | ForEach-Object { Join-Path $Source $_ })
    & robocopy @arguments | Out-Host
    if ($LASTEXITCODE -ge 8) { throw "Robocopy lỗi (mã $LASTEXITCODE) khi chép $Source -> $Target." }
    $global:LASTEXITCODE = 0
}

function Set-Offline {
    $html = '<!DOCTYPE html><html lang="vi"><meta charset="utf-8"><title>Red River Entertainment</title>' +
    '<body style="font-family:sans-serif;text-align:center;padding:4rem">' +
    '<h1>Website đang được cập nhật</h1><p>Vui lòng quay lại sau ít phút.</p></body></html>'
    Set-Content -LiteralPath (Join-Path $SitePath 'app_offline.htm') -Value $html -Encoding utf8
    Start-Sleep -Seconds 5
}

function Set-Online { Remove-Item -LiteralPath (Join-Path $SitePath 'app_offline.htm') -Force -ErrorAction SilentlyContinue }

function Test-Site {
    if ($KhongKiemTra) { return $true }
    $base = $script:siteUrl.TrimEnd('/')
    $deadline = (Get-Date).AddMinutes(3)
    do {
        try { $status = (Invoke-WebRequest "$base/vi/" -SkipHttpErrorCheck -SkipCertificateCheck -TimeoutSec 60).StatusCode }
        catch { $status = 0 }
        if ($status -ne 200) { Start-Sleep -Seconds 5 }
    } while ($status -ne 200 -and (Get-Date) -lt $deadline)
    $ok = $true
    foreach ($path in '/vi/', '/en/', '/umbraco') {
        try { $code = (Invoke-WebRequest "$base$path" -SkipHttpErrorCheck -SkipCertificateCheck -TimeoutSec 60).StatusCode }
        catch { $code = 0 }
        if ($code -ne 200) { $ok = $false }
        Write-Host ('{0,-10} {1} {2}' -f $path, $code, ($code -eq 200 ? 'ĐẠT' : 'LỖI'))
    }
    return $ok
}

function Get-GitHubToken {
    if ($env:REDRIVER_ENT_GITHUB_TOKEN) { return $env:REDRIVER_ENT_GITHUB_TOKEN }
    if (-not (Test-Path -LiteralPath $tokenFile)) {
        throw "Chưa có GitHub token. Chạy một lần: $PSCommandPath -LuuToken"
    }
    return (Import-Clixml -LiteralPath $tokenFile | ConvertFrom-SecureString -AsPlainText)
}

function Invoke-GitHub([string]$Path) {
    $headers = @{
        Authorization = "Bearer $script:token"
        Accept = 'application/vnd.github+json'
        'X-GitHub-Api-Version' = '2022-11-28'
    }
    try { return Invoke-RestMethod "https://api.github.com/repos/$Repo/$Path" -Headers $headers }
    catch {
        $code = $_.Exception.Response.StatusCode.value__
        if ($code -eq 404 -and $Path -like 'releases/*') {
            throw "Chưa có Release '$Tag' trên GitHub: đợi lần build trên main đầu tiên chạy xong, hoặc token không có quyền đọc $Repo."
        }
        if ($code -in 401, 403, 404) {
            throw "GitHub từ chối (mã $code): token sai, hết hạn hoặc thiếu quyền Contents: Read của $Repo. Tạo token mới rồi chạy -LuuToken."
        }
        throw
    }
}

# Tải một file đính kèm của Release (repo private: phải đi qua API, PowerShell 7 tự bỏ Authorization khi chuyển hướng).
function Save-Asset($Asset, [string]$OutFile) {
    $headers = @{ Authorization = "Bearer $script:token"; Accept = 'application/octet-stream' }
    Invoke-WebRequest $Asset.url -Headers $headers -OutFile $OutFile
}

function Find-LatestBuild {
    $release = Invoke-GitHub "releases/tags/$Tag"
    $info = $release.assets | Where-Object name -eq 'ban.json'
    $package = $release.assets | Where-Object name -eq 'redriver-entertainment-publish.zip'
    if (-not $info -or -not $package) { throw "Release '$Tag' thiếu ban.json hoặc redriver-entertainment-publish.zip: chạy lại build trên main." }
    $file = New-TemporaryFile
    try {
        Save-Asset $info $file
        $build = Get-Content -LiteralPath $file -Raw | ConvertFrom-Json
    }
    finally { Remove-Item -LiteralPath $file -Force }
    return [pscustomobject]@{
        Commit = $build.commit
        RunId = $build.runId
        Title = $build.title
        BuiltAt = ([datetime]$build.builtAt).ToLocalTime()
        Package = $package
        SizeMb = [math]::Round($package.size / 1MB)
    }
}

# ---- Lưu token ----------------------------------------------------------------------------------------------------
if ($LuuToken) {
    $secure = Read-Host 'Dán GitHub token (chỉ đọc) rồi Enter' -AsSecureString
    New-Item -ItemType Directory -Force (Split-Path $tokenFile) | Out-Null
    $secure | Export-Clixml -LiteralPath $tokenFile
    $script:token = Get-GitHubToken
    $latest = Find-LatestBuild
    Write-Host "Đã lưu token (chỉ tài khoản $env:USERNAME trên máy này giải mã được)." -ForegroundColor Green
    Write-Host "Bản mới nhất trên GitHub: $($latest.Commit.Substring(0, 7)) - $($latest.Title)"
    return
}

# ---- Kiểm tra đầu vào ---------------------------------------------------------------------------------------------
$webConfig = Join-Path $SitePath 'web.config'
if (-not (Test-Path -LiteralPath $webConfig)) {
    throw "Không thấy $webConfig. Lần cài đầu dùng cai-ban-giao.ps1 (xem docs/van-hanh/deploy.md)."
}
if (-not (Test-Path -LiteralPath (Join-Path $SitePath 'RedRiver.Entertainment.Web.dll'))) {
    throw "$SitePath không phải thư mục website Red River Entertainment. Đã dừng, chưa thay đổi gì."
}
$script:siteUrl = $Url
if (-not $script:siteUrl) {
    [xml]$config = Get-Content -LiteralPath $webConfig -Raw
    $script:siteUrl = ($config.configuration.location.'system.webServer'.aspNetCore.environmentVariables.environmentVariable |
            Where-Object name -eq 'Umbraco__CMS__WebRouting__UmbracoApplicationUrl').value
}
if (-not $KhongKiemTra -and $script:siteUrl -notmatch '^https?://') {
    throw 'Không đọc được UmbracoApplicationUrl trong web.config; truyền -Url https://... hoặc -KhongKiemTra.'
}
New-Item -ItemType Directory -Force $BackupRoot | Out-Null
$current = (Test-Path -LiteralPath $versionFile) ? (Get-Content -LiteralPath $versionFile -Raw | ConvertFrom-Json) : $null

# ---- Khôi phục ----------------------------------------------------------------------------------------------------
if ($KhoiPhuc) {
    $KhoiPhuc = [IO.Path]::GetFullPath($KhoiPhuc)
    if (-not (Test-Path -LiteralPath (Join-Path $KhoiPhuc 'RedRiver.Entertainment.Web.dll'))) { throw "$KhoiPhuc không phải bản sao lưu code." }
    if ($ChayThu) { Write-Host "Chạy thử: sẽ chép lại code từ $KhoiPhuc."; return }
    Write-Step "Khôi phục code từ $KhoiPhuc"
    Set-Offline
    Invoke-Robocopy $KhoiPhuc $SitePath
    $saved = Join-Path $KhoiPhuc 'ban-dang-chay.json'
    if (Test-Path -LiteralPath $saved) { Copy-Item -LiteralPath $saved $versionFile -Force }
    Set-Online
    if (-not (Test-Site)) { throw 'Website vẫn lỗi sau khi khôi phục: xem umbraco\Logs trong thư mục website.' }
    Write-Host "`nKHÔI PHỤC XONG" -ForegroundColor Green
    return
}

# ---- Tìm bản mới --------------------------------------------------------------------------------------------------
Write-Step 'Hỏi GitHub bản build mới nhất'
$script:token = Get-GitHubToken
$latest = Find-LatestBuild
$currentText = $current ? "$($current.commit.Substring(0, 7)) (cài lúc $($current.installedAt))" : 'chưa rõ (chưa cập nhật bằng script này)'
Write-Host "Đang chạy : $currentText"
Write-Host "Mới nhất  : $($latest.Commit.Substring(0, 7)) - $($latest.Title) (build $($latest.BuiltAt.ToString('dd/MM HH:mm')), $($latest.SizeMb) MB)"
if ($current) {
    try {
        $compare = Invoke-GitHub "compare/$($current.commit)...$($latest.Commit)"
        if ($compare.commits) {
            Write-Host 'Thay đổi:'
            $compare.commits | ForEach-Object { Write-Host "  - $(($_.commit.message -split "`n")[0])" }
        }
    }
    catch { Write-Verbose "Không so sánh được commit: $_" }
}
if ($current -and $current.commit -eq $latest.Commit -and -not $Force) {
    Write-Host "`nMáy chủ đã chạy bản mới nhất. Không làm gì (dùng -Force để cài lại)." -ForegroundColor Green
    return
}
if ($ChayThu) {
    Write-Host "`nChạy thử xong: chưa thay đổi gì." -ForegroundColor Green
    return
}

# ---- Cập nhật -----------------------------------------------------------------------------------------------------
$stamp = Get-Date -Format 'yyyyMMdd-HHmm'
$work = Join-Path ([IO.Path]::GetTempPath()) "redriver-ent-cap-nhat-$stamp"
$backup = Join-Path $BackupRoot "code-$stamp"
Start-Transcript -LiteralPath (Join-Path $BackupRoot "nhat-ky-cap-nhat-$stamp.txt") | Out-Null
$offline = $false
try {
    Write-Step "Tải gói ($($latest.SizeMb) MB)"
    New-Item -ItemType Directory -Force $work | Out-Null
    $zip = Join-Path $work 'goi.zip'
    Save-Asset $latest.Package $zip
    $package = Join-Path $work 'goi'
    Expand-Archive -LiteralPath $zip -DestinationPath $package
    if (-not (Test-Path -LiteralPath (Join-Path $package 'RedRiver.Entertainment.Web.dll'))) { throw 'Gói tải về không có RedRiver.Entertainment.Web.dll.' }

    Write-Step "Sao lưu code đang chạy -> $backup"
    Invoke-Robocopy $SitePath $backup
    Copy-Item -LiteralPath $webConfig $backup
    if ($current) { Copy-Item -LiteralPath $versionFile $backup }

    Write-Step 'Bật trang bảo trì, chép code mới'
    Set-Offline
    $offline = $true
    Invoke-Robocopy $package $SitePath
    Set-Online
    $offline = $false

    Write-Step 'Kiểm tra website'
    if (-not (Test-Site)) {
        Write-Step 'Bản mới lỗi: chép lại code cũ'
        Set-Offline
        Invoke-Robocopy $backup $SitePath
        Set-Online
        [void](Test-Site)
        throw "Bản $($latest.Commit.Substring(0, 7)) lỗi khi chạy nên đã quay về code cũ. Xem log mới nhất trong $SitePath\umbraco\Logs."
    }

    [ordered]@{
        commit = $latest.Commit
        title = $latest.Title
        runId = $latest.RunId
        installedAt = (Get-Date).ToString('dd/MM/yyyy HH:mm')
    } | ConvertTo-Json | Set-Content -LiteralPath $versionFile -Encoding utf8

    Get-ChildItem -LiteralPath $BackupRoot -Directory -Filter 'code-*' | Sort-Object Name -Descending |
        Select-Object -Skip 5 | Remove-Item -Recurse -Force

    Write-Host "`nCẬP NHẬT XONG: $($latest.Commit.Substring(0, 7)) - $($latest.Title)" -ForegroundColor Green
    Write-Host 'Nếu bản này có thay đổi loại nội dung (Document Type) hoặc từ điển: Backoffice > Settings > uSync > Import.'
}
catch {
    if ($offline) {
        Write-Host "`nLỗi khi đang chép code: trang bảo trì vẫn bật. Khôi phục: $PSCommandPath -KhoiPhuc $backup" -ForegroundColor Red
    }
    throw
}
finally {
    Stop-Transcript | Out-Null
    Remove-Item -LiteralPath $work -Recurse -Force -ErrorAction SilentlyContinue
}
