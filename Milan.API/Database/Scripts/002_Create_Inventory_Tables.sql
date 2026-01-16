
-- Material Issues Table (Header)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MaterialIssues]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[MaterialIssues](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL DEFAULT(1),
        [IssueDate] [datetime2](7) NOT NULL,
        [IssueType] [nvarchar](50) NOT NULL, -- 'JOB' or 'DEPT'
        [JobId] [nvarchar](50) NULL, -- FK to Estimation (String ID in frontend)
        [JobCardNo] [nvarchar](100) NULL,
        [Department] [nvarchar](100) NULL,
        [IssuedBy] [nvarchar](100) NOT NULL,
        [Status] [nvarchar](50) NOT NULL DEFAULT('Issued'),
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT(GETUTCDATE()),
        [UpdatedAt] [datetime2](7) NOT NULL DEFAULT(GETUTCDATE()),
        CONSTRAINT [PK_MaterialIssues] PRIMARY KEY CLUSTERED ([Id] ASC)
    )
END
GO

-- Material Issue Items Table (Details)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MaterialIssueItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[MaterialIssueItems](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [MaterialIssueId] [int] NOT NULL,
        [GRNItemId] [int] NOT NULL, -- FK to Stock
        [ItemCode] [nvarchar](50) NOT NULL,
        [ItemName] [nvarchar](200) NOT NULL,
        [BatchNo] [nvarchar](100) NOT NULL,
        [IssuedQty] [decimal](18, 4) NOT NULL,
        [UOM] [nvarchar](20) NOT NULL,
        [RollWidth] [decimal](18, 2) NULL,
        [RollGSM] [decimal](18, 2) NULL,
        [Remark] [nvarchar](500) NULL,
        CONSTRAINT [PK_MaterialIssueItems] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_MaterialIssueItems_MaterialIssues] FOREIGN KEY([MaterialIssueId]) REFERENCES [dbo].[MaterialIssues] ([Id]) ON DELETE CASCADE
    )
END
GO

-- Material Returns Table (Header)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MaterialReturns]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[MaterialReturns](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [TenantId] [int] NOT NULL DEFAULT(1),
        [ReturnDate] [datetime2](7) NOT NULL,
        [IssueId] [int] NOT NULL, -- Link to Issue
        [ReturnedBy] [nvarchar](100) NOT NULL,
        [Remarks] [nvarchar](500) NULL,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT(GETUTCDATE()),
        CONSTRAINT [PK_MaterialReturns] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_MaterialReturns_MaterialIssues] FOREIGN KEY([IssueId]) REFERENCES [dbo].[MaterialIssues] ([Id])
    )
END
GO

-- Material Return Items Table (Details)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MaterialReturnItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[MaterialReturnItems](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [MaterialReturnId] [int] NOT NULL,
        [GRNItemId] [int] NOT NULL,
        [ReturnedQty] [decimal](18, 4) NOT NULL,
        [QualityStatus] [nvarchar](50) NOT NULL, -- 'OK', 'DAMAGED'
        [ReturnReason] [nvarchar](100) NOT NULL,
        [Remark] [nvarchar](500) NULL,
        CONSTRAINT [PK_MaterialReturnItems] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_MaterialReturnItems_MaterialReturns] FOREIGN KEY([MaterialReturnId]) REFERENCES [dbo].[MaterialReturns] ([Id]) ON DELETE CASCADE
    )
END
GO
