USE [MKDB_2627]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID(N'dbo.PreToken', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PreToken](
        [PTK_NO] [numeric](8, 0) NOT NULL,
        [PTK_VILL] [int] NOT NULL CONSTRAINT [DF_PreToken_PTK_VILL] DEFAULT ((0)),
        [PTK_GROWER] [int] NOT NULL CONSTRAINT [DF_PreToken_PTK_GROWER] DEFAULT ((0)),
        [PTK_INDNO] [numeric](13, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_INDNO] DEFAULT ((0)),
        [PTK_INDDT] [date] NOT NULL CONSTRAINT [DF_PreToken_PTK_INDDT] DEFAULT ('01-Jan-1900'),
        [PTK_INDCN] [numeric](4, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_INDCN] DEFAULT ((0)),
        [PTK_CATEG] [numeric](2, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_CATEG] DEFAULT ((0)),
        [PTK_VAR] [numeric](5, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_VAR] DEFAULT ((0)),
        [PTK_MODE] [numeric](2, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_MODE] DEFAULT ((0)),
        [PTK_DATE] [date] NOT NULL CONSTRAINT [DF_PreToken_PTK_DATE] DEFAULT ('01-Jan-1900'),
        [PTK_TIME] [numeric](4, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_TIME] DEFAULT ((0)),
        [PTK_SHIFT] [varchar](1) NOT NULL CONSTRAINT [DF_PreToken_PTK_SHIFT] DEFAULT (' '),
        [PTK_OPR] [varchar](10) NULL,
        [PTK_BRIDG] [numeric](2, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_BRIDG] DEFAULT ((0)),
        [PTK_CALNO] [numeric](2, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_CALNO] DEFAULT ((0)),
        [PTK_BAD] [numeric](1, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_BAD] DEFAULT ((0)),
        [PTK_CN_CD] [numeric](4, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_CN_CD] DEFAULT ((0)),
        [PTK_LFLAG] [numeric](1, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_LFLAG] DEFAULT ((0)),
        [PTK_QUALITY] [numeric](1, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_QUALITY] DEFAULT ((0)),
        [PTK_MILL] [numeric](1, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_MILL] DEFAULT ((0)),
        [PTK_DRIVER] [varchar](20) NOT NULL CONSTRAINT [DF_PreToken_PTK_DRIVER] DEFAULT (' '),
        [PTK_TROLLEY] [varchar](10) NOT NULL CONSTRAINT [DF_PreToken_PTK_TROLLEY] DEFAULT (' '),
        [PTK_NAME] [varchar](50) NOT NULL CONSTRAINT [DF_PreToken_PTK_NAME] DEFAULT (''),
        [PTK_CARD_NO] [numeric](9, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_CARD_NO] DEFAULT ((0)),
        [PTK_CARDFLAG] [numeric](1, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_CARDFLAG] DEFAULT ((0)),
        [PTK_RP] [numeric](1, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_RP] DEFAULT ((0)),
        [T_TOKEN_JOONA] [numeric](11, 3) NOT NULL CONSTRAINT [DF_PreToken_T_TOKEN_JOONA] DEFAULT ((0)),
        [PTK_JOONA] [numeric](11, 3) NOT NULL CONSTRAINT [DF_PreToken_PTK_JOONA] DEFAULT ((0)),
        [PTK_DATE_TIME] [datetime] NOT NULL CONSTRAINT [DF_PreToken_PTK_DATE_TIME] DEFAULT ('01-Jan-1900'),
        [PTK_WB_NO] [numeric](2, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_WB_NO] DEFAULT ((0)),
        [PTK_TR_NO] [varchar](10) NOT NULL CONSTRAINT [DF_PreToken_PTK_TR_NO] DEFAULT (' '),
        [PTK_VERIFY] [numeric](1, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_VERIFY] DEFAULT ((0)),
        [PTK_TR_MAKE] [varchar](10) NOT NULL CONSTRAINT [DF_PreToken_PTK_TR_MAKE] DEFAULT (' '),
        [PTK_VAR_C_CODE] [varchar](10) NOT NULL CONSTRAINT [DF_PreToken_PTK_VAR_C_CODE] DEFAULT (' '),
        [PTK_MANUAL_TK_NO] [numeric](9, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_MANUAL_TK_NO] DEFAULT ((0)),
        [PTK_FACT_VEH_NO] [numeric](9, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_FACT_VEH_NO] DEFAULT ((0)),
        [PTK_FIMG] [varchar](50) NULL,
        [PTK_BIMG] [varchar](50) NULL,
        [PTK_DIVN] [varchar](2) NOT NULL CONSTRAINT [DF_PreToken_PTK_DIVN] DEFAULT ('P4'),
        [PTK_TIMESTAMP] [datetime] NOT NULL CONSTRAINT [DF_PreToken_PTK_TIMESTAMP] DEFAULT (getdate()),
        [ISWEB] [numeric](1, 0) NULL CONSTRAINT [DF_PreToken_ISWEB] DEFAULT ((0)),
        [PTK_SUBMODE] [numeric](2, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_SUBMODE] DEFAULT ((0)),
        [PTK_YARD_LINE] [numeric](2, 0) NOT NULL CONSTRAINT [DF_PreToken_PTK_YARD_LINE] DEFAULT ((0)),
        CONSTRAINT [PK_PreToken] PRIMARY KEY CLUSTERED ([PTK_NO] ASC)
            WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF,
                  ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF)
    ) ON [PRIMARY]
