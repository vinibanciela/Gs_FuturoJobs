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
    WHERE [MigrationId] = N'20251122065640_InitialCreate'
)
BEGIN
    CREATE TABLE [Empresas] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(150) NOT NULL,
        [Website] nvarchar(max) NULL,
        [Setor] nvarchar(max) NULL,
        [Pais] nvarchar(max) NULL,
        [Cidade] nvarchar(max) NULL,
        [Descricao] nvarchar(max) NULL,
        CONSTRAINT [PK_Empresas] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251122065640_InitialCreate'
)
BEGIN
    CREATE TABLE [Vagas] (
        [Id] int NOT NULL IDENTITY,
        [Titulo] nvarchar(150) NOT NULL,
        [Descricao] nvarchar(max) NOT NULL,
        [Modelo] nvarchar(20) NOT NULL,
        [Nivel] nvarchar(max) NULL,
        [FaixaSalarial] nvarchar(max) NULL,
        [DataPublicacao] datetime2 NOT NULL,
        [Status] nvarchar(max) NOT NULL,
        [EmpresaId] int NOT NULL,
        CONSTRAINT [PK_Vagas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Vagas_Empresas_EmpresaId] FOREIGN KEY ([EmpresaId]) REFERENCES [Empresas] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251122065640_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Vagas_EmpresaId] ON [Vagas] ([EmpresaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251122065640_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251122065640_InitialCreate', N'8.0.11');
END;
GO

COMMIT;
GO

