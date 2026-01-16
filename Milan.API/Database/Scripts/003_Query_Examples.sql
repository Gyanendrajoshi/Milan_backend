-- =============================================
-- Milan ERP - GRN Module Query Examples
-- Version: 1.0
-- Date: 2026-01-12
-- Description: Useful queries for GRN data
-- =============================================

USE Milan_ERP;
GO

-- =============================================
-- Basic Queries
-- =============================================

-- 1. Get all GRNs with item count
SELECT
    g.Id,
    g.GRNNumber,
    CONVERT(VARCHAR, g.GRNDate, 120) AS GRNDate,
    g.SupplierName,
    g.Status,
    COUNT(gi.Id) AS ItemCount,
    SUM(gi.ReceivedQty) AS TotalReceivedQty,
    SUM(gi.RemainingQty) AS TotalRemainingQty
FROM GRNs g
LEFT JOIN GRNItems gi ON g.Id = gi.GRNId
WHERE g.TenantId = 1
GROUP BY g.Id, g.GRNNumber, g.GRNDate, g.SupplierName, g.Status
ORDER BY g.GRNDate DESC;
GO

-- 2. Get GRN with all items (full details)
SELECT
    g.Id AS GRNId,
    g.GRNNumber,
    CONVERT(VARCHAR, g.GRNDate, 120) AS GRNDate,
    g.SupplierName,
    g.SupplierChallanNo,
    g.Status AS GRNStatus,
    gi.Id AS ItemId,
    gi.ItemCode,
    gi.ItemName,
    gi.ReceivedQty,
    gi.UOM,
    gi.RemainingQty,
    gi.BatchNo,
    gi.Status AS ItemStatus
FROM GRNs g
INNER JOIN GRNItems gi ON g.Id = gi.GRNId
WHERE g.TenantId = 1
ORDER BY g.GRNDate DESC, gi.Id;
GO

-- 3. Get GRN by GRN Number
DECLARE @GRNNumber NVARCHAR(50) = 'GRN00001/25-26';

SELECT
    g.*,
    gi.Id AS ItemId,
    gi.ItemCode,
    gi.ItemName,
    gi.ReceivedQty,
    gi.RemainingQty,
    gi.BatchNo
FROM GRNs g
LEFT JOIN GRNItems gi ON g.Id = gi.GRNId
WHERE g.GRNNumber = @GRNNumber
  AND g.TenantId = 1;
GO

-- 4. Get item by Batch Number (QR Code Scan)
DECLARE @BatchNo NVARCHAR(100) = 'GRN00001/25-26-FLM001-1-01';

SELECT
    gi.*,
    g.GRNNumber,
    g.GRNDate,
    g.SupplierName
FROM GRNItems gi
INNER JOIN GRNs g ON gi.GRNId = g.Id
WHERE gi.BatchNo = @BatchNo
  AND g.TenantId = 1;
GO

-- =============================================
-- Stock Status Queries
-- =============================================

-- 5. Available stock summary (by item code)
SELECT
    gi.ItemCode,
    gi.ItemName,
    COUNT(*) AS TotalBatches,
    SUM(gi.ReceivedQty) AS TotalReceived,
    SUM(gi.RemainingQty) AS TotalAvailable,
    SUM(gi.ReceivedQty - ISNULL(gi.RemainingQty, 0)) AS TotalConsumed,
    gi.UOM
FROM GRNItems gi
INNER JOIN GRNs g ON gi.GRNId = g.Id
WHERE g.TenantId = 1
  AND gi.Status IN ('Available', 'Partially Issued')
GROUP BY gi.ItemCode, gi.ItemName, gi.UOM
ORDER BY gi.ItemCode;
GO

-- 6. Low stock items (RemainingQty < 20% of ReceivedQty)
SELECT
    g.GRNNumber,
    gi.ItemCode,
    gi.ItemName,
    gi.BatchNo,
    gi.ReceivedQty,
    gi.RemainingQty,
    CAST((gi.RemainingQty * 100.0 / gi.ReceivedQty) AS DECIMAL(5,2)) AS StockPercentage,
    gi.Status