END
GO

CREATE OR ALTER VIEW dbo.VIEW_PRE_TOKEN_PRINT
AS
SELECT
    C.G_UNI_CODE, E.VR_NAME, D.NAME, FORMAT(GETDATE(), 'dd/MM/yyyy HH:mm') AS PRINTDT,
    B.V_NAME, C.G_NAME, C.G_FATHER,
    A.PTK_NO, A.PTK_VILL, A.PTK_GROWER,
    A.PTK_INDNO, A.PTK_INDDT, A.PTK_INDCN,
    CASE A.PTK_CATEG
        WHEN 0 THEN 'BURNT'
        WHEN 10 THEN 'EARLY'
        WHEN 20 THEN 'GENERAL'
        WHEN 30 THEN 'REJECTED'
    END AS PTK_CATEG,
    FORMAT(A.PTK_DATE_TIME, 'HH:mm') AS PTK_DATE_TIME,
    A.PTK_VAR, A.PTK_MODE, J.MD_NAME,
    A.PTK_DATE,
    STUFF(RIGHT('0000' + CAST(A.PTK_TIME AS VARCHAR(4)), 4), 3, 0, ':') AS PTK_TIME,
    A.PTK_SHIFT, A.PTK_OPR, A.PTK_BRIDG,
    A.PTK_CALNO, A.PTK_BAD, A.PTK_CN_CD,
    I.C_NAME, A.PTK_LFLAG, A.PTK_QUALITY,
    A.PTK_MILL, A.PTK_DRIVER, A.PTK_TROLLEY,
    A.PTK_NAME, A.PTK_CARDFLAG, A.PTK_RP,
    H.CANE_TYPE_NAME, A.T_TOKEN_JOONA, A.PTK_JOONA,
    A.PTK_WB_NO, A.PTK_TR_NO, A.PTK_VERIFY,
    A.PTK_TR_MAKE, A.PTK_VAR_C_CODE,
    A.PTK_MANUAL_TK_NO, A.PTK_FACT_VEH_NO,
    A.PTK_FIMG, A.PTK_BIMG, A.PTK_DIVN,
    A.PTK_TIMESTAMP, A.ISWEB, A.PTK_SUBMODE,
    A.PTK_CARD_NO,
    (vu.USER_LOGIN + ' / ' + vu.USER_NAME) AS PTK_OPR_NAME,
    (CAST(soc.SO_CODE AS VARCHAR(10)) + ' / ' + soc.SO_NAME) AS PTK_SOC_NAME,
    (CAST(I.C_CODE AS VARCHAR(10)) + ' / ' + I.C_NAME) AS PTK_C_NAME,
    dbo.GetLatestReprintText('PR-PT', A.PTK_NO) AS PTK_REPRINT,
    A.PTK_YARD_LINE,
    CONVERT(VARCHAR(8), A.PTK_DATE_TIME, 108) AS PTK_PRINT_TIME
