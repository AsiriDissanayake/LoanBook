
CREATE PROCEDURE [dbo].[DeleteLoan]
    @LoanId INT
AS
BEGIN
	--Delete all collection records of the loan
	DELETE C
	FROM 
		dbo.Loan L
		INNER JOIN dbo.[Collection] C ON L.LoanId = C.LoanId
	WHERE 
		L.LoanId = @LoanId

	--Delete loan
	DELETE FROM
		dbo.Loan
	WHERE
		LoanId = @LoanId

END
