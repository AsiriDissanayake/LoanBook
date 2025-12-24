
CREATE PROCEDURE [dbo].[GetLoansByCustomer]
    @CustomerId INT
AS
BEGIN
	SELECT 
		l.LoanId, 
		LoanAmount, 
		TotalAmount,
		LoanDate, 
		Installments, 
		RemainingAmount, 
		RemainingInstallments,
		SUM(col.Amount - ISNULL(col.CollectedAmount, 0)) AS Arrears,
		LoanType
	FROM
		dbo.Loan l
		LEFT JOIN [Collection] col on col.LoanId = l.LoanId AND (ISNULL(col.NotPaid,0) = 1 OR col.Amount > col.CollectedAmount)
	WHERE
		CustomerId = @CustomerId
		AND ISNULL([Status],'') = 'Active'
		AND ISNULL(IsDeleted,0) = 0
	GROUP BY
		l.LoanId, 
		LoanAmount, 
		TotalAmount,
		LoanDate, 
		Installments, 
		RemainingAmount, 
		RemainingInstallments,
		LoanType
	ORDER BY
		l.LoanId
END;
