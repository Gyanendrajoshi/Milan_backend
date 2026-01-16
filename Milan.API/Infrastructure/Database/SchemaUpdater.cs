using Dapper;
using System.Data;

namespace Milan.API.Infrastructure.Database
{
    public static class SchemaUpdater
    {
        public static void EnsureSchema(string connectionString)
        {
            using var connection = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
            connection.Open();

            var sql = @"
                -- Create GRNs table if not exists
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'GRNs')
                BEGIN
                    CREATE TABLE GRNs (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        TenantId INT NOT NULL,
                        GRNNumber NVARCHAR(50) NOT NULL,
                        GRNDate DATETIME NOT NULL,
                        SupplierId INT NOT NULL,
                        SupplierName NVARCHAR(255) NOT NULL,
                        SupplierChallanNo NVARCHAR(100) NOT NULL,
                        ChallanDate DATETIME NOT NULL,
                        VehicleNo NVARCHAR(50),
                        QCReferenceNo NVARCHAR(50),
                        ReceivedBy NVARCHAR(100),
                        Remarks NVARCHAR(500),
                        Status NVARCHAR(20) NOT NULL DEFAULT 'Draft',
                        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),
                        UpdatedAt DATETIME NOT NULL DEFAULT GETUTCDATE()
                    );
                    CREATE INDEX IX_GRNs_TenantId ON GRNs(TenantId);
                    CREATE INDEX IX_GRNs_GRNNumber ON GRNs(GRNNumber);
                END

