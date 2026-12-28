USE [MKDB_2627]
GO

IF COL_LENGTH('dbo.MILL_PUR', 'M_SMP_RATE') IS NULL
    ALTER TABLE dbo.MILL_PUR ADD M_SMP_RATE numeric(6, 2) NULL;
IF COL_LENGTH('dbo.MILL_PUR', 'M_TOT_RATE') IS NULL
    ALTER TABLE dbo.MILL_PUR ADD M_TOT_RATE numeric(6, 2) NULL;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[gw_ptare]
    @indentno numeric(18, 0),
    @shift varchar(30),
    @counterno numeric(9, 0),
    @tdate datetime,
    @ttime varchar(30),
    @grossslipno numeric(9, 0),
    @villcode int,
    @growercode int,
    @gweight numeric(12, 2),
    @tweight numeric(12, 2),
    @jweight numeric(12, 2),
    @fweight numeric(12, 2),
    @mamount numeric(12, 2),
    @msmpamount numeric(12, 2),
    @fimagname varchar(50),
    @bimagname varchar(50),
    @modegroup numeric(9, 0),
    @gstate numeric(9, 0),
    @exitcounter numeric(9, 0),
    @wtstring varchar(30),
    @guser varchar(30),
    @cardno varchar(30),
    @gsoc numeric(9, 0),
    @slipno numeric(9, 0),
    @MILLNUMBER numeric(9, 0),
    @res varchar(30) OUTPUT,
    @SmpRate numeric(6, 2) = NULL,
    @TotalRate numeric(6, 2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @millno numeric(18, 0);
        SELECT @millno = ISNULL(MILLPUR_NO, 0)
        FROM dbo.MODEGROUP WITH (UPDLOCK, HOLDLOCK)
        WHERE MODECODE = @modegroup;
        IF @millno IS NULL
            THROW 50000, 'MODE GROUP NOT VALID', 1;
        SET @millno = @millno + 1;

        DECLARE @seasonRows int, @configuredFee numeric(5, 2);
        DECLARE @purchyFee numeric(12, 2), @loanBudget numeric(12, 2);
        SELECT @seasonRows = COUNT(*), @configuredFee = MIN(PurchyFee)
        FROM dbo.Season WITH (HOLDLOCK);
        IF @seasonRows <> 1 OR @configuredFee IS NULL OR @configuredFee < 0
            THROW 50000, 'INVALID SEASON PURCHY FEE', 1;
        IF @mamount IS NULL OR @mamount < 0
            THROW 50000, 'INVALID PURCHASE AMOUNT', 1;
        SET @purchyFee = CASE WHEN @configuredFee > @mamount THEN @mamount ELSE @configuredFee END;
        SET @loanBudget = @mamount - @purchyFee;

        INSERT INTO dbo.MILL_PUR
            (m_number, m_vill, m_grow, m_soc, m_centre, m_divn, m_date, m_mode,
             m_categ, m_var, m_ind_no, m_ind_dt, m_ind_cn, m_gross, m_tare,
             m_joona, m_amount, m_smp_amt, m_premium, m_o_gross, m_o_tare,
             m_o_joona, m_o_amount, m_o_smpamt, m_cal_no, m_bridg, m_shift,
             m_bad_cane, m_lflag, m_ftn, m_col, m_tok_no, m_tok_opr,
             m_tok_dt, m_tok_tm, m_gros_no, m_gros_opr, m_gros_dt,
             m_gros_tm, m_tare_opr, m_tare_dt, m_tare_tm, m_trolley, m_tag,
             m_payflg, m_payamt, m_loan, m_intamt, m_b_loan, m_rdfund,
             m_cashier, m_pay_vr, m_name, m_pay_lock, m_w_clerk, m_stamp,
             m_truck, m_quality, m_mill, m_driver, m_rp, m_reprint,
             m_card_no, m_gross_categ, m_gross_bad_cane, m_token_joona,
             m_t_date_time, m_gr_date_time, m_tr_date_time, m_t_wb_no,
             m_gr_wb_no, m_tr_wb_no, m_str1, m_str2, m_tr_make,
             m_var_c_code, m_kacha_no, m_fact_veh_no, m_fimg, m_bimg,
             m_gr_fimg, m_gr_bimg, m_tk_fimg, m_tk_bimg, M_MANUAL_TK_NO,
             M_YARD_LINE, M_PTK_NO, M_PTK_DATE, M_PTK_TIME, M_PTK_DATE_TIME, M_PTK_OPR,
             M_PurchyFee, M_FINAL_AMT, M_SMP_RATE, M_TOT_RATE)
        SELECT @millno, gr_vill, gr_growr, @gsoc, gr_cn_cd, 'IS', CAST(@tdate AS date),
               gr_mode, gr_categ, gr_var, gr_indno, gr_inddt, gr_indcn, @gweight,
               @tweight, @jweight, @mamount, @msmpamount, 0, @gweight, @tweight,
               @jweight, @mamount, @msmpamount, gr_calno, @counterno, @shift, gr_bad,
               gr_lflag, 0, 0, gr_token, gr_toper, CAST(gr_t_dt AS date), gr_t_tm,
               gr_no, gr_opr, CAST(gr_date AS date), gr_time, @guser, CAST(@tdate AS date),
               @ttime, gr_trolley, '0', '0', '0', '0', '0', '0', '0', ' ', '0',
               gr_name, '0', @guser, '1', ' ', gr_quality, gr_mill, gr_driver,
               gr_rp, '0', gr_card_no, gr_categ, gr_bad, gr_joona,
               gr_t_date_time, gr_date_time, GETDATE(), gr_t_wb_no, gr_wb_no,
               @counterno, gr_str1, @wtstring, gr_tr_make, gr_var_c_code,
               gr_kacha_no, gr_fact_veh_no, @fimagname, @bimagname, gr_fimg,
               gr_bimg, gr_tk_fimg, gr_tk_bimg, GR_MANUAL_TK_NO, GR_YARD_LINE,
               GR_PTK_NO, GR_PTK_DATE, GR_PTK_TIME, GR_PTK_DATE_TIME, GR_PTK_OPR,
               @purchyFee, @loanBudget, @SmpRate, @TotalRate
        FROM dbo.GROSS
        WHERE gr_no = @grossslipno AND gr_indno = @indentno
          AND gr_vill = @villcode AND gr_growr = @growercode;
        IF @@ROWCOUNT <> 1
            THROW 50000, 'GROSS RECORD NOT FOUND OR DOES NOT MATCH GROWER', 1;

        DECLARE @divn varchar(5);
        DECLARE @principal numeric(12, 2), @interest numeric(12, 2);
        SELECT @divn = M_DIVN FROM dbo.MILL_PUR WHERE M_NUMBER = @millno;
        EXEC dbo.GW_TARE_LOAN_RECOVERY
            @divn = @divn, @village = @villcode, @grower = @growercode,
            @society = @gsoc, @millno = @millno, @indentno = @indentno,
            @realizationdate = @tdate, @amount = @loanBudget,
            @principalRecovered = @principal OUTPUT, @interestRecovered = @interest OUTPUT;

        UPDATE dbo.MILL_PUR
        SET M_LOAN_DEDUCT = @principal, M_INTAMT_DEDUCT = @interest,
            M_FINAL_AMT = CASE WHEN @loanBudget - @principal - @interest < 0 THEN 0
                               ELSE @loanBudget - @principal - @interest END
        WHERE M_NUMBER = @millno;

        UPDATE dbo.MODEGROUP SET MILLPUR_NO = @millno WHERE MODECODE = @modegroup;

        INSERT INTO dbo.mill_pur_log
            (m_number, m_date, m_centre, m_soc, m_mode, m_vill, m_grow,
             m_categ, m_gross, m_tare, m_joona, m_amount, m_smp_amt,
             m_ind_no, m_var, m_tare_tm, m_gros_dt, m_gros_tm, m_w_clerk,
             m_tare_opr, m_rp, m_bad_cane, m_cart_cnt, m_trolley_cnt,
             m_trolla_cnt, m_remark, m_enc_str, m_centre_hht,
             m_g_unique_no, m_remark2, m_challan, m_truck, m_iss_type)
        SELECT m_number, CAST(m_date AS date), m_centre, m_soc, m_mode, m_vill,
               m_grow, m_categ, m_gross, m_tare, m_joona, m_amount, m_smp_amt,
               m_ind_no, m_var, m_tare_tm, CAST(m_gros_dt AS date), m_gros_tm,
               m_w_clerk, m_tare_opr, m_rp, m_bad_cane, m_cart_cnt,
               m_trolley_cnt, '0', m_remark, m_enc_str, m_centre_hht,
               m_g_unique_no, m_remark2, m_challan, m_truck, m_iss_type
        FROM dbo.MILL_PUR WHERE m_number = @millno;

        DELETE FROM dbo.GROSS WHERE gr_no = @grossslipno AND gr_indno = @indentno;
        IF @@ROWCOUNT <> 1
            THROW 50000, 'GROSS RECORD NOT REMOVED', 1;

        UPDATE dbo.cardnumber SET sc_crd_run_status = 3 WHERE sc_number = @cardno;
        SET @res = CONVERT(varchar(30), @millno);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
