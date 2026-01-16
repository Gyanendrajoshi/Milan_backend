
# Test Inventory API
$baseUrl = "http://localhost:5005/api"

# 1. Get Stock
Write-Host "Fetching Stock..."
$stock = Invoke-RestMethod -Uri "$baseUrl/stock" -Method Get
if ($stock.Count -eq 0) {
    Write-Host "No Stock Found. Create a GRN first." -ForegroundColor Yellow
} else {
    $item = $stock[0]
    Write-Host "Found Stock Item: $($item.itemName) (Qty: $($item.remainingQty))" -ForegroundColor Green
    $grnItemId = $item.id
    $batchNo = $item.batchNo
    
    # 2. Issue Material
    Write-Host "Issuing Material..."
    $issuePayload = @{
        issueDate = (Get-Date).ToString("yyyy-MM-ddTHH:mm:ss")
        issueType = "DEPT"
        department = "Printing"
        issuedBy = "Tester"
        items = @(
            @{
                grnItemId = $grnItemId
                itemCode = $item.itemCode
                itemName = $item.itemName
                batchNo = $batchNo
                issuedQty = 1
                uom = $item.uom
                remark = "Test Issue"
            }
        )
    }
    
    try {
        $issueId = Invoke-RestMethod -Uri "$baseUrl/inventory/issue" -Method Post -Body ($issuePayload | ConvertTo-Json -Depth 5) -ContentType "application/json"
        Write-Host "Issue Created: $issueId" -ForegroundColor Green
        
        # Verify Stock Reduction
        $stockAfter = Invoke-RestMethod -Uri "$baseUrl/stock" -Method Get
        $itemAfter = $stockAfter | Where-Object { $_.id -eq $grnItemId }
        Write-Host "New Stock Qty: $($itemAfter.remainingQty)"
        
        # 3. Return Material
        Write-Host "Returning Material..."
        $returnPayload = @{
            returnDate = (Get-Date).ToString("yyyy-MM-ddTHH:mm:ss")
            issueId = $issueId
            returnedBy = "Tester"
            items = @(
                @{
                    grnItemId = $grnItemId
                    returnedQty = 1
                    qualityStatus = "OK"
                    returnReason = "Excess"
                    remark = "Test Return"
                }
            )
        }
        
        $returnId = Invoke-RestMethod -Uri "$baseUrl/inventory/return" -Method Post -Body ($returnPayload | ConvertTo-Json -Depth 5) -ContentType "application/json"
        Write-Host "Return Created: $returnId.id" -ForegroundColor Green
         # Note: Controller returns {id: int} object?
         # InventoryController.CreateReturn returns Ok(new { id }).
         
        # Verify Stock Restoration
        $stockFinal = Invoke-RestMethod -Uri "$baseUrl/stock" -Method Get
        $itemFinal = $stockFinal | Where-Object { $_.id -eq $grnItemId }
        Write-Host "Final Stock Qty: $($itemFinal.remainingQty)"
        
    } catch {
        Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
        Write-Host "Response: $($_.ErrorDetails.Message)" -ForegroundColor Red
    }
}
