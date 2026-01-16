-- =============================================
-- Milan ERP - GRN Module Database Script
-- Version: 1.0
-- Date: 2026-01-12
-- Description: Creates GRNs and GRNItems tables with indexes
-- =============================================

USE Milan_ERP;
GO

-- =============================================
-- Drop existing tables (if recreating)
-- =============================================
/*
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'GRNItems')
    DROP TABLE GRNItems;
GO

IF EXISTS (SELECT * FROM sys.tables WHERE name = 'GRNs')
    DROP TABLE GRNs;
GO
*/

-- =============================================
-- Create GRNs Table (Header)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'GRNs')
BEGIN
    CREATE TABLE GRNs (
        -- Primary Key
        Id INT IDENTITY(1,1) PRIMARY KEY,

        -- Multi-Tenancy
        TenantId INT NOT NULL,

        -- GRN Header Information
        GRNNumber NVARCHAR(50) NOT NULL,
        GRNDate DATETIME NOT NULL,

        -- Supplier Details
        SupplierId INT NOT NULL,
        SupplierName NVARCHAR(255) NOT NULL,

        -- Challan Details
        SupplierChallanNo NVARCHAR(100) NOT NULL,
        ChallanDate DATETIME NOT NULL,
        VehicleNo NVARCHAR(50) NULL,

        -- Quality Control
        QCReferenceNo NVARCHAR(50) NULL,
        ReceivedBy NVARCHAR(100) NULL,
        Remarks NVARCHAR(500) NULL,

        -- Status
        Status NVARCHAR(20) NOT NULL DEFAULT 'Draft',

        -- Audit Fields
        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME NOT NULL DEFAULT GETUTCDATE()
    );

    PRINT 'Table GRNs created successfully';
END
ELSE
BEGIN
    PRINT 'Table GRNs already exists';
END
GO

-- =============================================
-- Create GRNItems Table (Line Items)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'GRNItems')
BEGIN
    CREATE TABLE GRNItems (
        -- Primary Key
        Id INT IDENTITY(1,1) PRIMARY KEY,

        -- Foreign Key to GRN Header
        GRNId INT NOT NULL,

        -- Purchase Order Linkage
        POId INT NULL,
        POItemId INT NULL,

        -- Item Details
        ItemCode NVARCHAR(50) NOT NULL,
        ItemName NVARCHAR(255) NOT NULL,

        -- PO Reference (Denormalized for easy display)
        PONumber NVARCHAR(50) NULL,
        PODate DATETIME NULL,

        -- Ordered Quantity (from PO)
        OrderedQty DECIMAL(18,4) NOT NULL,
        UOM NVARCHAR(20) NOT NULL,

        -- Received Quantity
        ReceivedQty DECIMAL(18,4) NOT NULL,

        -- Roll Specifics (3-Unit System: RM, SqMtr, Kg)
        ReceivedRM DECIMAL(18,4) NULL,        -- Running Meter
        ReceivedSqMtr DECIMAL(18,4) NULL,     -- Square Meter
        ReceivedKg DECIMAL(18,4) NULL,        -- Weight in Kg

        -- Roll Specifications
        RollWidth DECIMAL(18,2) NULL,         -- mm
        RollGSM DECIMAL(18,2) NULL,           -- gsm

        -- Batch Tracking
        BatchNo NVARCHAR(100) NOT NULL,
        SupplierBatchNo NVARCHAR(100) NULL,
        ExpiryDate DATETIME NULL,

        -- Roll Count
        NoOfRolls INT NULL,

        -- Quality Control
        RejectedQty DECIMAL(18,4) NULL,
        AcceptedQty DECIMAL(18,4) NULL,
        Remarks NVARCHAR(500) NULL,

        -- Stock Tracking
        RemainingQty DECIMAL(18,4) NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Available',

        -- Foreign Key Constraint
        CONSTRAINT FK_GRNItems_GRNs FOREIGN KEY (GRNId)
            REFERENCES GRNs(Id) ON DELETE CASCADE
    );

    PRINT 'Table GRNItems created successfully';
END
ELSE
BEGIN
    PRINT 'Table GRNItems already exists';
END
GO

-- =============================================
-- Create Indexes for Performance
-- =============================================

-- Index on TenantId for multi-tenant queries
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_GRNs_TenantId' AND object_id = OBJECT_ID('GRNs'))
BEGIN
    CREATE INDEX IX_GRNs_TenantId ON GRNs(TenantId);
    PRINT 'Index IX_GRNs_TenantId created successfully';
END
ELSE
BEGIN
    PRINT 'Index IX_GRNs_TenantId already exists';
END
GO

-- Index on GRN Number for quick lookups
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_GRNs_GRNNumber' AND object_id = OBJECT_ID('GRNs'))
BEGIN
    CREATE INDEX IX_GRNs_GRNNumber ON GRNs(GRNNumber);
    PRINT 'Index IX_GRNs_GRNNumber created successfully';
END
ELSE
BEGIN
    PRINT 'Index IX_GRNs_GRNNumber already exists';
END
GO

-- Index on GRNId for item lookups
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_GRNItems_GRNId' AND object_id = OBJECT_ID('GRNItems'))
BEGIN
    CREATE INDEX IX_GRNItems_GRNId ON GRNItems(GRNId);
    PRINT 'Index IX_GRNItems_GRNId created successfully';
END
ELSE
BEGIN
    PRINT 'Index IX_GRNItems_GRNId already exists';
END
GO

-- Index on Batch Number for QR code scanning
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_GRNItems_BatchNo' AND object_id = OBJECT_ID('GRNItems'))
BEGIN
    CREATE INDEX IX_GRNItems_BatchNo ON GRNItems(BatchNo);
    PRINT 'Index IX_GRNItems_BatchNo created successfully';
END
ELSE
BEGIN
    PRINT 'Index IX_GRNItems_BatchNo already exists';
END
GO

-- =============================================
-- Verify Tables Created
-- =============================================
PRINT '-------------------------------------------';
PRINT 'Verification:';
PRINT '-------------------------------------------';

-- Check GRNs table
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'GRNs')
    PRINT '✓ GRNs table exists';
ELSE
    PRINT '✗ GRNs table NOT created';

-- Check GRNItems table
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'GRNItems')
    PRINT '✓ GRNItems table exists';
ELSE
    PRINT '✗ GRNItems table NOT created';

-- Show table structure
PRINT '';
PRINT 'GRNs table columns:';
SELECT
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'GRNs'
ORDER BY ORDINAL_POSITION;

PRINT '';
PRINT 'GRNItems table columns:';
SELECT
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'GRNItems'
ORDER BY ORDINAL_POSITION;

PRINT '';
PRINT 'Indexes:';
SELECT
    t.name AS TableName,
    i.name AS IndexName,
    i.type_desc AS IndexType
FROM sys.indexes i
INNER JOIN sys.tables t ON i.object_id = t.object_id
WHERE t.name IN ('GRNs', 'GRNItems')
AND i.name IS NOT NULL
ORDER BY t.name, i.name;

PRINT '';
PRINT '✓ GRN Module Database Setup Complete!';
PRINT '-------------------------------------------';
GO
