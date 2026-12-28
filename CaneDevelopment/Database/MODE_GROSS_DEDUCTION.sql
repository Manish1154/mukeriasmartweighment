USE [MKDB_2627]
GO

IF COL_LENGTH('dbo.MODES', 'MD_GR_DEDUCT_PER') IS NULL
    ALTER TABLE dbo.MODES ADD MD_GR_DEDUCT_PER NUMERIC(5, 2)
        CONSTRAINT DF_MODES_MD_GR_DEDUCT_PER DEFAULT (0) WITH VALUES;
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [dbo].[VIB_MODES] AS
SELECT [MD_CODE],
       [MD_NAME],
       [MD_SYS_NM],
       [MD_HNAME],
       [MD_WEIGHT],
       [MD_NO_PUR],
       [MD_HADA],
       [MD_MIN_WT],
       [MD_GROUP],
       [MD_MAX_TARE_LIMIT],
       [MD_MAX_GROSS],
       [MD_MIN_TARE],
       [MD_MIN_GR],
       [MD_MAX_GR],
       [MD_MIN_TR],
       [MD_MAX_TR],
       [MD_MIN_NT],
       [MD_MAX_NT],
       [MD_HNAME_U],
       [MD_UNAME],
       [MD_CODE_IVR],
       [MD_WEIGHT_BIH],
       [MD_GROUP] AS [MD_CODE_GRP],
       [MD_CODE_AKS],
       [MD_FREE_SHIFT],
       [MD_MINTOKWEIGHT],
       [MD_SEQ_FREE],
       [MD_CHALLAN_FREE],
       [MD_GR_DEDUCT_PER]
FROM [dbo].[MODES]
GO
