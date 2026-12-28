

IF OBJECT_ID('dbo.GROSS_DEDUCTION_DETAIL', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GROSS_DEDUCTION_DETAIL
    (
        GR_NO NUMERIC(18,0) NOT NULL,
        DEDUCTION_PERCENT NUMERIC(5,2) NOT NULL,
        ACTUAL_GROSS_QTL NUMERIC(9,2) NOT NULL,
        NET_GROSS_QTL NUMERIC(9,2) NOT NULL,
        DEDUCTION_KG NUMERIC(9,2) NOT NULL,
        CREATED_AT DATETIME NOT NULL
            CONSTRAINT DF_GROSS_DEDUCTION_DETAIL_CREATED_AT DEFAULT (GETDATE()),
        CONSTRAINT PK_GROSS_DEDUCTION_DETAIL PRIMARY KEY (GR_NO),
        CONSTRAINT FK_GROSS_DEDUCTION_DETAIL_GROSS
            FOREIGN KEY (GR_NO) REFERENCES dbo.GROSS (GR_NO)
    );
END
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[GW_PGROSS](
    @IndentNo NUMERIC(18,0),
    @Shift VARCHAR(30),
    @CounterNo NUMERIC(9,0),
    @GDate DATETIME,
    @GRTIME VARCHAR(30),
    @TokenNo NUMERIC(9,0),
    @VillCode INT,
    @GrowerCode INT,
    @GWeight NUMERIC(9,2),
    @FImagName VARCHAR(50),
    @BImagName VARCHAR(50),
    @IsallowSeq NUMERIC(9,0),
    @ModeGroup NUMERIC(9,0),
    @WtString VARCHAR(30),
    @Guser VARCHAR(30),
    @CardNo VARCHAR(30),
    @canecategory NUMERIC(9,0),
    @varietycode NUMERIC(9,0),
    @var_c_code VARCHAR(30),
    @kacha_no NUMERIC(9,0),
    @kacha_no_update NUMERIC(9,0),
    @Cane_Type NUMERIC(9,0),
    @Cane_Quality NUMERIC(9,0),
    @Factory_Vehicle NUMERIC(9,0),
    @tractor_Make VARCHAR(30),
    @res VARCHAR(30) OUT,
    @ActualGrossWeight NUMERIC(9,2) = NULL,
    @GrossDeductionPercent NUMERIC(5,2) = NULL,
    @DeductionKg NUMERIC(9,2) = NULL
)
AS
BEGIN
    BEGIN TRY
        BEGIN TRAN;

        DECLARE @GrossNO NUMERIC;
        SELECT @GrossNO = ISNULL(GROSS_NO, 0)
        FROM MODEGROUP
        WHERE MODECODE = @ModeGroup;

        IF @GrossNO IS NULL
        BEGIN
            SET @res = 'MODE GROUP NOT VALID';
            RETURN;
        END

        SET @GrossNO = @GrossNO + 1;

        INSERT INTO GROSS
        (
            GR_NO, GR_VILL, GR_GROWR, GR_INDNO, GR_INDDT, GR_INDCN, GR_CATEG,
            GR_MODE, GR_DATE, GR_TIME, GR_QTY, GR_SHIFT, GR_OPR, GR_BRIDG,
            GR_CHECK, GR_CALNO, GR_BAD, GR_TOKEN, GR_CN_CD, GR_TOPER, GR_T_TM,
            GR_T_DT, GR_VAR, GR_LFLAG, GR_QUALITY, GR_MILL, GR_DRIVER, GR_NAME,
            GR_TROLLEY, GR_CARD_NO, GR_RP, GR_JOONA, GR_T_DATE_TIME, GR_DATE_TIME,
            GR_T_WB_NO, GR_WB_NO, GR_TR_NO, GR_STR1, GR_TR_MAKE, GR_VAR_C_CODE,
            GR_FACT_VEH_NO, GR_FIMG, GR_BIMG, GR_TK_FIMG, GR_TK_BIMG,
            GR_MANUAL_TK_NO, GR_YARD_LINE, GR_PTK_NO, GR_PTK_DATE, GR_PTK_TIME,
            GR_PTK_DATE_TIME, GR_PTK_OPR
        )
        SELECT
            @GrossNO, TK_VILL, TK_GROWER, TK_INDNO, TK_INDDT, TK_INDCN, TK_CATEG,
            TK_MODE, CAST(@GDate AS DATE), @GRTIME, @GWeight, @Shift, @Guser,
            @CounterNo, '0', TK_CALNO, TK_BAD, TK_NO, TK_CN_CD, TK_OPR, TK_TIME,
            CAST(TK_DATE AS DATE), TK_VAR, TK_LFLAG, TK_QUALITY, TK_MILL, TK_DRIVER,
            TK_NAME, TK_TROLLEY, TK_CARD_NO, TK_RP, TK_JOONA, TK_DATE_TIME,
            GETDATE(), TK_BRIDG, TK_WB_NO, TK_TR_NO, @WtString, TK_TR_MAKE,
            TK_VAR_C_CODE, TK_FACT_VEH_NO, @FImagName, @BImagName, TK_FIMG, TK_BIMG,
            TK_MANUAL_TK_NO, TK_YARD_LINE, TK_PTK_NO, TK_PTK_DATE, TK_PTK_TIME,
            TK_PTK_DATE_TIME, TK_PTK_OPR
        FROM Token
        WHERE TK_NO = @TokenNo
          AND TK_INDNO = @IndentNo;

        IF @ActualGrossWeight IS NOT NULL
           AND @GrossDeductionPercent IS NOT NULL
           AND @DeductionKg IS NOT NULL
        BEGIN
            INSERT INTO dbo.GROSS_DEDUCTION_DETAIL
                (GR_NO, DEDUCTION_PERCENT, ACTUAL_GROSS_QTL, NET_GROSS_QTL, DEDUCTION_KG)
            VALUES
                (@GrossNO, @GrossDeductionPercent, @ActualGrossWeight, @GWeight, @DeductionKg);
        END

        UPDATE MODEGROUP
        SET GROSS_NO = @GrossNO
        WHERE MODECODE = @ModeGroup;

        IF @IsallowSeq = 0
        BEGIN
            UPDATE MODEGROUP
            SET LASTTOKEN = (CASE WHEN ISNULL(LASTTOKEN, 0) < @TokenNo THEN @TokenNo ELSE LASTTOKEN END)
            WHERE MODECODE = @ModeGroup;
        END

        INSERT INTO TOKEN_DELETE_LOG
            (TK_NO, TK_VILL, TK_GROWER, TK_INDNO, TK_DATE, TK_TIME, TK_SHIFT, TK_OPR, TK_WB_NO, DELETE_DT)
        SELECT
            TK_NO, TK_VILL, TK_GROWER, TK_INDNO, CAST(TK_DATE AS DATE), TK_TIME,
            TK_SHIFT, TK_OPR, TK_WB_NO, FORMAT(GETDATE(), 'DD-MON-YY HH:MM:SS')
        FROM Token
        WHERE TK_NO = @TokenNo
          AND TK_INDNO = @IndentNo;

        DELETE Token
        WHERE TK_NO = @TokenNo
          AND TK_INDNO = @IndentNo;

        UPDATE CARDNUMBER
        SET SC_CRD_RUN_STATUS = 2
        WHERE SC_NUMBER = @CardNo;

        SET @res = @GrossNO;
        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        DECLARE @ErrorMessage NVARCHAR(4000);
        DECLARE @ErrorSeverity INT;
        DECLARE @ErrorState INT;
        SELECT
            @ErrorMessage = ERROR_MESSAGE(),
            @ErrorSeverity = ERROR_SEVERITY(),
            @ErrorState = ERROR_STATE();
        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END
GO
