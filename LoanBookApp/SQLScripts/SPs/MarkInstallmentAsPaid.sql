CREATE PROCEDURE MarkInstallmentAsPaid
    @CollectionId INT,
    @CollectedAmount DECIMAL(18,2),
    @CollectedBy NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @LoanId INT;

    SELECT @LoanId = LoanId FROM Collection WHERE CollectionId = @CollectionId;

    UPDATE Collection
    SET IsPaid = 1,
        CollectedAmount = @CollectedAmount,
        CollectedDate = GETDATE(),
        CollectedBy = @CollectedBy
    WHERE CollectionId = @CollectionId;

    -- Update loan summary
    UPDATE Loan
    SET RemainingAmount = RemainingAmount - @CollectedAmount,
        RemainingInstallments = RemainingInstallments - 1
    WHERE LoanId = @LoanId;

    -- Close loan if all installments are paid
    IF NOT EXISTS (SELECT 1 FROM Collection WHERE LoanId = @LoanId AND IsPaid = 0)
    BEGIN
        UPDATE Loan SET Status = 'Closed' WHERE LoanId = @LoanId;
    END
END;
GO