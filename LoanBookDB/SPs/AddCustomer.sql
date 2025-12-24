
-- ================================================
-- 8. Stored Procedure: Add New Customer
-- ================================================
CREATE PROCEDURE [dbo].[AddCustomer]
    @CustomerName NVARCHAR(200),
    @FirstName NVARCHAR(100) = NULL,
    @LastName NVARCHAR(100) = NULL,
    @NIC NVARCHAR(20),
    @Address NVARCHAR(300) = NULL,
    @Area NVARCHAR(100) = NULL,
    @PhoneNumber1 NVARCHAR(20),
    @PhoneNumber2 NVARCHAR(20) = NULL,
    @Email NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Customer WHERE NIC = @NIC)
    BEGIN
        RAISERROR('Customer with this NIC already exists.', 16, 1);
        RETURN;
    END

    INSERT INTO Customer
        (CustomerName, FirstName, LastName, NIC, Address, Area, PhoneNumber1, PhoneNumber2, Email)
    VALUES
        (@CustomerName, @FirstName, @LastName, @NIC, @Address, @Area, @PhoneNumber1, @PhoneNumber2, @Email);

    SELECT SCOPE_IDENTITY() AS NewCustomerId;
END;
