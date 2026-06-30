-- Script to create NLog table in a separate logging database
-- Run this script on your SQL Server to create the logging database and table

-- Create the logging database if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'Tpgm_Logs')
BEGIN
    CREATE DATABASE Tpgm_Logs;
END
GO

USE Tpgm_Logs;
GO

-- Create the NLog table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Logs]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Logs] (
        [Id] [bigint] IDENTITY(1,1) NOT NULL,
        [Application] [nvarchar](50) NULL,
        [Logged] [datetime] NOT NULL,
        [Level] [nvarchar](50) NOT NULL,
        [Message] [nvarchar](max) NOT NULL,
        [Logger] [nvarchar](250) NULL,
        [Callsite] [nvarchar](max) NULL,
        [Exception] [nvarchar](max) NULL,
        [Properties] [nvarchar](max) NULL,
        [MachineName] [nvarchar](50) NULL,
        [UserName] [nvarchar](50) NULL,
        [Thread] [nvarchar](50) NULL,
        [RequestUrl] [nvarchar](500) NULL,
        [RequestMethod] [nvarchar](10) NULL,
        [RequestIp] [nvarchar](50) NULL,
        [UserAgent] [nvarchar](500) NULL,
        CONSTRAINT [PK_Logs] PRIMARY KEY CLUSTERED ([Id] ASC)
            WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
    
    -- Create index on Logged column for better query performance
    CREATE NONCLUSTERED INDEX [IX_Logs_Logged] ON [dbo].[Logs]
    (
        [Logged] DESC
    ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY];
    
    -- Create index on Level column
    CREATE NONCLUSTERED INDEX [IX_Logs_Level] ON [dbo].[Logs]
    (
        [Level] ASC
    ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY];
    
    -- Create index on Logger column
    CREATE NONCLUSTERED INDEX [IX_Logs_Logger] ON [dbo].[Logs]
    (
        [Logger] ASC
    ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY];
END
GO