FROM GRNItems gi
INNER JOIN GRNs g ON gi.GRNId = g.Id
WHERE g.TenantId = 1
  AND gi.RemainingQty < (gi.ReceivedQty * 0.2)
  AND gi.Status != 'Consumed'
ORDER BY StockPercentage ASC;
GO

-- 7. Consumed items
SELECT
    g.GRNNumber,
    CONVERT(VARCHAR, g.GRNDate, 120) AS GRNDate,
    gi.ItemCode,
    gi.ItemName,
    gi.BatchNo,
    gi.ReceivedQty,
    gi.RemainingQty,
    gi.Status
FROM GRNItems gi
INNER JOIN GRNs g ON gi.GRNId = g.Id
WHERE g.TenantId = 1
  AND gi.Status = 'Consumed'
ORDER BY g.GRNDate DESC;
GO

-- =============================================
-- Supplier Analysis Queries
-- =============================================

-- 8. Supplier-wise GRN summary
SELECT
    g.SupplierName,
    COUNT(DISTINCT g.Id) AS TotalGRNs,
    COUNT(gi.Id) AS TotalItems,
    SUM(gi.ReceivedQty) AS TotalReceivedQty,
    MIN(g.GRNDate) AS FirstGRNDate,
    MAX(g.GRNDate) AS LastGRNDate
FROM GRNs g
LEFT JOIN GRNItems gi ON g.Id = gi.GRNId
WHERE g.TenantId = 1
GROUP BY g.SupplierName
ORDER BY TotalGRNs DESC;
GO

-- 9. Item-wise supplier comparison
SELECT
    gi.ItemCode,
    gi.ItemName,
    g.SupplierName,
    COUNT(*) AS TimesSupplied,
    SUM(gi.ReceivedQty) AS TotalQty,
    AVG(gi.ReceivedQty) AS AvgQtyPerGRN
FROM GRNItems gi
INNER JOIN GRNs g ON gi.GRNId = g.Id
WHERE g.TenantId = 1
GROUP BY gi.ItemCode, gi.ItemName, g.SupplierName
ORDER BY gi.ItemCode, TotalQty DESC;
GO

-- =============================================
-- Date Range Queries
-- =============================================

-- 10. GRNs in date range
DECLARE @StartDate DATETIME = '2026-01-01';
DECLARE @EndDate DATETIME = '2026-01-31';

SELECT
    g.GRNNumber,
    CONVERT(VARCHAR, g.GRNDate, 120) AS GRNDate,
    g.SupplierName,
    COUNT(gi.Id) AS Items,
    SUM(gi.ReceivedQty) AS TotalQty
FROM GRNs g
LEFT JOIN GRNItems gi ON g.Id = gi.GRNId
WHERE g.TenantId = 1
  AND g.GRNDate BETWEEN @StartDate AND @EndDate
GROUP BY g.GRNNumber, g.GRNDate, g.SupplierName
ORDER BY g.GRNDate DESC;
GO

-- 11. Monthly GRN summary
SELECT
    YEAR(g.GRNDate) AS Year,
    MONTH(g.GRNDate) AS Month,
    DATENAME(MONTH, g.GRNDate) AS MonthName,
    COUNT(DISTINCT g.Id) AS TotalGRNs,
    COUNT(gi.Id) AS TotalItems,
    SUM(gi.ReceivedQty) AS TotalReceivedQty
FROM GRNs g
LEFT JOIN GRNItems gi ON g.Id = gi.GRNId
WHERE g.TenantId = 1
GROUP BY YEAR(g.GRNDate), MONTH(g.GRNDate), DATENAME(MONTH, g.GRNDate)
ORDER BY Year DESC, Month DESC;
GO

-- =============================================
-- Expiry Tracking Queries
-- =============================================

