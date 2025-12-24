
CREATE PROCEDURE [dbo].[DeleteCustomer]
    @CustomerId INT
AS
BEGIN
	--Delete all collection records of the customer
	DELETE C
	FROM 
		dbo.Loan L
		INNER JOIN dbo.[Collection] C ON L.LoanId = C.LoanId
	WHERE 
		L.CustomerId = @CustomerId

	--Delete all loan records of the customer
	DELETE FROM
		dbo.Loan
	WHERE
		CustomerId = @CustomerId

	--Delete customer record
    DELETE FROM
		dbo.Customer
	WHERE
		CustomerId = @CustomerId

END
