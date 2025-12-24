
CREATE PROCEDURE [dbo].[GetExcelReportData]
AS
BEGIN
	SELECT 
		L.LoanId,
		L.LoanAmount,
		L.TotalAmount,
		L.RemainingAmount,
		L.Installments,
		L.RemainingInstallments,
		L.LoanDate,
		L.LoanType,
		C.CustomerName,
		C.PhoneNumber1,
		C.PhoneNumber2,
		C.[Address],
		C.NIC
	FROM
		dbo.Loan L
		INNER JOIN dbo.Customer C ON L.CustomerId = C.CustomerId
	WHERE
		ISNULL(L.Status,'') = 'Active'
END
