
CREATE PROCEDURE [dbo].[AddLoanWithInstallments]
    @CustomerId INT,
    @LoanAmount DECIMAL(18,2),
    @LoanDate DATE,
    @Installments INT,
	@InstallmentAmount DECIMAL(18,2),
	@InterestRate DECIMAL(5,2),
	@LoanType VARCHAR(20) 
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @LoanId INT;
	DECLARE @TotalAmount DECIMAL(18,2);
	DECLARE @Interval INT;
	DECLARE @NoOfMonths INT

	IF @LoanType = 'Daily'
	BEGIN
		SET @NoOfMonths = @Installments / 30
	END
	ELSE IF  @LoanType = 'Weekly'
	BEGIN
		SET @NoOfMonths = @Installments / 4
	END
	ELSE
	BEGIN
		SET @NoOfMonths = @Installments
	END

	SET @TotalAmount = @LoanAmount + (@LoanAmount * @InterestRate * @NoOfMonths / 100);

	SET @Interval =
        CASE 
            WHEN @LoanType = 'Daily' THEN 1
            WHEN @LoanType = 'Weekly' THEN 7
            WHEN @LoanType = 'Monthly' THEN 30
            ELSE 1
        END;

   INSERT INTO Loan (
        CustomerId, 
        LoanAmount, 
        InterestRate,
        TotalAmount,
        LoanDate, 
        LoanType,
        Installments, 
        RemainingAmount, 
        RemainingInstallments
    )
    VALUES (
        @CustomerId, 
        @LoanAmount, 
        @InterestRate,
        @TotalAmount,
        @LoanDate, 
        @LoanType,
        @Installments, 
        @TotalAmount, 
        @Installments
    );

    SET @LoanId = SCOPE_IDENTITY();

    -- Create installment records
    DECLARE @i INT = 1;
    WHILE @i <= @Installments
    BEGIN
        INSERT INTO [Collection] (LoanId, InstallmentNumber, DueDate, Amount, IsPaid)
        VALUES (
            @LoanId, 
            @i, 
            DATEADD(DAY, @Interval * (@i - 1), @LoanDate), 
            @InstallmentAmount,
            0
        );

        SET @i += 1;
    END

	SELECT @LoanId
END;
