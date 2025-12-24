

CREATE PROCEDURE [dbo].[MarkInstallmentAsNotPaid]
    @CollectionId INT,
	@IsChecked BIT
AS
BEGIN	

    UPDATE dbo.[Collection]
    SET 
		NotPaid = @IsChecked
	WHERE 
		CollectionId = @CollectionId;
	
	DECLARE @LoandId INT
	DECLARE @LoanType VARCHAR(20)
	DECLARE @LoanDueDate DATE
	DECLARE @LastInstallment INT

	SELECT 
		@LoandId = l.LoanId,
		@LoanType = l.LoanType
	FROM 
		Collection c
		INNER JOIN Loan l ON l.LoanId = c.LoanId
	WHERE 
		CollectionId = @CollectionId

	SELECT TOP 1 
		@LoanDueDate = CASE WHEN @LoanType = 'Daily' THEN DATEADD(DAY, 1, DueDate) 
							WHEN @LoanType = 'Weekly' THEN DATEADD(DAY, 7, DueDate)
							WHEN @LoanType = 'Monthly' THEN DATEADD(DAY, 30, DueDate)
						END
		,@LastInstallment = InstallmentNumber
	FROM 
		Collection 
	WHERE
		LoanId = @LoandId
	ORDER BY 
		CollectionId DESC
    
	INSERT INTO [Collection] (LoanId, InstallmentNumber, DueDate, Amount, IsPaid)
	SELECT LoanId, @LastInstallment + 1, @LoanDueDate, Amount, 0
	FROM
		dbo.[Collection]
	WHERE 
		CollectionId = @CollectionId;

END;
