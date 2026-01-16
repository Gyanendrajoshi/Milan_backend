$ErrorActionPreference = "Stop"
$poId = 12
$baseUrl = "http://localhost:5005/api"
$poItemId = 17 # Hardcoded from previous debug validation

# 1. Fetch PO to get Item Details (Just for Initial Qty)
Write-Host "Fetching PO $poId..."
$po = Invoke-RestMethod -Method Get -Uri "$baseUrl/PurchaseOrders/$poId"
$initialReceived = 0

# Scan items for ID 17
foreach ($i in $po.items) {
    if ($i.poItemId -eq 17) { 
        $initialReceived = $i.receivedQty 
        $item = $i
    }
}

Write-Host "PO Item ID: $poItemId"
Write-Host "Initial Received Qty: $initialReceived"

# 2. Create GRN
$grnNumber = "TEST-GRN-" + (Get-Random -Minimum 1000 -Maximum 9999)
$payload = @{
    grnNumber = $grnNumber
    grnDate = (Get-Date).ToString("yyyy-MM-ddTHH:mm:ss")
    poId = $poId
    challanNo = "CH-TEST"
    challanDate = (Get-Date).ToString("yyyy-MM-ddTHH:mm:ss")
    supplierId = $po.supplierId
    receivedBy = "TestScript"
    items = @(
        @{
            poItemId = $poItemId
            itemCode = "RF00001"
            itemName = "SUP-BOPP-20 Premium"
            poNumber = $po.poNumber
            orderedQty = 20
            uom = "KG"
            receivedQty = 5
            acceptedQty = 5
            rejectedQty = 0
            batchNo = "$grnNumber-BATCH-1"
            warehouse = "Main"
            noOfRolls = 1
            rollWidth = 1200
            rollGSM = 240
        }
    )
}

$jsonPayload = $payload | ConvertTo-Json -Depth 5
# Write-Host "Payload: $jsonPayload"

try {
    $grn = Invoke-RestMethod -Method Post -Uri "$baseUrl/GRNs" -Body $jsonPayload -ContentType "application/json"
    Write-Host "GRN Created: $($grn.grnNumber)"
    Write-Host "GRN Item Roll Width: $($grn.items[0].rollWidth)"
}
catch {
    Write-Host "Error creating GRN: $_"
    # Write-Host "Response: $($_.Exception.Response.GetResponseStream() | %{ $_.ReadToEnd() })"
    exit 1
}

# 3. Verify PO Update
Start-Sleep -Seconds 2
$poUpdated = Invoke-RestMethod -Method Get -Uri "$baseUrl/PurchaseOrders/$poId"
$newReceived = 0
foreach ($i in $poUpdated.items) {
    if ($i.poItemId -eq 17) { $newReceived = $i.receivedQty }
}

Write-Host "New Received Qty: $newReceived"

if ($newReceived -gt $initialReceived) {
    Write-Host "SUCCESS: Received Qty updated!" -ForegroundColor Green
} else {
    Write-Host "FAILURE: Received Qty DID NOT update." -ForegroundColor Red
}
