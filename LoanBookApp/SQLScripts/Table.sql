CREATE TABLE Customer
(
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(200) NOT NULL,
    FirstName NVARCHAR(100) NULL,
    LastName NVARCHAR(100) NULL,
    NIC NVARCHAR(20) NOT NULL UNIQUE,
    Address NVARCHAR(300) NULL,
    Area NVARCHAR(100) NULL,
    PhoneNumber1 NVARCHAR(20) NOT NULL,
    PhoneNumber2 NVARCHAR(20) NULL,
    Email NVARCHAR(100) NULL,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Loan
(
    LoanId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    LoanAmount DECIMAL(18,2) NOT NULL,
    LoanDate DATETIME NOT NULL DEFAULT GETDATE(),
    Installments INT NOT NULL,
    RemainingAmount DECIMAL(18,2) NOT NULL,
    RemainingInstallments INT NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active',

    CONSTRAINT FK_Loan_Customer FOREIGN KEY (CustomerId)
        REFERENCES Customer(CustomerId)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);

CREATE TABLE [Collection]
(
    CollectionId INT IDENTITY(1,1) PRIMARY KEY,
    LoanId INT NOT NULL,
    InstallmentNumber INT NOT NULL,
    DueDate DATE NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    CollectedDate DATETIME NULL,
    CollectedAmount DECIMAL(18,2) NULL,
    IsPaid BIT NOT NULL DEFAULT 0,
    CollectedBy NVARCHAR(100) NULL,

    CONSTRAINT FK_Collection_Loan FOREIGN KEY (LoanId)
        REFERENCES Loan(LoanId)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);