$uri = 'https://localhost:5001/api/auth/register'
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = { $true }
$body = @{
    firstName = 'Test'
    lastName = 'User'
    email = 'testuser12345@example.com'
    password = 'Password123'
    phoneNumber = '9876543210'
    role = 1
} | ConvertTo-Json

try {
    $response = Invoke-WebRequest -Uri $uri -Method POST -ContentType 'application/json' -Body $body -UseBasicParsing -TimeoutSec 10
    Write-Host "SUCCESS: Status $($response.StatusCode)"
    Write-Host $response.Content
} catch {
    Write-Host "FAILED: Status $($_.Exception.Response.StatusCode.Value__)"
    Write-Host $_.Exception.Message
}