-- 12. Items expiring soon (within 30 days)
SELECT
    g.GRNNumber,
    gi.ItemCode,
    gi.ItemName,
    gi.BatchNo,
    gi.RemainingQty,
    CONVERT(VARCHAR, gi.ExpiryDate, 120) AS ExpiryDate,
    DATEDIFF(DAY, GETDATE(), gi.ExpiryDate) AS DaysToExpiry
FROM GRNItems gi
INNER JOIN GRNs g ON gi.GRNId = g.Id
WHERE g.TenantId = 1
  AND gi.ExpiryDate IS NOT NULL
  AND gi.ExpiryDate BETWEEN GETDATE() AND DATEADD(DAY, 30, GETDATE())
  AND gi.Status != 'Consumed'
ORDER BY gi.ExpiryDate ASC;
GO

-- 13. Expired items still in stock
SELECT
    g.GRNNumber,
    gi.ItemCode,
    gi.ItemName,
    gi.BatchNo,
    gi.RemainingQty,
    CONVERT(VARCHAR, gi.ExpiryDate, 120) AS ExpiryDate,
    DATEDIFF(DAY, gi.ExpiryDate, GETDATE()) AS DaysExpired
FROM GRNItems gi
INNER JOIN GRNs g ON gi.GRNId = g.Id
WHERE g.TenantId = 1
  AND gi.ExpiryDate < GETDATE()
  AND gi.RemainingQty > 0
ORDER BY gi.ExpiryDate ASC;
GO

-- =============================================
-- Update Operations Examples
-- =============================================

-- 14. Update stock (deduct quantity) - Material Issue
-- Example: Issue 100 Kg from item ID 1
/*
DECLARE @ItemId INT = 1;
DECLARE @QtyDeducted DECIMAL(18,4) = 100.00;

UPDATE GRNItems
SET
    RemainingQty = RemainingQty - @QtyDeducted,
    Status = CASE
        WHEN (RemainingQty - @QtyDeducted) <= 0 THEN 'Consumed'
        WHEN (RemainingQty - @QtyDeducted) < ReceivedQty THEN 'Partially Issued'
        ELSE Status
    END
WHERE Id = @ItemId;

SELECT * FROM GRNItems WHERE Id = @ItemId;
*/

-- 15. Restore stock (add back quantity) - Reverse Issue
/*
DECLARE @ItemId INT = 1;
DECLARE @QtyRestored DECIMAL(18,4) = 100.00;

UPDATE GRNItems
SET
    RemainingQty = RemainingQty + @QtyRestored,
    Status = CASE
        WHEN (RemainingQty + @QtyRestored) >= ReceivedQty THEN 'Available'
        WHEN (RemainingQty + @QtyRestored) > 0 THEN 'Partially Issued'
        ELSE Status
    END
WHERE Id = @ItemId;

SELECT * FROM GRNItems WHERE Id = @ItemId;
*/

-- =============================================
-- FIFO Query (First In, First Out)
-- =============================================

-- 16. Get FIFO batches for issuing material
DECLARE @ItemCodeFIFO NVARCHAR(50) = 'FLM001';
DECLARE @RequiredQty DECIMAL(18,4) = 500.00;

SELECT
    gi.Id,
    gi.BatchNo,
    g.GRNDate,
    gi.RemainingQty,
    gi.RollWidth,
    gi.RollGSM,
    -- Calculate cumulative quantity
    SUM(gi.RemainingQty) OVER (
        ORDER BY g.GRNDate, gi.Id
        ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
    ) AS CumulativeQty
FROM GRNItems gi
INNER JOIN GRNs g ON gi.GRNId = g.Id
WHERE g.TenantId = 1
  AND gi.ItemCode = @ItemCodeFIFO
  AND gi.RemainingQty > 0
  AND gi.Status IN ('Available', 'Partially Issued')
ORDER BY g.GRNDate ASC, gi.Id ASC;
GO

PRINT '✓ Query Examples Executed Successfully!';
PRINT 'Note: Commented queries (14, 15) require manual parameter adjustment';
GO
