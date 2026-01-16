# Test Production Log API
$API_URL = "http://localhost:5005"

Write-Host "Testing Production Log API..." -ForegroundColor Cyan

# Step 1: Get a production entry
Write-Host "`n1. Fetching production entry for Job '29'..." -ForegroundColor Yellow
$getUrl = "$API_URL/api/production/find?jobId=29"
try {
    $entry = Invoke-RestMethod -Uri $getUrl -Method Get
    Write-Host "✓ Production Entry Found:" -ForegroundColor Green
    Write-Host "  ID: $($entry.id)"
    Write-Host "  JobId: $($entry.jobId)"
    Write-Host "  JobCardNo: $($entry.jobCardNo)"
    Write-Host "  Current Logs Count: $($entry.logs.Count)"
} catch {
    Write-Host "✗ Failed to fetch production entry" -ForegroundColor Red
    Write-Host $_.Exception.Message
    exit
}

# Step 2: Add a test log
Write-Host "`n2. Adding a test production log..." -ForegroundColor Yellow
$logPayload = @{
    ProductionEntryId = $entry.id
    Date = (Get-Date).ToString("yyyy-MM-ddTHH:mm:ss")
    OperationName = "Test Operation"
    MachineId = ""
    MachineName = "Test Machine"
    OperatorName = "Test Operator"
    QtyProduced = 100
    WastageQty = 5
    Unit = "Pcs"
    StartTime = ""
    EndTime = ""
    ProcessId = "test-process"
    ContentId = $null
    Remarks = "Test log from PowerShell"
    Status = "Completed"
} | ConvertTo-Json

Write-Host "Payload:" -ForegroundColor Gray
Write-Host $logPayload

try {
    $response = Invoke-RestMethod -Uri "$API_URL/api/production/log" -Method Post -Body $logPayload -ContentType "application/json"
    Write-Host "✓ Log Added Successfully! Log ID: $response" -ForegroundColor Green
} catch {
    Write-Host "✗ Failed to add log" -ForegroundColor Red
    Write-Host "Status Code: $($_.Exception.Response.StatusCode.value__)"
    Write-Host "Error: $($_.Exception.Message)"
    
    # Try to get detailed error
    $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
    $reader.BaseStream.Position = 0
    $reader.DiscardBufferedData()
    $responseBody = $reader.ReadToEnd()
    Write-Host "Response Body: $responseBody" -ForegroundColor Red
    exit
}

# Step 3: Verify in database
Write-Host "`n3. Fetching updated entry to verify..." -ForegroundColor Yellow
try {
    $updatedEntry = Invoke-RestMethod -Uri $getUrl -Method Get
    Write-Host "✓ Updated Logs Count: $($updatedEntry.logs.Count)" -ForegroundColor Green
    if ($updatedEntry.logs.Count -gt 0) {
        Write-Host "  Latest Log:" -ForegroundColor Cyan
        $latestLog = $updatedEntry.logs[-1]
        Write-Host "    Operation: $($latestLog.operationName)"
        Write-Host "    Qty: $($latestLog.qtyProduced)"
        Write-Host "    Wastage: $($latestLog.wastageQty)"
    }
} catch {
    Write-Host "✗ Failed to verify" -ForegroundColor Red
}

Write-Host "`n✓ Test Complete!" -ForegroundColor Green
