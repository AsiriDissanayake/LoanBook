
CREATE PROCEDURE [dbo].[GetAllCustomers]
AS
BEGIN
	SELECT 
		c.CustomerId, 
		CustomerName, 
		NIC, 
		Area, 
		PhoneNumber1,
		PhoneNumber2,
		Email,
		SUM(l.TotalAmount) AS TotalLoanAmount,
		SUM(l.RemainingAmount) AS RemainingAmount,
		SUM(col.Amount - ISNULL(col.CollectedAmount, 0)) AS ArrearsAmount
	FROM 
		dbo.Customer c
		LEFT JOIN Loan l on l.CustomerId = c.CustomerId
		LEFT JOIN [Collection] col on col.LoanId = l.LoanId AND (ISNULL(col.NotPaid,0) = 1 OR col.Amount > col.CollectedAmount)
	GROUP BY
		c.CustomerId, 
		CustomerName, 
		NIC, 
		Area, 
		PhoneNumber1,
		PhoneNumber2,
		Email
	ORDER BY
		c.CustomerId
END
