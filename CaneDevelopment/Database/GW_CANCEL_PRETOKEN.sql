CREATE OR ALTER PROCEDURE dbo.GW_CANCEL_PRETOKEN
    @pretokenno NUMERIC(8, 0),
    @indentno NUMERIC(13, 0),
    @pretokenversion BINARY(8)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM dbo.PreToken
        WHERE PTK_NO = @pretokenno
          AND PTK_INDNO = @indentno
          AND PTK_ROW_VERSION = @pretokenversion
          AND PTK_DELETE = 0;

        IF @@ROWCOUNT <> 1
            THROW 50001, 'PRETOKEN NOT FOUND, CHANGED OR ALREADY USED; RELOAD IT', 1;

        UPDATE dbo.ISSUED
        SET IS_STATUS = 0
        WHERE IS_NO = @indentno AND IS_STATUS = 11;

        IF @@ROWCOUNT <> 1
            THROW 50000, 'PRETOKEN INDENT NOT AVAILABLE', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
