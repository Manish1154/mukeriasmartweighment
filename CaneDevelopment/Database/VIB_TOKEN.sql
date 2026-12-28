USE [MKDB_2627]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [dbo].[VIB_TOKEN] AS
SELECT [TK_NO],
       [TK_VILL],
       [TK_GROWER],
       [TK_INDNO],
       [TK_INDDT],
       [TK_INDCN],
       [TK_CATEG],
       [TK_VAR],
       [TK_MODE],
       [TK_DATE],
       [TK_TIME],
       [TK_SHIFT],
       [TK_OPR],
       [TK_BRIDG],
       [TK_CALNO],
       [TK_BAD],
       [TK_CN_CD],
       [TK_LFLAG],
       [TK_QUALITY],
       [TK_MILL],
       [TK_DRIVER],
       [TK_TROLLEY],
       [TK_NAME],
       [TK_CARD_NO],
       [TK_CARDFLAG],
       [TK_RP],
       [T_TOKEN_JOONA],
       [TK_JOONA],
       [TK_DATE_TIME],
       [TK_WB_NO],
       [TK_TR_NO],
       [TK_VERIFY],
       [TK_TR_MAKE],
       [TK_VAR_C_CODE],
       [TK_FACT_VEH_NO],
       [TK_FIMG],
       [TK_BIMG],
       [TK_DIVN],
       [TK_TIMESTAMP],
       [ISWEB],
       [TK_SUBMODE],
       [TK_MANUAL_TK_NO],
       [TK_YARD_LINE],
       [TK_PTK_NO],
       [TK_PTK_DATE],
       [TK_PTK_TIME],
       [TK_PTK_DATE_TIME],
       [TK_PTK_OPR]
FROM [dbo].[TOKEN]
GO
