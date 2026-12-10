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
ALTER TABLE [Tickets] DROP CONSTRAINT [FK_Tickets_AspNetUsers_DeveloperId];

ALTER TABLE [Tickets] ADD CONSTRAINT [FK_Tickets_AspNetUsers_DeveloperId] FOREIGN KEY ([DeveloperId]) REFERENCES [AspNetUsers] ([Id]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261204092707_Initial', N'10.0.0');

COMMIT;
GO

