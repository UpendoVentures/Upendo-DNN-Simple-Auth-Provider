/************************************************************/
/*****              SqlDataProvider (Uninstall)         *****/
/*****                                                  *****/
/***** Note: To manually execute this script you must   *****/
/*****       perform a search and replace operation     *****/
/*****       for {databaseOwner} and {objectQualifier}  *****/
/************************************************************/

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

/* 1. Scheduled tasks registered by this module */
DELETE FROM {databaseOwner}[{objectQualifier}Schedule]
WHERE [TypeFullName] LIKE N'UpendoVentures.Auth.ModuleName.%';
GO

/* 2. Procedures, functions, views */
IF OBJECT_ID(N'{databaseOwner}[{objectQualifier}prefix_GetItemsByPortal]', N'P') IS NOT NULL
    DROP PROCEDURE {databaseOwner}[{objectQualifier}prefix_GetItemsByPortal];
GO

/* 3. Foreign keys (none in this example) */
/* IF OBJECT_ID(N'{databaseOwner}[FK_{objectQualifier}prefix_Child_Item]', N'F') IS NOT NULL
       ALTER TABLE {databaseOwner}[{objectQualifier}prefix_Child] DROP CONSTRAINT [FK_{objectQualifier}prefix_Child_Item]; */

/* 4. Child tables, then parent tables */
IF OBJECT_ID(N'{databaseOwner}[{objectQualifier}prefix_Item]', N'U') IS NOT NULL
    DROP TABLE {databaseOwner}[{objectQualifier}prefix_Item];
GO
