-- Banco de dados da atividade ExoApi - Gerenciamento de Projetos
-- Execute este script no SQL Server Management Studio (SSMS).

IF DB_ID('ExoApiDb') IS NULL
    CREATE DATABASE ExoApiDb;
GO

USE ExoApiDb;
GO

IF OBJECT_ID('dbo.Usuarios', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nome NVARCHAR(100) NOT NULL,
        Email NVARCHAR(255) NOT NULL UNIQUE,
        SenhaHash NVARCHAR(255) NOT NULL,
        Perfil NVARCHAR(20) NOT NULL CONSTRAINT DF_Usuarios_Perfil DEFAULT 'User'
    );
END;
GO

IF OBJECT_ID('dbo.Projetos', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Projetos (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nome NVARCHAR(150) NOT NULL,
        Descricao NVARCHAR(1000) NULL,
        DataInicio DATETIME2 NULL,
        DataFim DATETIME2 NULL,
        Status NVARCHAR(30) NOT NULL CONSTRAINT DF_Projetos_Status DEFAULT 'Planejado',
        UsuarioId INT NOT NULL,
        CONSTRAINT FK_Projetos_Usuarios FOREIGN KEY (UsuarioId)
            REFERENCES dbo.Usuarios(Id)
    );
END;
GO

SELECT Id, Nome, Email, Perfil FROM dbo.Usuarios;
SELECT Id, Nome, Descricao, DataInicio, DataFim, Status, UsuarioId FROM dbo.Projetos;
GO
