
CREATE PROCEDURE [dbo].[GetReportData]
    @Filter VARCHAR(50),
	@StartDate DATE,
	@EndDate DATE
AS
BEGIN
	IF @Filter = 'Yearly'
	BEGIN
		SELECT
			-- Grouping key based on filter
			YEAR(l.LoanDate) AS [Year], 
			COUNT(DISTINCT l.LoanId) AS NumberOfLoans,
			SUM(l.LoanAmount) AS TotalLoanAmount,
			SUM(l.TotalAmount - l.LoanAmount) AS TotalInterestAmount,
			SUM(l.TotalAmount) AS TotalAmount,
			SUM(ISNULL(l.TotalAmount, 0) - ISNULL(l.RemainingAmount, 0)) AS TotalCollectedAmount,
			SUM(l.RemainingAmount) AS TotalRemainingAmount
		FROM 
			dbo.Loan l
		WHERE 
			l.LoanDate BETWEEN @StartDate AND @EndDate
			AND ISNULL(l.Status,'') = 'Active'
		GROUP BY
			YEAR(l.LoanDate)
		ORDER BY
			YEAR(l.LoanDate)
	END
	ELSE IF @Filter = 'Monthly'
	BEGIN
		SELECT
			-- Grouping key based on filter
			DATENAME(MONTH, l.LoanDate) AS [Month], 
			COUNT(DISTINCT l.LoanId) AS NumberOfLoans,
			SUM(l.LoanAmount) AS TotalLoanAmount,
			SUM(l.TotalAmount - l.LoanAmount) AS TotalInterestAmount,
			SUM(l.TotalAmount) AS TotalAmount,
			SUM(ISNULL(l.TotalAmount, 0) - ISNULL(l.RemainingAmount, 0)) AS TotalCollectedAmount,
			SUM(l.RemainingAmount) AS TotalRemainingAmount
		FROM 
			dbo.Loan l
		WHERE 
			l.LoanDate BETWEEN @StartDate AND @EndDate
			AND ISNULL(l.Status,'') = 'Active'
		GROUP BY
			DATENAME(MONTH, l.LoanDate)
		ORDER BY
			DATENAME(MONTH, l.LoanDate)
	END
	ELSE IF @Filter = 'Weekly'
	BEGIN
		SELECT
			-- Grouping key based on filter
			CAST(DATEADD(WEEK, DATEDIFF(WEEK, 0, l.LoanDate), 0) AS DATE) AS WeekStartDate, 
			COUNT(DISTINCT l.LoanId) AS NumberOfLoans,
			SUM(l.LoanAmount) AS TotalLoanAmount,
			SUM(l.TotalAmount - l.LoanAmount) AS TotalInterestAmount,
			SUM(l.TotalAmount) AS TotalAmount,
			SUM(ISNULL(l.TotalAmount, 0) - ISNULL(l.RemainingAmount, 0)) AS TotalCollectedAmount,
			SUM(l.RemainingAmount) AS TotalRemainingAmount
		FROM 
			dbo.Loan l
		WHERE 
			l.LoanDate BETWEEN @StartDate AND @EndDate
			AND ISNULL(l.Status,'') = 'Active'
		GROUP BY
			CAST(DATEADD(WEEK, DATEDIFF(WEEK, 0, l.LoanDate), 0) AS DATE)
		ORDER BY
			CAST(DATEADD(WEEK, DATEDIFF(WEEK, 0, l.LoanDate), 0) AS DATE)
	END
	ELSE
	BEGIN
		SELECT
			-- Grouping key based on filter
			CAST(l.LoanDate AS DATE) AS Date, 
			COUNT(DISTINCT l.LoanId) AS NumberOfLoans,
			SUM(l.LoanAmount) AS TotalLoanAmount,
			SUM(l.TotalAmount - l.LoanAmount) AS TotalInterestAmount,
			SUM(l.TotalAmount) AS TotalAmount,
			SUM(ISNULL(l.TotalAmount, 0) - ISNULL(l.RemainingAmount, 0)) AS TotalCollectedAmount,
			SUM(l.RemainingAmount) AS TotalRemainingAmount
		FROM 
			dbo.Loan l
		WHERE 
			l.LoanDate BETWEEN @StartDate AND @EndDate
			AND ISNULL(l.Status,'') = 'Active'
		GROUP BY
			CAST(l.LoanDate AS DATE)
		ORDER BY
			CAST(l.LoanDate AS DATE)
	END
END
