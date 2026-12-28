USE [ISLDB_2627_B]
GO

IF OBJECT_ID(N'dbo.TruckPayment', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TruckPayment
    (
        PaymentId BIGINT IDENTITY(1, 1) NOT NULL,
        T_GETPASS NUMERIC(8, 0) NOT NULL,
        T_CHALLAN NUMERIC(13, 0) NOT NULL,
        NetWeight NUMERIC(12, 2) NOT NULL,
        T_RATE NUMERIC(9, 5) NOT NULL,
        PaymentAmount NUMERIC(18, 2) NOT NULL,
        PaymentDate DATE NOT NULL,
        PaymentReference VARCHAR(100) NULL,
        PaymentMode VARCHAR(30) NOT NULL,
        CreatedBy VARCHAR(30) NOT NULL,
        CreatedAt DATETIME NOT NULL
            CONSTRAINT DF_TruckPayment_CreatedAt DEFAULT (GETDATE()),
        CONSTRAINT PK_TruckPayment PRIMARY KEY CLUSTERED (PaymentId),
        CONSTRAINT UQ_TruckPayment_T_GETPASS UNIQUE (T_GETPASS),
        CONSTRAINT FK_TruckPayment_TRUCKDAT FOREIGN KEY (T_GETPASS)
            REFERENCES dbo.TRUCKDAT (T_GETPASS)
    );
END
GO

IF COL_LENGTH(N'dbo.TruckPayment', N'NetWeight') IS NULL
BEGIN
    ALTER TABLE dbo.TruckPayment
        ADD NetWeight NUMERIC(12, 2) NULL;
END
GO

IF COL_LENGTH(N'dbo.TruckPayment', N'T_RATE') IS NULL
BEGIN
    ALTER TABLE dbo.TruckPayment
        ADD T_RATE NUMERIC(9, 5) NULL;
END
GO
