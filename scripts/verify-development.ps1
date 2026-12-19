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

# Giao dien cong khai (can cay mau: scripts/seed-noi-dung.mjs --publish).
function Get-Page([string]$Path) { Invoke-WebRequest "$BaseUrl$Path" -SkipHttpErrorCheck -TimeoutSec 60 }
function Assert-Page([bool]$Condition, [string]$Message) { if (-not $Condition) { throw $Message } }

$vi = Get-Page '/vi/'
if ($vi.StatusCode -eq 404) {
    Write-Warning 'Chua co cay mau da xuat ban; bo qua kiem tra trang cong khai.'
}
else {
    Assert-Page ($vi.StatusCode -eq 200) '/vi/ khong tra 200.'
    Assert-Page ((Get-Page '/en/').StatusCode -eq 200) '/en/ khong tra 200.'
    $about = (Get-Page '/vi/about/').Content
    Assert-Page ([regex]::Matches($about, '<h1[ >]').Count -eq 1) 'Trang Gioi thieu phai co dung mot h1.'
    Assert-Page ($about -match 'class="bar"' -and $about -match 'class="footer"') 'Thieu header hoac footer.'
    Assert-Page ($about -match 'href="/en/about/"[^>]*lang="en"') 'Bo chon EN khong tro dung trang.'
    Assert-Page ($about -notmatch 'href="tel:') 'Hotline trong ma van co lien ket goi.'
    Assert-Page ($about -notmatch 'Ch(ờ|&#x1EDD;) x(á|&#xE1;)c nh') 'Con nhan cho xac nhan.'
    foreach ($case in @(@('vi', '/vi/khong-co/'), @('en', '/en/khong-co/'))) {
        $missing = Get-Page $case[1]
        $language = $case[0]
        Assert-Page ($missing.StatusCode -eq 404) "$($case[1]) khong tra 404."
        Assert-Page ($missing.Content -match "<html lang=`"$language`"") "Trang 404 $language sai ngon ngu."
        Assert-Page ($missing.Content -match 'class="bar"' -and $missing.Content -match '>404</p>') "Trang 404 $language thieu header hoac noi dung."
        Assert-Page ($missing.Content -match "class=`"btn`" href=`"/$language/`"") "Trang 404 $language thieu nut ve trang chu."
    }
    $parts = Get-Page '/_thanh-phan'
    Assert-Page ($parts.StatusCode -eq 200) '/_thanh-phan khong tra 200 o Development.'
    foreach ($kind in 'past', 'free', 'soon', 'open') {
        Assert-Page ($parts.Content -match "ticket-badge--$kind") "Thieu nhan ve $kind."
    }
    Assert-Page ($parts.Content -match 'data-gallery' -and $parts.Content -match 'data-youtube' -and $parts.Content -match 'data-countdown-start') 'Thieu luoi anh, video hoac dem nguoc.'
    Assert-Page ($parts.Content -match 'date-block__month">Th01') '/_thanh-phan khong dung nhan tieng Viet.'
    $partsEn = Get-Page '/_thanh-phan?lang=en'
    Assert-Page ($partsEn.Content -match 'date-block__month">Jan') '/_thanh-phan?lang=en khong dung nhan tieng Anh.'
    Assert-Page ($parts.Content -match 'data-label="[^"]+"') 'Hop xem anh thieu ten.'
    Assert-Page ($parts.Content -notmatch '(·|&#xB7;)\s*</p>') 'The su kien thua dau cham giua.'
    Assert-Page ($partsEn.Content -match 'class="event-card__meta">[^<]*(Jan|January)') 'The su kien sai ngon ngu.'
    foreach ($language in 'vi', 'en') {
        $pages = @{}
        foreach ($slug in 'concert', 'website', 'external', 'past', 'bare') {
            $result = Get-Page "/$language/events/sample-$slug/"
            Assert-Page ($result.StatusCode -eq 200) "/$language/events/sample-$slug/ khong tra 200."
            $pages[$slug] = [regex]::Match($result.Content, '(?s)<main.*</main>').Value
        }
        Assert-Page ($pages.concert -match 'ticket-badge--free' -and $pages.concert -notmatch 'data-countdown-start') "$language concert sai nhan ve hoac dem nguoc."
        Assert-Page ($pages.concert -match 'class="quick-facts"' -and $pages.concert -notmatch '00:00') "$language concert sai thong tin nhanh."
        $contact = "/$language/contact/\?need=ticket-support&(amp;|#x26;)topic=sample-website"
        Assert-Page ($pages.website -match 'ticket-badge--soon' -and $pages.website -match $contact -and $pages.website -match 'data-countdown-start') "$language website sai khoi ve."
        Assert-Page ($pages.external -match 'href="https://example\.com/ve"\s+target="_blank"\s+rel="noopener"') "$language external thieu lien ket mua ve."
        Assert-Page ($pages.past -match 'ticket-badge--past' -and $pages.past -notmatch 'data-countdown-start|example\.com|need=ticket') "$language past con dem nguoc hoac nut mua."
        Assert-Page ($pages.bare -notmatch 'id="(nghe-si|luu-y|album-su-kien|dat-ve)"' -and $pages.bare -match 'id="su-kien-khac"') "$language bare hien phan rong."
    }
    $sections = 'thong-so', 'tien-ich', 'anh-khong-gian', 'da-to-chuc-tai-day', 'faq-khong-gian'
    foreach ($language in 'vi', 'en') {
        $hall = Get-Page "/$language/spaces/grand-hall/"
        Assert-Page ($hall.StatusCode -eq 200) "$language hall khong tra 200."
        foreach ($id in $sections) { Assert-Page ($hall.Content -match "id=`"$id`"") "$language hall thieu $id." }
        Assert-Page ($hall.Content -match "/$language/contact/\?need=hall&(amp;|#x26;)topic=grand-hall") "$language hall sai lien he."
        Assert-Page ($hall.Content -match 'sample-past') "$language hall thieu su kien da to chuc."
        $bar = Get-Page "/$language/spaces/bar/"
        Assert-Page ($bar.StatusCode -eq 200) "$language bar khong tra 200."
        foreach ($id in $sections) { Assert-Page ($bar.Content -notmatch "id=`"$id`"") "$language bar hien phan rong $id." }
        Assert-Page ($bar.Content -match 'need=general&(amp;|#x26;)topic=bar') "$language bar sai lien he."
    }
    foreach ($language in 'vi', 'en') {
        $spaces = [regex]::Match((Get-Page "/$language/spaces/").Content, '(?s)<main.*</main>').Value
        foreach ($slug in 'grand-hall', 'vip-rooms', 'bar', 'equipment') {
            Assert-Page ($spaces -match "href=`"/$language/spaces/$slug/`"") "$language tong quan thieu $slug."
        }
        Assert-Page ($spaces -match 'id="dich-vu-di-kem"' -and $spaces -match 'class="cta-band"') "$language tong quan thieu dich vu hoac lien he."
    }
    foreach ($language in 'vi', 'en') {
        $about = (Get-Page "/$language/about/").Content
        foreach ($id in 'loai-su-kien', 'nang-luc', 'tieu-bieu') { Assert-Page ($about -match "id=`"$id`"") "$language gioi thieu thieu $id." }
        Assert-Page ($about -match 'sample-article') "$language gioi thieu thieu su kien tieu bieu."
        Assert-Page ([regex]::Matches($about, '<h1[ >]').Count -eq 1 -and $about -notmatch 'id="doi-tac"') "$language gioi thieu sai h1 hoac hien doi tac."
    }
    foreach ($language in 'vi', 'en') {
        $main = [regex]::Match((Get-Page "/$language/").Content, '(?s)<main.*</main>').Value
        foreach ($id in 'sap-dien-ra', 'gioi-thieu-ngan', 'khong-gian-dich-vu', 'da-to-chuc', 'tin-moi') {
            Assert-Page ($main -match "id=`"$id`"") "$language trang chu thieu $id."
        }
        Assert-Page ($main -notmatch 'id="doi-tac"') "$language trang chu hien doi tac chua duoc cong bo."
        Assert-Page ($main -match 'class="hero__event"' -and $main -match 'sample-concert') "$language thieu su kien noi bat."
        Assert-Page ([regex]::Matches($main, 'data-countdown-start="2026').Count -eq 0) "$language co dem nguoc da qua."
        Assert-Page ($main -notmatch 'MẪU — nội dung thử|SAMPLE — test content') "$language trang chu hien toan van bai viet."
    }
    Write-Host 'PASS: trang cong khai co layout, mot h1, bo chon ngon ngu.'
}
