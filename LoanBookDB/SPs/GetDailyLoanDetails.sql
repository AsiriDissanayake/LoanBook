
CREATE PROCEDURE [dbo].[GetDailyLoanDetails]
    @Date DATE
AS
BEGIN
	SELECT 
		i.CollectionId,
		l.LoanId,
		c.CustomerName,
		i.InstallmentNumber, 
		i.Amount, 
		CollectedAmount, 
		CollectedDate, 
		CollectedBy,
		IsPaid, 
		NotPaid
	FROM
		dbo.[Collection] i
		INNER JOIN dbo.[Loan] l ON l.LoanId = i.LoanId
		INNER JOIN dbo.[Customer] c ON l.CustomerId = c.CustomerId
	WHERE
		i.DueDate = @Date
		AND ISNULL(L.[Status],'') = 'Active'
	ORDER BY
		l.LoanId
END;
