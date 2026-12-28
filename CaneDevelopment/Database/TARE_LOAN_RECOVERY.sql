USE [CMSDB2627]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE dbo.GW_TARE_LOAN_RECOVERY
    @divn varchar(5),
    @village int,
    @grower int,
    @society int,
    @millno numeric(9, 0),
    @indentno numeric(13, 0),
    @realizationdate date,
    @amount numeric(12, 2),
    @principalRecovered numeric(12, 2) OUTPUT,
    @interestRecovered numeric(12, 2) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @@TRANCOUNT = 0
        THROW 50000, 'TARE LOAN RECOVERY REQUIRES THE TARE TRANSACTION', 1;
    IF @divn IS NULL OR LEN(RTRIM(@divn)) = 0 OR LEN(RTRIM(@divn)) > 3
        THROW 50000, 'INVALID LOAN DEDUCTION DIVISION', 1;
    IF @amount IS NULL OR @amount < 0 OR @millno IS NULL OR @millno <= 0
       OR @indentno IS NULL OR @realizationdate IS NULL
        THROW 50000, 'INVALID TARE LOAN RECOVERY INPUT', 1;
    IF NOT EXISTS (SELECT 1 FROM MKDB_2627.dbo.MILL_PUR
                   WHERE M_NUMBER = @millno AND M_IND_NO = @indentno
                     AND M_DIVN = @divn AND M_VILL = @village AND M_GROW = @grower
                     AND M_AMOUNT - M_PurchyFee = @amount)
        THROW 50000, 'MILL PURCHASE DOES NOT MATCH LOAN RECOVERY INPUT', 1;

    SET @principalRecovered = 0;
    SET @interestRecovered = 0;

    DECLARE @seasonRows int;
    SELECT @seasonRows = COUNT(*)
    FROM dbo.Season WITH (UPDLOCK, HOLDLOCK)
    WHERE DIVN = @divn;
    IF @seasonRows <> 1
        THROW 50000, 'EXPECTED ONE SEASON ROW FOR LOAN RECOVERY', 1;

    IF EXISTS (SELECT 1 FROM dbo.Loan_Ded WITH (UPDLOCK, HOLDLOCK)
               WHERE LD_DIVN = @divn AND LD_DEDTYPE = 1 AND ld_purno = @millno)
        THROW 50000, 'LOAN RECOVERY ALREADY EXISTS FOR MILL PURCHASE', 1;

    IF EXISTS (
        SELECT 1
        FROM dbo.Loan l WITH (UPDLOCK, HOLDLOCK)
        LEFT JOIN dbo.LoanType t ON t.DIVN = l.DIVN AND t.LT_LoanTCode = l.Lo_Type
        WHERE l.DIVN = @divn AND l.Lo_VillCode = @village AND l.Lo_GrowerCode = @grower
          AND l.Lo_Amount > l.Lo_RecAmount AND t.LT_LoanTCode IS NULL)
        THROW 50000, 'LOAN TYPE NOT FOUND FOR OUTSTANDING LOAN', 1;

    DECLARE @remaining numeric(12, 2) = @amount;
    DECLARE @sheet int = NULL;
    DECLARE @loanId int, @loanType int, @document int, @seasonText nvarchar(100);
    DECLARE @principal numeric(12, 2), @pending numeric(12, 2), @rate decimal(12, 2);
    DECLARE @loanDate datetime, @interestDate datetime, @days int;
    DECLARE @numerator decimal(38, 0), @remainder decimal(38, 0), @cents decimal(38, 0);
    DECLARE @accrued numeric(12, 2), @interestDue numeric(12, 2);
    DECLARE @interestPaid numeric(12, 2), @principalPaid numeric(12, 2);
    DECLARE @now datetime = GETDATE();

    DECLARE loan_cursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT l.Lo_ID, l.Lo_Type, l.Lo_Document, l.lo_year,
               l.Lo_Amount - l.Lo_RecAmount, l.lo_intAmt - l.lo_intRec,
               CASE WHEN t.Lt_InterestAppFlg = 1 THEN t.lt_intrest ELSE 0 END,
               l.Lo_LoanDate,
               CASE WHEN l.lo_IntDate = '19000101' THEN l.Lo_LoanDate ELSE l.lo_IntDate END,
               CASE WHEN t.Lt_InterestAppFlg = 1 THEN
                    DATEDIFF(day, CASE WHEN l.lo_IntDate = '19000101'
                        THEN l.Lo_LoanDate ELSE l.lo_IntDate END, @realizationdate)
                    ELSE 0 END
        FROM dbo.Loan l WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.LoanType t ON t.DIVN = l.DIVN AND t.LT_LoanTCode = l.Lo_Type
        WHERE l.DIVN = @divn AND l.Lo_VillCode = @village AND l.Lo_GrowerCode = @grower
          AND l.Lo_Amount > l.Lo_RecAmount
        ORDER BY t.LT_LoPriority, l.Lo_ID;

    OPEN loan_cursor;
    FETCH NEXT FROM loan_cursor INTO @loanId, @loanType, @document, @seasonText,
        @principal, @pending, @rate, @loanDate, @interestDate, @days;
    WHILE @@FETCH_STATUS = 0 AND @remaining > 0
    BEGIN
        IF @pending < 0 OR @rate < 0
            THROW 50000, 'INVALID LOAN INTEREST BALANCE OR RATE', 1;
        IF @days < 0 SET @days = 0;

        -- Exact integer arithmetic gives the calculator's midpoint-to-even rounding.
        SET @numerator = CONVERT(decimal(38, 0), @principal * 100)
                       * CONVERT(decimal(38, 0), @rate * 100)
                       * CONVERT(decimal(38, 0), @days);
        SET @remainder = @numerator % 3650000;
        SET @cents = (@numerator - @remainder) / 3650000;
        IF @remainder > 1825000 OR (@remainder = 1825000 AND @cents % 2 = 1)
            SET @cents = @cents + 1;
        SET @accrued = @cents / CONVERT(decimal(12, 2), 100);
        SET @interestDue = @pending + @accrued;
        SET @interestPaid = CASE WHEN @remaining < @interestDue THEN @remaining ELSE @interestDue END;
        SET @remaining = @remaining - @interestPaid;
        SET @principalPaid = CASE WHEN @remaining < @principal THEN @remaining ELSE @principal END;
        SET @remaining = @remaining - @principalPaid;

        IF @interestPaid + @principalPaid > 0
        BEGIN
            IF @sheet IS NULL
            BEGIN
                DECLARE @allocated TABLE (sheet int);
                UPDATE dbo.Season
                SET S_CASHLDEDVOUCHER = ISNULL(S_CASHLDEDVOUCHER, 0) + 1
                OUTPUT inserted.S_CASHLDEDVOUCHER INTO @allocated
                WHERE DIVN = @divn;
                SELECT @sheet = sheet FROM @allocated;
                IF EXISTS (SELECT 1 FROM dbo.Loan_Ded WITH (UPDLOCK, HOLDLOCK)
                           WHERE LD_DIVN = @divn AND LD_PSHEET = @sheet AND LD_DEDTYPE = 1)
                    THROW 50000, 'CASH LOAN DEDUCTION SHEET ALREADY USED', 1;
            END

            INSERT dbo.Loan_Ded
                (LD_DIVN, LD_TYPE, LD_AMOUNT, LD_PSHEET, LD_PDATE, LD_VILL, LD_GROW,
                 LD_SOC, LD_DOCNO, LD_LOAN, ld_purno, LD_Date, ld_adv_period_from,
                 ld_adv_period_to, ld_cr_by, ld_cr_date, LD_INTAMOUNT, LD_LOAMOUNT,
                 LD_INTDAYS, LD_INTDATE, LD_INTONDATEAMT, LD_SEASON, LD_INTRATE,
                 LD_INTCALAMT, LD_DEDTYPE, LD_LODATE)
            VALUES
                (@divn, @loanType, @interestPaid + @principalPaid, @sheet, @realizationdate,
                 @village, @grower, @society, @document, @loanId, @millno,
                 @realizationdate, @realizationdate, @realizationdate, 99, @now,
                 @interestPaid, @principalPaid, @days, @interestDate, @accrued,
                 ISNULL(TRY_CONVERT(int, @seasonText), 0), @rate, @principal, 1, @loanDate);

            UPDATE dbo.Loan
            SET Lo_RecAmount = Lo_RecAmount + @principalPaid,
                lo_intAmt = lo_intAmt + @accrued,
                lo_intRec = lo_intRec + @interestPaid,
                lo_IntDate = CASE WHEN @accrued > 0 THEN @realizationdate ELSE lo_IntDate END
            WHERE DIVN = @divn AND Lo_ID = @loanId
              AND Lo_VillCode = @village AND Lo_GrowerCode = @grower;
            IF @@ROWCOUNT <> 1
                THROW 50000, 'LOAN BALANCE UPDATE FAILED', 1;

            SET @principalRecovered = @principalRecovered + @principalPaid;
            SET @interestRecovered = @interestRecovered + @interestPaid;
        END

        FETCH NEXT FROM loan_cursor INTO @loanId, @loanType, @document, @seasonText,
            @principal, @pending, @rate, @loanDate, @interestDate, @days;
    END
    CLOSE loan_cursor;
    DEALLOCATE loan_cursor;
END
GO
