$uri = 'https://localhost:5001/api/auth/login'
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = { $true }
$body = '{"email":"testuser12345@example.com","password":"Password123"}'

try {
    $response = Invoke-WebRequest -Uri $uri -Method POST -ContentType 'application/json' -Body $body -UseBasicParsing -TimeoutSec 10
    Write-Host "SUCCESS: Status $($response.StatusCode)"
    Write-Host $response.Content
} catch {
    Write-Host "FAILED"
    if ($_.Exception.Response) {
        Write-Host "Status: $($_.Exception.Response.StatusCode.Value__)"
        $stream = $_.Exception.Response.GetResponseStream()
        $reader = New-Object System.IO.StreamReader($stream)
        Write-Host $reader.ReadToEnd()
    } else {
        Write-Host $_.Exception.Message
    }
}