FROM dbo.PreToken A
INNER JOIN dbo.VILLAGE B ON A.PTK_VILL = B.V_CODE
INNER JOIN dbo.GROWER C ON A.PTK_VILL = C.G_VILL AND A.PTK_GROWER = C.G_CODE
INNER JOIN dbo.CROPCONDITION D ON D.CODE = A.PTK_QUALITY
INNER JOIN dbo.Variety E ON E.VR_CODE = A.PTK_VAR
INNER JOIN dbo.CANE_TYPE H ON H.CANE_TYPE_CD = A.PTK_RP
INNER JOIN dbo.CENTRE I ON I.C_CODE = A.PTK_INDCN
INNER JOIN dbo.MODES J ON J.MD_CODE = A.PTK_MODE
INNER JOIN dbo.VIBUSERS vu ON vu.USER_LOGIN = A.PTK_OPR
INNER JOIN dbo.ISSUED isu ON isu.IS_NO = A.PTK_INDNO
INNER JOIN dbo.Society soc ON soc.SO_CODE = isu.IS_SOC;
GO

CREATE OR ALTER PROCEDURE [dbo].[GW_PRETOKEN] (
    @indentno NUMERIC(18, 0),
    @centercode NUMERIC(9, 0),
    @counterno NUMERIC(9, 0),
    @shift VARCHAR(1),
    @villcode INT,
    @growercode INT,
    @canecategory NUMERIC(9, 0),
    @canequality NUMERIC(9, 0),
    @varietycode NUMERIC(9, 0),
    @trollyno VARCHAR(30),
    @fimg VARCHAR(50),
    @bimg VARCHAR(50),
    @cane_type NUMERIC(9, 2),
    @bdcd VARCHAR(30),
    @tdate DATETIME,
    @tuser VARCHAR(30),
    @tmode NUMERIC(9, 0),
    @modegrp NUMERIC(9, 0),
    @driver VARCHAR(30),
    @token_joona NUMERIC(1, 0),
    @make VARCHAR(30),
    @var_c_code VARCHAR(30),
    @manual_tk_no NUMERIC(9, 0),
    @fact_veh_no NUMERIC(9, 0),
    @tktime NUMERIC(9, 0),
    @gname VARCHAR(30),
    @submode NUMERIC(9, 0),
    @VARIETYSLIP NUMERIC(9, 0),
    @yard_line NUMERIC(2, 0),
    @res VARCHAR(30) OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @pretokenno NUMERIC(18, 0);
        DECLARE @yardtoken NUMERIC(9, 0);
        DECLARE @lastyardtoken NUMERIC(9, 0);
        DECLARE @lockResult INT;
        DECLARE @lockResource NVARCHAR(255);

        IF @manual_tk_no IS NULL OR @manual_tk_no < 1
        BEGIN
            SET @res = 'MANUAL TOKEN INVALID';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        IF @yard_line IS NULL OR @yard_line < 1 OR @yard_line > 99
        BEGIN
            SET @res = 'YARD LINE INVALID';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        SET @lockResource = 'GW_PRETOKEN_MANUAL_' + CONVERT(VARCHAR(9), @manual_tk_no);
        EXEC @lockResult = sys.sp_getapplock
            @Resource = @lockResource,
            @LockMode = 'Exclusive',
            @LockOwner = 'Transaction',
            @LockTimeout = 10000;
        IF @lockResult < 0
        BEGIN
            SET @res = 'MANUAL TOKEN LOCK FAILED';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM dbo.PreToken WITH (HOLDLOCK)
                   WHERE PTK_MANUAL_TK_NO = @manual_tk_no AND PTK_DELETE = 0)
           OR EXISTS (SELECT 1 FROM dbo.TOKEN WITH (HOLDLOCK) WHERE TK_MANUAL_TK_NO = @manual_tk_no)
           OR EXISTS (SELECT 1 FROM dbo.GROSS WITH (HOLDLOCK) WHERE GR_MANUAL_TK_NO = @manual_tk_no)
           OR EXISTS (SELECT 1 FROM dbo.MILL_PUR WITH (HOLDLOCK) WHERE M_MANUAL_TK_NO = @manual_tk_no)
        BEGIN
            SET @res = 'MANUAL TOKEN ALREADY EXISTS';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        SELECT @yardtoken = ISNULL(YTOKEN, 0),
               @lastyardtoken = ISNULL(LASTYTOKEN, 0)
        FROM dbo.MODEGROUP WITH (UPDLOCK, HOLDLOCK)
        WHERE MODECODE = @modegrp;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @res = 'MODE GROUP NOT VALID';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        SET @pretokenno = CASE
            WHEN @yardtoken > @lastyardtoken THEN @yardtoken
            ELSE @lastyardtoken + 1
        END;

        IF @pretokenno > 99999999
        BEGIN
            SET @res = 'PRETOKEN NUMBER LIMIT EXCEEDED';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        UPDATE dbo.ISSUED
        SET IS_STATUS = 11
        WHERE IS_NO = @indentno
          AND IS_STATUS = 0;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @res = 'INDENT NOT AVAILABLE';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        INSERT INTO dbo.PreToken
            (PTK_NO, PTK_VILL, PTK_GROWER, PTK_INDNO, PTK_INDDT, PTK_INDCN,
             PTK_CATEG, PTK_VAR, PTK_MODE, PTK_DATE, PTK_TIME, PTK_SHIFT, PTK_OPR,
             PTK_BRIDG, PTK_CALNO, PTK_BAD, PTK_CN_CD, PTK_LFLAG, PTK_QUALITY,
             PTK_MILL, PTK_DRIVER, PTK_TROLLEY, PTK_NAME, PTK_CARD_NO,
             PTK_CARDFLAG, PTK_RP, T_TOKEN_JOONA, PTK_JOONA, PTK_DATE_TIME,
             PTK_WB_NO, PTK_TR_NO, PTK_VERIFY, PTK_TR_MAKE, PTK_VAR_C_CODE,
             PTK_MANUAL_TK_NO, PTK_FACT_VEH_NO, PTK_FIMG, PTK_BIMG, PTK_SUBMODE, PTK_YARD_LINE, PTK_DELETE)
        SELECT @pretokenno, @villcode, @growercode, @indentno, IS_DS_DT, IS_CENTRE,
               @canecategory, @varietycode, @tmode, CAST(@tdate AS date), @tktime, @shift,
               @tuser, @counterno, IS_CAL_NO, @bdcd, @centercode, 0,
               @canequality, 0, @driver, @trollyno, @gname, 0, 0, @cane_type,
               @token_joona, @token_joona, GETDATE(), @counterno, '0', '0', @make,
               @var_c_code, @manual_tk_no, @fact_veh_no, @fimg, @bimg, @submode, @yard_line, 0
        FROM dbo.ISSUED
        WHERE IS_NO = @indentno;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @res = 'PRETOKEN NOT GENERATED';
            ROLLBACK TRANSACTION;
            RETURN;
        END

        UPDATE dbo.MODEGROUP
        SET LASTYTOKEN = @pretokenno
        WHERE MODECODE = @modegrp;

        SET @res = CONVERT(VARCHAR(30), @pretokenno);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrorMessage NVARCHAR(4000);
        DECLARE @ErrorSeverity INT;
        DECLARE @ErrorState INT;

        SELECT @ErrorMessage = ERROR_MESSAGE(),
               @ErrorSeverity = ERROR_SEVERITY(),
               @ErrorState = ERROR_STATE();

        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END
GO
