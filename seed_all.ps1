# Seed all dummy data via HTTP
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

Write-Host "=== Seeding All Dummy Data ===" -ForegroundColor Cyan

# 1. Register SuperAdmin
Write-Host "`n1. Creating SuperAdmin..."
$superAdminBody = '{"firstName":"Super","lastName":"Admin","email":"superadmin@ims.com","password":"Admin123!","phoneNumber":"9999999999","role":4}'
$superAdminResp = Invoke-Api POST '/auth/register' $superAdminBody
if ($superAdminResp) { Write-Host "SuperAdmin created (status $($superAdminResp.StatusCode))" -ForegroundColor Green }

# 2. Register Admin
Write-Host "`n2. Creating Admin..."
$adminBody = '{"firstName":"System","lastName":"Admin","email":"admin@ims.com","password":"Admin123!","phoneNumber":"8888888888","role":3}'
$adminResp = Invoke-Api POST '/auth/register' $adminBody
if ($adminResp) { Write-Host "Admin created (status $($adminResp.StatusCode))" -ForegroundColor Green }

# 3. Register HR users
Write-Host "`n3. Creating HR users..."
$hr1Body = '{"firstName":"Alice","lastName":"Johnson","email":"hr1@ims.com","password":"HR123!","phoneNumber":"7777777777","role":2}'
$hr1Resp = Invoke-Api POST '/auth/register' $hr1Body
if ($hr1Resp) { Write-Host "HR1 created" -ForegroundColor Green }

$hr2Body = '{"firstName":"Bob","lastName":"Smith","email":"hr2@ims.com","password":"HR123!","phoneNumber":"7777777776","role":2}'
$hr2Resp = Invoke-Api POST '/auth/register' $hr2Body
if ($hr2Resp) { Write-Host "HR2 created" -ForegroundColor Green }

# 4. Register Candidates
Write-Host "`n4. Creating Candidates..."
$candidates = @(
    '{"firstName":"John","lastName":"Doe","email":"john.doe@example.com","password":"Pass123!","phoneNumber":"1111111111","role":1}',
    '{"firstName":"Jane","lastName":"Wilson","email":"jane.wilson@example.com","password":"Pass123!","phoneNumber":"2222222222","role":1}',
    '{"firstName":"Michael","lastName":"Brown","email":"michael.brown@example.com","password":"Pass123!","phoneNumber":"3333333333","role":1}'
)
foreach ($c in $candidates) {
    $r = Invoke-Api POST '/auth/register' $c
    if ($r) { Write-Host "Candidate created" -ForegroundColor Green }
}

# 5. Login as SuperAdmin to get token
Write-Host "`n5. Logging in as SuperAdmin..."
$loginBody = '{"email":"superadmin@ims.com","password":"Admin123!"}'
$loginResp = Invoke-Api POST '/auth/login' $loginBody
$token = $null
if ($loginResp) {
    $loginData = $loginResp.Content | ConvertFrom-Json
    $token = $loginData.token
    Write-Host "SuperAdmin logged in, token received" -ForegroundColor Green
}

if ($token) {
    # 6. Create Companies
    Write-Host "`n6. Creating Companies..."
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

    # 7. List all companies
    Write-Host "`n7. Listing all companies..."
    $companiesResp = Invoke-Api GET '/companies' $null $token
    if ($companiesResp) {
        $companiesData = $companiesResp.Content | ConvertFrom-Json
        Write-Host "Total companies: $($companiesData.Length)" -ForegroundColor Yellow
        foreach ($c in $companiesData) {
            Write-Host "  - $($c.name) (ID: $($c.id), Type: $($c.type), HQ: $($c.headquartersLocation))" -ForegroundColor Gray
        }
    }
}

# 8. Verify logins
Write-Host "`n8. Verifying logins..."
$users = @(
    @("superadmin@ims.com","Admin123!","SuperAdmin"),
    @("admin@ims.com","Admin123!","Admin"),
    @("hr1@ims.com","HR123!","HR"),
    @("jane.wilson@example.com","Pass123!","Candidate")
)
foreach ($u in $users) {
    $body = "{`"email`":`"$($u[0])`",`"password`":`"$($u[1])`"}"
    $r = Invoke-Api POST '/auth/login' $body
    if ($r) {
        $data = $r.Content | ConvertFrom-Json
        Write-Host "  Login OK: $($data.email) -> Role: $($data.role)" -ForegroundColor Green
    } else {
        Write-Host "  Login FAILED: $($u[0])" -ForegroundColor Red
    }
}

Write-Host "`n=== Seed Complete ===" -ForegroundColor Cyan
Write-Host "Login credentials for testing:" -ForegroundColor Yellow
Write-Host "  SuperAdmin: superadmin@ims.com / Admin123!" -ForegroundColor White
Write-Host "  Admin: admin@ims.com / Admin123!" -ForegroundColor White
Write-Host "  HR1: hr1@ims.com / HR123!" -ForegroundColor White
Write-Host "  HR2: hr2@ims.com / HR123!" -ForegroundColor White
Write-Host "  Candidate: jane.wilson@example.com / Pass123!" -ForegroundColor White
