
CREATE PROCEDURE [dbo].[GetLoanInstallments]
    @LoanId INT
AS
BEGIN
	SELECT 
		CollectionId,
		LoanId,
		InstallmentNumber, 
		DueDate, 
		Amount, 
		CollectedAmount, 
		CollectedDate, 
		CollectedBy,
		IsPaid, 
		NotPaid
	FROM
		dbo.[Collection]
	WHERE
		LoanId = @LoanId
	ORDER BY
		CollectionId
END;
