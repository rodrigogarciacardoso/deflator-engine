CREATE DATABASE DeflatorDB;
GO

USE DeflatorDB;
GO

CREATE TABLE RegrasDeflacao (
    Id INT IDENTITY(1,1) PRIMARY KEY,

    SiglaLoja VARCHAR(10) NOT NULL,
    ModeloReceita TINYINT NOT NULL,
    CategoriaVeiculo VARCHAR(50) NULL,

    PercentualDeflacao DECIMAL(5,4) NOT NULL,

    DataCriacao DATETIME2 NOT NULL DEFAULT GETDATE(),
    DataInativacao DATETIME2 NULL
);
GO

CREATE INDEX IX_RegrasDeflacao_Ativas
ON RegrasDeflacao (
    SiglaLoja,
    ModeloReceita,
    CategoriaVeiculo
)
WHERE DataInativacao IS NULL;
GO