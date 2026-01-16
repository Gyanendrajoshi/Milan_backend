IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AppOptions]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[AppOptions](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [Category] [nvarchar](100) NOT NULL, -- 'SALES_PERSON', 'MACHINE', 'DEPARTMENT'
        [Value] [nvarchar](255) NOT NULL,
        [IsActive] [bit] NOT NULL DEFAULT(1),
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT(GETUTCDATE()),
        CONSTRAINT [PK_AppOptions] PRIMARY KEY CLUSTERED ([Id] ASC)
    )

    -- Index for faster category lookups
    CREATE NONCLUSTERED INDEX [IX_AppOptions_Category] ON [dbo].[AppOptions] ([Category] ASC);
END
GO
