IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220023151_Initial'
)
BEGIN
    CREATE TABLE [Categories] (
        [Id] int NOT NULL IDENTITY,
        [Nom] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220023151_Initial'
)
BEGIN
    CREATE TABLE [Termes] (
        [Id] int NOT NULL IDENTITY,
        [TexteFr] nvarchar(150) NOT NULL,
        [TexteEn] nvarchar(150) NOT NULL,
        [DefinitionFr] nvarchar(1000) NOT NULL,
        [DefinitionEn] nvarchar(1000) NULL,
        [CategorieId] int NOT NULL,
        [DateCreation] datetime2 NOT NULL,
        [Origine] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Termes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Termes_Categories_CategorieId] FOREIGN KEY ([CategorieId]) REFERENCES [Categories] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220023151_Initial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Nom') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] ON;
    EXEC(N'INSERT INTO [Categories] ([Id], [Nom])
    VALUES (1, N''Programmation''),
    (2, N''Bases de données''),
    (3, N''Réseaux''),
    (4, N''Intelligence artificielle'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Nom') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220023151_Initial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Categories_Nom] ON [Categories] ([Nom]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220023151_Initial'
)
BEGIN
    CREATE INDEX [IX_Termes_CategorieId] ON [Termes] ([CategorieId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220023151_Initial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Termes_TexteFr_TexteEn] ON [Termes] ([TexteFr], [TexteEn]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261220023151_Initial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261220023151_Initial', N'8.0.34');
END;
GO

COMMIT;
GO

