USE [ISLDB_2627_B]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[GW_B_UPDATE_TK_RATE]
    @GrossSlipNo NUMERIC(8, 0),
    @ChallanNo NUMERIC(13, 0)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CentreCode NUMERIC(4, 0);

    SELECT @CentreCode = T_CENTRE
    FROM dbo.TRUCKDAT
    WHERE T_GETPASS = @GrossSlipNo
      AND T_CHALLAN = @ChallanNo;

    IF @CentreCode IS NULL
    BEGIN
        RAISERROR('Matching truckdat transaction was not found.', 16, 1);
        RETURN;
    END;

    IF (SELECT COUNT(*) FROM dbo.CenterRate WHERE c_code = @CentreCode) <> 1
    BEGIN
        RAISERROR('Exactly one CenterRate row is required for the transaction centre.', 16, 1);
        RETURN;
    END;

    UPDATE td
    SET td.T_RATE = cr.c_rate
    FROM dbo.TRUCKDAT AS td
    INNER JOIN dbo.CenterRate AS cr
        ON cr.c_code = td.T_CENTRE
    WHERE td.T_GETPASS = @GrossSlipNo
      AND td.T_CHALLAN = @ChallanNo;

    IF @@ROWCOUNT <> 1
    BEGIN
        RAISERROR('T_RATE was not updated for exactly one truckdat transaction.', 16, 1);
        RETURN;
    END;
END
GO
