CREATE TABLE [dbo].[Customer] (
    [CustomerId] INT IDENTITY(1,1) NOT NULL,
    [CustomerName] NVARCHAR(200) NOT NULL,
    [FirstName] NVARCHAR(100) NULL,
    [LastName] NVARCHAR(100) NULL,
    [NIC] NVARCHAR(20) NOT NULL,
    [Address] NVARCHAR(300) NULL,
    [Area] NVARCHAR(100) NULL,
    [PhoneNumber1] NVARCHAR(20) NOT NULL,
    [PhoneNumber2] NVARCHAR(20) NULL,
    [Email] NVARCHAR(100) NULL,
    [CreatedDate] DATETIME NOT NULL 
        CONSTRAINT DF_Customer_CreatedDate DEFAULT (GETDATE()),

    CONSTRAINT PK_Customer PRIMARY KEY CLUSTERED ([CustomerId] ASC),
    CONSTRAINT UQ_Customer_NIC UNIQUE NONCLUSTERED ([NIC] ASC)
);