                -- Create GRNItems table if not exists
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'GRNItems')
                BEGIN
                    CREATE TABLE GRNItems (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        GRNId INT NOT NULL,
                        POId INT,
                        POItemId INT,
                        ItemCode NVARCHAR(50) NOT NULL,
                        ItemName NVARCHAR(255) NOT NULL,
                        PONumber NVARCHAR(50),
                        PODate DATETIME,
                        OrderedQty DECIMAL(18,4) NOT NULL,
                        UOM NVARCHAR(20) NOT NULL,
                        ReceivedQty DECIMAL(18,4) NOT NULL,
                        ReceivedRM DECIMAL(18,4),
                        ReceivedSqMtr DECIMAL(18,4),
                        ReceivedKg DECIMAL(18,4),
                        RollWidth DECIMAL(18,2),
                        RollGSM DECIMAL(18,2),
                        BatchNo NVARCHAR(100) NOT NULL,
                        SupplierBatchNo NVARCHAR(100),
                        ExpiryDate DATETIME,
                        NoOfRolls INT,
                        RejectedQty DECIMAL(18,4),
                        AcceptedQty DECIMAL(18,4),
                        Remarks NVARCHAR(500),
                        RemainingQty DECIMAL(18,4),
                        Status NVARCHAR(20) NOT NULL DEFAULT 'Available',
                        FOREIGN KEY (GRNId) REFERENCES GRNs(Id) ON DELETE CASCADE
                    );
                    CREATE INDEX IX_GRNItems_GRNId ON GRNItems(GRNId);
                    CREATE INDEX IX_GRNItems_BatchNo ON GRNItems(BatchNo);
                END

                -- Create MaterialIssues table if not exists
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'MaterialIssues')
                BEGIN
                    CREATE TABLE MaterialIssues (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        TenantId INT NOT NULL,
                        IssueDate DATETIME NOT NULL,
                        IssueType NVARCHAR(20) NOT NULL,
                        JobId NVARCHAR(50),
                        JobCardNo NVARCHAR(50),
                        Department NVARCHAR(100),
                        IssuedBy NVARCHAR(100) NOT NULL,
                        Status NVARCHAR(20) NOT NULL DEFAULT 'Issued',
                        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE(),
                        UpdatedAt DATETIME NOT NULL DEFAULT GETUTCDATE()
                    );
                    CREATE INDEX IX_MaterialIssues_TenantId ON MaterialIssues(TenantId);
                    CREATE INDEX IX_MaterialIssues_IssueDate ON MaterialIssues(IssueDate);
                END

                -- Create MaterialIssueItems table if not exists
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'MaterialIssueItems')
                BEGIN
                    CREATE TABLE MaterialIssueItems (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        MaterialIssueId INT NOT NULL,
                        GRNItemId INT NOT NULL,
                        ItemCode NVARCHAR(50) NOT NULL,
                        ItemName NVARCHAR(255) NOT NULL,
                        BatchNo NVARCHAR(100) NOT NULL,
                        IssuedQty DECIMAL(18,4) NOT NULL,
                        UOM NVARCHAR(20) NOT NULL,
                        RollWidth DECIMAL(18,2),
                        RollGSM DECIMAL(18,2),
                        Remark NVARCHAR(500),
                        FOREIGN KEY (MaterialIssueId) REFERENCES MaterialIssues(Id) ON DELETE CASCADE
                    );
                    CREATE INDEX IX_MaterialIssueItems_MaterialIssueId ON MaterialIssueItems(MaterialIssueId);
                    CREATE INDEX IX_MaterialIssueItems_GRNItemId ON MaterialIssueItems(GRNItemId);
                END

                -- Create MaterialReturns table if not exists
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'MaterialReturns')
                BEGIN
                    CREATE TABLE MaterialReturns (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        TenantId INT NOT NULL,
                        ReturnDate DATETIME NOT NULL,
                        IssueId INT NOT NULL,
                        ReturnedBy NVARCHAR(100) NOT NULL,
                        Remarks NVARCHAR(500),
                        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE()
                    );
                    CREATE INDEX IX_MaterialReturns_TenantId ON MaterialReturns(TenantId);
                    CREATE INDEX IX_MaterialReturns_IssueId ON MaterialReturns(IssueId);
                END

                -- Create MaterialReturnItems table if not exists
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'MaterialReturnItems')
                BEGIN
                    CREATE TABLE MaterialReturnItems (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        MaterialReturnId INT NOT NULL,
                        GRNItemId INT NOT NULL,
                        ReturnedQty DECIMAL(18,4) NOT NULL,
                        QualityStatus NVARCHAR(20) NOT NULL,
                        ReturnReason NVARCHAR(255) NOT NULL,
                        Remark NVARCHAR(500),
                        FOREIGN KEY (MaterialReturnId) REFERENCES MaterialReturns(Id) ON DELETE CASCADE
                    );
                    CREATE INDEX IX_MaterialReturnItems_MaterialReturnId ON MaterialReturnItems(MaterialReturnId);
                    CREATE INDEX IX_MaterialReturnItems_GRNItemId ON MaterialReturnItems(GRNItemId);
                END

                -- Existing schema updates
                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'EstimationProcessCosts')
                BEGIN
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[EstimationProcessCosts]') AND name = 'BaseRate')
                    BEGIN
                        ALTER TABLE EstimationProcessCosts ADD BaseRate DECIMAL(18,2) DEFAULT 0;
                    END

                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[EstimationProcessCosts]') AND name = 'ExtraColorRate')
                    BEGIN
                        ALTER TABLE EstimationProcessCosts ADD ExtraColorRate DECIMAL(18,2) DEFAULT 0;
                    END

                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[EstimationProcessCosts]') AND name = 'BackPrintingRate')
                    BEGIN
                        ALTER TABLE EstimationProcessCosts ADD BackPrintingRate DECIMAL(18,2) DEFAULT 0;
                    END

                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[EstimationProcessCosts]') AND name = 'DebugInfo')
                    BEGIN
                        ALTER TABLE EstimationProcessCosts ADD DebugInfo NVARCHAR(MAX);
                    END
                END


                IF EXISTS (SELECT * FROM sys.tables WHERE name = 'EstimationDetails')
                BEGIN
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[EstimationDetails]') AND name = 'ToolTeeth') ALTER TABLE EstimationDetails ADD ToolTeeth INT;
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[EstimationDetails]') AND name = 'ToolCircumferenceMM') ALTER TABLE EstimationDetails ADD ToolCircumferenceMM FLOAT;
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[EstimationDetails]') AND name = 'ToolCircumferenceInch') ALTER TABLE EstimationDetails ADD ToolCircumferenceInch FLOAT;

                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[EstimationDetails]') AND name = 'RollWidthMM') ALTER TABLE EstimationDetails ADD RollWidthMM FLOAT;
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[EstimationDetails]') AND name = 'RollTotalGSM') ALTER TABLE EstimationDetails ADD RollTotalGSM FLOAT;
                END

                -- Production Entries
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ProductionEntries')
                BEGIN
                    CREATE TABLE ProductionEntries (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        JobId NVARCHAR(50) NOT NULL,
                        JobCardNo NVARCHAR(50) NOT NULL,
                        JobName NVARCHAR(255),
                        ClientName NVARCHAR(255),
                        OrderQty DECIMAL(18, 2),
                        DeliveryDate NVARCHAR(50),
                        Status NVARCHAR(50) DEFAULT 'Pending',
                        TotalProduced DECIMAL(18, 2) DEFAULT 0,
                        TotalWastage DECIMAL(18, 2) DEFAULT 0,
                        CreatedAt DATETIME DEFAULT GETDATE(),
                        UpdatedAt DATETIME DEFAULT GETDATE()
                    );
                END

                -- Production Logs
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ProductionLogs')
                BEGIN
                    CREATE TABLE ProductionLogs (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        ProductionEntryId INT FOREIGN KEY REFERENCES ProductionEntries(Id) ON DELETE CASCADE,
                        Date DATETIME NOT NULL,
                        OperationName NVARCHAR(100),
                        MachineId NVARCHAR(50),
                        MachineName NVARCHAR(100),
                        OperatorName NVARCHAR(100),
                        QtyProduced DECIMAL(18, 2),
                        WastageQty DECIMAL(18, 2),
                        Unit NVARCHAR(20),
                        StartTime NVARCHAR(50),
                        EndTime NVARCHAR(50),
                        ProcessId NVARCHAR(50),
                        ContentId INT,
                        Remarks NVARCHAR(MAX),
                        Status NVARCHAR(50),
                        CreatedAt DATETIME DEFAULT GETDATE()
                    );
                END

                -- Dispatch Entries
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DispatchEntries')
                BEGIN
                    CREATE TABLE DispatchEntries (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        ChallanNo NVARCHAR(50) NOT NULL,
                        Date DATETIME NOT NULL,
                        VehicleNo NVARCHAR(50),
                        DriverName NVARCHAR(100),
                        Remarks NVARCHAR(MAX),
                        Status NVARCHAR(50),
                        CreatedAt DATETIME DEFAULT GETDATE()
                    );
                END

                -- Dispatch Items
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DispatchItems')
                BEGIN
                    CREATE TABLE DispatchItems (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        DispatchEntryId INT FOREIGN KEY REFERENCES DispatchEntries(Id) ON DELETE CASCADE,
                        JobId NVARCHAR(50) NOT NULL,
                        JobCardNo NVARCHAR(50),
                        JobName NVARCHAR(255),
                        ClientName NVARCHAR(255),
                        OrderQty DECIMAL(18, 2),
                        DispatchQty DECIMAL(18, 2)
                    );
                END

                -- Material Consumptions
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'MaterialConsumptions')
                BEGIN
                    CREATE TABLE MaterialConsumptions (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        Date DATETIME NOT NULL,
                        JobId NVARCHAR(50),
                        JobCardNo NVARCHAR(50),
                        Department NVARCHAR(100),
                        CreatedAt DATETIME DEFAULT GETDATE()
                    );
                END

                -- Material Consumption Items
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'MaterialConsumptionItems')
                BEGIN
                    CREATE TABLE MaterialConsumptionItems (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        MaterialConsumptionId INT FOREIGN KEY REFERENCES MaterialConsumptions(Id) ON DELETE CASCADE,
                        IssueItemId NVARCHAR(50), 
                        ItemCode NVARCHAR(50),
                        BatchNo NVARCHAR(50),
                        ConsumedQty DECIMAL(18, 2),
                        UOM NVARCHAR(20),
                        Remarks NVARCHAR(MAX)
                    );
                END
            ";

            // App Options Table
            sql += @"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AppOptions')
                BEGIN
                    CREATE TABLE AppOptions(
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        TenantId INT NOT NULL DEFAULT 1,
                        Category NVARCHAR(100) NOT NULL,
                        Value NVARCHAR(255) NOT NULL,
                        IsActive BIT NOT NULL DEFAULT 1,
                        CreatedAt DATETIME2(7) NOT NULL DEFAULT GETUTCDATE()
                    );
                    CREATE INDEX IX_AppOptions_Category ON AppOptions(Category);
                    CREATE INDEX IX_AppOptions_TenantId ON AppOptions(TenantId);
                END
            ";

            // Temporary script injection (Fixes for existing tables)
            sql += @"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ProductionEntries')
                BEGIN
                    ALTER TABLE ProductionEntries ALTER COLUMN JobId NVARCHAR(50);
                END

                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'DispatchItems')
                BEGIN
                    ALTER TABLE DispatchItems ALTER COLUMN JobId NVARCHAR(50);
                END

                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'MaterialConsumptions')
                BEGIN
                    ALTER TABLE MaterialConsumptions ALTER COLUMN JobId NVARCHAR(50);
                END
            ";

            connection.Execute(sql);
        }
    }
}
