
CREATE PROCEDURE [dbo].[MarkInstallmentAsPaid]
    @CollectionId INT,
    @CollectedAmount DECIMAL(18,2),
	@CollectedDate DATE,
    @CollectedBy NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @LoanId INT;
	DECLARE @DueDate DATE
	DECLARE @LoanType VARCHAR(20)

    SELECT 
		@LoanId = C.LoanId,
		@DueDate = DueDate,
		@LoanType = L.LoanType
	FROM 
		dbo.[Collection] C
		INNER JOIN dbo.Loan L ON C.LoanId = L.LoanId
	WHERE 
		CollectionId = @CollectionId;

    UPDATE Collection
    SET IsPaid = 1,
		NotPaid = 0,
        CollectedAmount = @CollectedAmount,
        CollectedDate = @CollectedDate,
        CollectedBy = @CollectedBy
    WHERE CollectionId = @CollectionId;

    -- Update loan summary
    UPDATE Loan
    SET RemainingAmount = RemainingAmount - @CollectedAmount,
        RemainingInstallments = RemainingInstallments - 1
    WHERE LoanId = @LoanId;

	IF @DueDate < @CollectedDate AND @LoanType = 'Daily'
	BEGIN
		UPDATE c
		SET DueDate = DATEADD(DAY, rn * 1, @CollectedDate)
		FROM (
			SELECT *,
				   ROW_NUMBER() OVER (ORDER BY DueDate) AS rn
			FROM dbo.[Collection]
			WHERE LoanId = @LoanId
			  AND ISNULL(IsPaid,0) = 0
			  AND ISNULL(NotPaid,0) = 0
		) c
	END

    -- Close loan if all installments are paid
    IF NOT EXISTS (SELECT 1 FROM Collection WHERE LoanId = @LoanId AND IsPaid = 0)
    BEGIN
        UPDATE Loan SET Status = 'Closed' WHERE LoanId = @LoanId;
    END
END;
