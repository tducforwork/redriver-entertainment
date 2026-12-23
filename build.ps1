<#
.SYNOPSIS
    Chuỗi kiểm tra bắt buộc của dự án Red River Entertainment: restore -> format-check -> build -> test -> publish.

.DESCRIPTION
    Theo mục 4.11 và P02-T06: nếu bất kỳ bước kiểm tra bắt buộc nào lỗi thì không bàn giao.
    Script dừng ngay ở bước đầu tiên thất bại.

.PARAMETER Configuration
    Debug hoặc Release. Mặc định Release.

.PARAMETER SkipPublish
    Bỏ qua bước publish khi chỉ cần kiểm tra nhanh.

.EXAMPLE
    ./build.ps1
    ./build.ps1 -Configuration Debug -SkipPublish
#>

[CmdletBinding()]
param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",

    [switch]$SkipPublish
)

$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest
. "$PSScriptRoot/scripts/Initialize-Environment.ps1"

$root = $PSScriptRoot
$solution = Join-Path $root "RedRiver.Entertainment.sln"
$webProject = Join-Path $root "src/RedRiver.Entertainment.Web/RedRiver.Entertainment.Web.csproj"
$publishDir = Join-Path $root "artifacts/publish"

function Invoke-Step {
    param(
        [Parameter(Mandatory = $true)][string]$Name,
        [Parameter(Mandatory = $true)][scriptblock]$Action
    )

    Write-Host ""
    Write-Host "=== $Name ===" -ForegroundColor Cyan
    & $Action
    if ($LASTEXITCODE -ne 0) {
        Write-Host "THAT BAI: $Name (exit $LASTEXITCODE)" -ForegroundColor Red
        exit $LASTEXITCODE
    }
    Write-Host "DAT: $Name" -ForegroundColor Green
}

if (-not (Test-Path $solution)) {
    Write-Host "Chua co $solution. Chay cac buoc khoi tao trong docs/van-hanh/dung-local.md truoc." -ForegroundColor Yellow
    exit 1
}

$missing = @('dotnet', 'node', 'npm', 'pwsh' | Where-Object { -not (Get-Command $_ -ErrorAction SilentlyContinue) })
if ($missing.Count -gt 0) {
    Write-Host "Thieu cong cu: $($missing -join ', '). Cai Node.js 24 LTS va PowerShell 7, mo lai terminal, chay ./scripts/setup.ps1." -ForegroundColor Red
    Write-Host "Xem docs/van-hanh/dung-local.md." -ForegroundColor Yellow
    exit 1
}

Push-Location $root
try {
    Invoke-Step "Restore" { dotnet restore $solution --locked-mode }

    Invoke-Step "Tool restore" { dotnet tool restore }

    Invoke-Step "Format check (all source formats)" { npm run format:check }

    Invoke-Step "Lint Razor" { npm run lint:razor }

    Invoke-Step "Test script kiem tra" { npm run test:scripts }

    Invoke-Step "Doi soat tai lieu tien do" { npm run check:tracking }

    Invoke-Step "Kiem tra tai lieu Phase 0" { npm run check:phase-0 }

    Invoke-Step "Kiem tra bo mau thiet ke" { npm run check:design }


    Invoke-Step "Kiem tra TypeScript" { npm run check:ts }

    Invoke-Step "Kiem tra TypeScript bo mau" { npm run check:ts:prototype }

    Invoke-Step "Kiem tra cau truc uSync" { npm run check:usync }

    # Phai co truoc dotnet build de vao static web assets va ban publish.
    Invoke-Step "Build CSS/TS (minify)" { npm run build:assets:prod }

    Invoke-Step "Build" { dotnet build $solution --configuration $Configuration --no-restore }

    Invoke-Step "Test" { dotnet test $solution --configuration $Configuration --no-build }

    if (-not $SkipPublish) {
        # Bo file cua lan publish truoc de goi khong lan file da xoa khoi ma nguon.
        if (Test-Path $publishDir) { Remove-Item $publishDir -Recurse -Force }
        Invoke-Step "Publish" {
            dotnet publish $webProject --configuration $Configuration --no-build --output $publishDir
        }
    }

    Write-Host ""
    Write-Host "Tat ca buoc kiem tra bat buoc da dat." -ForegroundColor Green
}
finally { Pop-Location }
