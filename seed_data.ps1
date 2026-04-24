# Seed dummy data into the Interview Management API
$baseUrl = 'https://localhost:5001/api'
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = { $true }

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

Write-Host "=== Seeding Dummy Data ===" -ForegroundColor Cyan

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
$hr1Body = '{"firstName":"Alice","lastName":"Johnson","email":"hr1@ims.com","password":"Hr123!","phoneNumber":"7777777777","role":2}'
$hr1Resp = Invoke-Api POST '/auth/register' $hr1Body
if ($hr1Resp) { Write-Host "HR1 created" -ForegroundColor Green }

$hr2Body = '{"firstName":"Bob","lastName":"Smith","email":"hr2@ims.com","password":"Hr123!","phoneNumber":"7777777776","role":2}'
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
        '{"name":"TechCorp Inc.","description":"Leading technology solutions provider","industry":"Technology","website":"https://techcorp.com","location":"San Francisco, CA","size":"500-1000","rating":4.5}',
        '{"name":"DataSystems Ltd.","description":"Enterprise data analytics company","industry":"Data Analytics","website":"https://datasystems.com","location":"New York, NY","size":"1000-5000","rating":4.2}',
        '{"name":"CloudNine Solutions","description":"Cloud infrastructure and DevOps services","industry":"Cloud Computing","website":"https://cloudnine.io","location":"Austin, TX","size":"200-500","rating":4.8}'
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
            Write-Host "  - $($c.name) (ID: $($c.id))" -ForegroundColor Gray
        }
    }
}

Write-Host "`n=== Seed Complete ===" -ForegroundColor Cyan
Write-Host "Login credentials for testing:" -ForegroundColor Yellow
Write-Host "  SuperAdmin: superadmin@ims.com / Admin123!" -ForegroundColor White
Write-Host "  Admin: admin@ims.com / Admin123!" -ForegroundColor White
Write-Host "  HR1: hr1@ims.com / Hr123!" -ForegroundColor White
Write-Host "  HR2: hr2@ims.com / Hr123!" -ForegroundColor White
Write-Host "  Candidate: jane.wilson@example.com / Pass123!" -ForegroundColor White

