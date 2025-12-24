CREATE PROCEDURE AddLoanWithInstallments
    @CustomerId INT,
    @LoanAmount DECIMAL(18,2),
    @LoanDate DATE,
    @Installments INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @LoanId INT;
    DECLARE @InstallmentAmount DECIMAL(18,2) = @LoanAmount / @Installments;

    -- Insert into Loan table
    INSERT INTO Loan (CustomerId, LoanAmount, LoanDate, Installments, RemainingAmount, RemainingInstallments)
    VALUES (@CustomerId, @LoanAmount, @LoanDate, @Installments, @LoanAmount, @Installments);

    SET @LoanId = SCOPE_IDENTITY();

    -- Create installment records
    DECLARE @i INT = 1;
    WHILE @i <= @Installments
    BEGIN
        INSERT INTO [Collection] (LoanId, InstallmentNumber, DueDate, Amount)
        VALUES (@LoanId, @i, DATEADD(DAY, @i, @LoanDate), @InstallmentAmount);

        SET @i += 1;
    END
END;
GO