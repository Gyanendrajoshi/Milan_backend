
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ProductionEntries' AND xtype='U')
BEGIN
    CREATE TABLE ProductionEntries (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        JobId INT NOT NULL,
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

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ProductionLogs' AND xtype='U')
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
        StartTime NVARCHAR(50), -- Keeping as string/varchar to match current flexible frontend usage or reliable ISO
        EndTime NVARCHAR(50),
        ProcessId NVARCHAR(50),
        ContentId INT,
        Remarks NVARCHAR(MAX),
        Status NVARCHAR(50),
        CreatedAt DATETIME DEFAULT GETDATE()
    );
END

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='DispatchEntries' AND xtype='U')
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

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='DispatchItems' AND xtype='U')
BEGIN
    CREATE TABLE DispatchItems (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        DispatchEntryId INT FOREIGN KEY REFERENCES DispatchEntries(Id) ON DELETE CASCADE,
        JobId INT NOT NULL,
        JobCardNo NVARCHAR(50),
        JobName NVARCHAR(255),
        ClientName NVARCHAR(255),
        OrderQty DECIMAL(18, 2),
        DispatchQty DECIMAL(18, 2)
    );
END

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='MaterialConsumptions' AND xtype='U')
BEGIN
    CREATE TABLE MaterialConsumptions (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Date DATETIME NOT NULL,
        JobId INT,
        JobCardNo NVARCHAR(50),
        Department NVARCHAR(100),
        CreatedAt DATETIME DEFAULT GETDATE()
    );
END

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='MaterialConsumptionItems' AND xtype='U')
BEGIN
    CREATE TABLE MaterialConsumptionItems (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        MaterialConsumptionId INT FOREIGN KEY REFERENCES MaterialConsumptions(Id) ON DELETE CASCADE,
        IssueItemId NVARCHAR(50), -- Pseudo-link to MaterialIssueItems
        ItemCode NVARCHAR(50),
        BatchNo NVARCHAR(50),
        ConsumedQty DECIMAL(18, 2),
        UOM NVARCHAR(20),
        Remarks NVARCHAR(MAX)
    );
END
