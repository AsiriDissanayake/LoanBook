CREATE TABLE [dbo].[Loan] (
    [LoanId] INT IDENTITY(1,1) NOT NULL,
    [CustomerId] INT NOT NULL,
    [LoanAmount] DECIMAL(18, 2) NOT NULL,
    [LoanDate] DATETIME NOT NULL 
        CONSTRAINT DF_Loan_LoanDate DEFAULT (GETDATE()),
    [Installments] INT NOT NULL,
    [RemainingAmount] DECIMAL(18, 2) NOT NULL,
    [RemainingInstallments] INT NOT NULL,
    [Status] NVARCHAR(20) NOT NULL 
        CONSTRAINT DF_Loan_Status DEFAULT ('Active'),
    [TotalAmount] DECIMAL(18, 2) NULL,
    [LoanType] VARCHAR(20) NULL,
    [InterestRate] DECIMAL(5, 2) NULL,
    [IsDeleted] BIT NULL,

    CONSTRAINT PK_Loan PRIMARY KEY CLUSTERED ([LoanId] ASC),

    CONSTRAINT FK_Loan_Customer FOREIGN KEY ([CustomerId])
        REFERENCES [dbo].[Customer] ([CustomerId])
        ON UPDATE CASCADE
        ON DELETE CASCADE
);
