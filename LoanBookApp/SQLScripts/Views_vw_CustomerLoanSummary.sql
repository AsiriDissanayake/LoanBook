CREATE VIEW vw_CustomerLoanSummary
AS
SELECT 
    c.CustomerId,
    c.CustomerName,
    c.NIC,
    COUNT(l.LoanId) AS TotalLoans,
    SUM(l.LoanAmount) AS TotalLoanAmount,
    SUM(l.RemainingAmount) AS TotalRemainingAmount,
    SUM(CASE WHEN col.IsPaid = 1 THEN col.Amount ELSE 0 END) AS TotalCollected
FROM Customer c
LEFT JOIN Loan l ON c.CustomerId = l.CustomerId
LEFT JOIN [Collection] col ON l.LoanId = col.LoanId
GROUP BY c.CustomerId, c.CustomerName, c.NIC;