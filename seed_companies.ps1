# Create companies with correct DTO fields
$baseUrl = 'http://localhost:5000/api'

function Invoke-Api($Method, $Path, $Body, $Token) {
    $headers = @{ 'Content-Type' = 'application/json' }
    if ($Token) { $headers['Authorization'] = "Bearer $Token" }
    try {
        if ($Body) {
            return Invoke-WebRequest -Uri "$baseUrl$Path" -Method $Method -Headers $headers -Body $Body -UseBasicParsing -TimeoutSec 10
        } else {
            return Invoke-WebRequest -Uri "$baseUrl$Path" -Method $Method -Headers $headers -UseBasicParsing -TimeoutSec 10
        }
    } catch {
        if ($_.Exception.Response) {
            $stream = $_.Exception.Response.GetResponseStream()
            $reader = New-Object System.IO.StreamReader($stream)
            $err = $reader.ReadToEnd()
            Write-Host "API ERROR ($Path): $($_.Exception.Response.StatusCode.Value__) - $err" -ForegroundColor Red
        } else {
            Write-Host "API ERROR ($Path): $($_.Exception.Message)" -ForegroundColor Red
        }
        return $null
    }
}

Write-Host "=== Seeding Companies ===" -ForegroundColor Cyan

# Login as SuperAdmin
$loginBody = '{"email":"superadmin@ims.com","password":"Admin123!"}'
$loginResp = Invoke-Api POST '/auth/login' $loginBody
$token = $null
if ($loginResp) {
    $loginData = $loginResp.Content | ConvertFrom-Json
    $token = $loginData.token
    Write-Host "SuperAdmin logged in" -ForegroundColor Green
}

if ($token) {
    $companies = @(
        '{"name":"TechCorp Inc.","type":1,"website":"https://techcorp.com","linkedInUrl":"https://linkedin.com/company/techcorp","logo":"https://logo.clearbit.com/techcorp.com","description":"Leading technology solutions provider","pros":"Great work-life balance, competitive salary, modern tech stack","cons":"Fast-paced environment, occasional overtime","headquartersLocation":"San Francisco, CA","employeeCount":800}',
        '{"name":"DataSystems Ltd.","type":2,"website":"https://datasystems.com","linkedInUrl":"https://linkedin.com/company/datasystems","logo":"https://logo.clearbit.com/datasystems.com","description":"Enterprise data analytics company","pros":"Stable company, good benefits, remote work options","cons":"Legacy systems, slower innovation","headquartersLocation":"New York, NY","employeeCount":2500}',
        '{"name":"CloudNine Solutions","type":1,"website":"https://cloudnine.io","linkedInUrl":"https://linkedin.com/company/cloudnine","logo":"https://logo.clearbit.com/cloudnine.io","description":"Cloud infrastructure and DevOps services","pros":"Cutting-edge cloud tech, startup culture, equity options","cons":"High pressure, small team","headquartersLocation":"Austin, TX","employeeCount":350}',
        '{"name":"GreenEnergy Corp","type":3,"website":"https://greenenergy.com","linkedInUrl":"https://linkedin.com/company/greenenergy","logo":"https://logo.clearbit.com/greenenergy.com","description":"Renewable energy and sustainability solutions","pros":"Mission-driven, positive impact, growing industry","cons":"Regulatory challenges, long sales cycles","headquartersLocation":"Denver, CO","employeeCount":1200}',
        '{"name":"FinTech Innovations","type":2,"website":"https://fintechinnov.com","linkedInUrl":"https://linkedin.com/company/fintechinnov","logo":"https://logo.clearbit.com/fintechinnov.com","description":"Next-gen financial technology products","pros":"High growth, stock options, innovative products","cons":"Regulatory compliance, high expectations","headquartersLocation":"Chicago, IL","employeeCount":600}'
    )

    foreach ($c in $companies) {
        $r = Invoke-Api POST '/companies' $c $token
        if ($r) { Write-Host "Company created (status $($r.StatusCode))" -ForegroundColor Green }
    }

    Write-Host "`nListing all companies..." -ForegroundColor Yellow
    $companiesResp = Invoke-Api GET '/companies' $null $token
    if ($companiesResp) {
        $companiesData = $companiesResp.Content | ConvertFrom-Json
        Write-Host "Total companies: $($companiesData.Length)" -ForegroundColor Yellow
        foreach ($c in $companiesData) {
            Write-Host "  - $($c.name) (ID: $($c.id), Type: $($c.type), HQ: $($c.headquartersLocation))" -ForegroundColor Gray
        }
    }
}

Write-Host "`n=== Company Seed Complete ===" -ForegroundColor Cyan

