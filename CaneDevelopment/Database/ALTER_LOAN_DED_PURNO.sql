USE [CMSDB2627]
GO

-- Optional: mill-purchase numbers fit in the existing numeric(10, 0) column.
-- Review dependent indexes, views and procedures before applying.
ALTER TABLE dbo.Loan_Ded ALTER COLUMN ld_purno numeric(13, 0) NOT NULL;
GO
