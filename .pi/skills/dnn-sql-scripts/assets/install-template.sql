/************************************************************/
/*****              SqlDataProvider                     *****/
/*****                                                  *****/
/***** Note: To manually execute this script you must   *****/
/*****       perform a search and replace operation     *****/
/*****       for {databaseOwner} and {objectQualifier}  *****/
/************************************************************/

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

/* Table: create only when missing */
IF OBJECT_ID(N'{databaseOwner}[{objectQualifier}prefix_Item]', N'U') IS NULL
BEGIN
    CREATE TABLE {databaseOwner}[{objectQualifier}prefix_Item]
    (
        [ItemId]       INT IDENTITY(1,1) NOT NULL,
        [PortalId]     INT               NOT NULL,
        [Name]         NVARCHAR(200)     NOT NULL,
        [CreatedOnUtc] DATETIME2         NOT NULL,
        CONSTRAINT [PK_{objectQualifier}prefix_Item] PRIMARY KEY CLUSTERED ([ItemId])
    );
END
GO

/* Column added in a later version: guard on existence */
IF COL_LENGTH(N'{databaseOwner}[{objectQualifier}prefix_Item]', N'Description') IS NULL
BEGIN
    ALTER TABLE {databaseOwner}[{objectQualifier}prefix_Item] ADD [Description] NVARCHAR(MAX) NULL;
END
GO

/* Index: guard on existence */
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = N'IX_{objectQualifier}prefix_Item_PortalId'
                 AND object_id = OBJECT_ID(N'{databaseOwner}[{objectQualifier}prefix_Item]'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_{objectQualifier}prefix_Item_PortalId]
        ON {databaseOwner}[{objectQualifier}prefix_Item] ([PortalId]);
END
GO

/* Procedure: CREATE OR ALTER is rerunnable */
CREATE OR ALTER PROCEDURE {databaseOwner}[{objectQualifier}prefix_GetItemsByPortal]
    @PortalId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [ItemId], [PortalId], [Name], [Description], [CreatedOnUtc]
    FROM {databaseOwner}[{objectQualifier}prefix_Item]
    WHERE [PortalId] = @PortalId;
END
GO
