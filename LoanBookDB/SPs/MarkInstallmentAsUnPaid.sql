
CREATE PROCEDURE [dbo].[MarkInstallmentAsUnPaid]
    @CollectionId INT
AS
BEGIN	

	DECLARE @LoanId INT;
	DECLARE @CollectedAmount DECIMAL
	declare @IsPaid BIT

    SELECT 
		@LoanId = LoanId,
		@CollectedAmount = CollectedAmount,
		@IsPaid = IsPaid
	FROM 
		dbo.[Collection] 
	WHERE 
		CollectionId = @CollectionId;

	IF ISNULL(@IsPaid,0) = 0
	BEGIN
		RETURN
	END

    UPDATE dbo.[Collection]
    SET 
		IsPaid = 0,
        CollectedAmount = NULL,
        CollectedDate = NULL,
        CollectedBy = NULL    
	WHERE 
		CollectionId = @CollectionId;

    -- Update loan summary
    UPDATE Loan
    SET 
		RemainingAmount = RemainingAmount + @CollectedAmount,
        RemainingInstallments = RemainingInstallments + 1
    WHERE 
		LoanId = @LoanId;
	
	-- Open loan if all installments are not paid
    IF EXISTS (SELECT 1 FROM Collection WHERE LoanId = @LoanId AND IsPaid = 0)
    BEGIN
        UPDATE Loan SET Status = 'Active' WHERE LoanId = @LoanId;
    END
END;
