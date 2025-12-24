CREATE TABLE [dbo].[Collection] (
    [CollectionId] INT IDENTITY(1,1) NOT NULL,
    [LoanId] INT NOT NULL,
    [InstallmentNumber] INT NOT NULL,
    [DueDate] DATE NOT NULL,
    [Amount] DECIMAL(18, 2) NOT NULL,
    [CollectedDate] DATE NULL,
    [CollectedAmount] DECIMAL(18, 2) NULL,
    [IsPaid] BIT NOT NULL 
        CONSTRAINT DF_Collection_IsPaid DEFAULT (0),
    [CollectedBy] NVARCHAR(100) NULL,
    [NotPaid] BIT NULL,

    CONSTRAINT PK_Collection PRIMARY KEY CLUSTERED ([CollectionId] ASC),

    CONSTRAINT FK_Collection_Loan FOREIGN KEY ([LoanId])
        REFERENCES [dbo].[Loan] ([LoanId])
        ON UPDATE CASCADE
        ON DELETE CASCADE
);