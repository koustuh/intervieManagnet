Write-Host "Checking processes..."
Get-Process dotnet -ErrorAction SilentlyContinue | Select-Object Id,ProcessName

try {
    $r = Invoke-WebRequest -Uri 'http://localhost:5000/api/auth/login' -Method POST -Body '{"email":"x","password":"x"}' -ContentType 'application/json' -UseBasicParsing -TimeoutSec 5
    Write-Host "HTTP 5000: Responding (status $($r.StatusCode))"
} catch {
    if ($_.Exception.Response) {
        Write-Host "HTTP 5000: Responding (status $($_.Exception.Response.StatusCode.Value__))"
    } else {
        Write-Host "HTTP 5000: Not ready - $($_.Exception.Message)"
    }
}

try {
    [System.Net.ServicePointManager]::ServerCertificateValidationCallback = { $true }
    $r = Invoke-WebRequest -Uri 'https://localhost:5001/api/auth/login' -Method POST -Body '{"email":"x","password":"x"}' -ContentType 'application/json' -UseBasicParsing -TimeoutSec 5
    Write-Host "HTTPS 5001: Responding (status $($r.StatusCode))"
} catch {
    if ($_.Exception.Response) {
        Write-Host "HTTPS 5001: Responding (status $($_.Exception.Response.StatusCode.Value__))"
    } else {
        Write-Host "HTTPS 5001: Not ready - $($_.Exception.Message)"
    }
}

