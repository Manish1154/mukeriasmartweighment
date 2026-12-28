# Loan recovery logic

## Scope and sources

This document describes the supplied `C:\LoanRepository.cs` and
`C:\LoanRecoveryCashRepository.cs` and `D:\LoanRecoveryCalculator.cs` files,
the `CMSDB2627` table definitions for
`Loan`, `Loan_Ded` and `LoanType`, and the supplied `MKDB_2627.dbo.gw_ptare`
procedure. The C# files belong to the `DalmiaGrowerAgriCane` namespace; they
are not part of this workspace.

The model classes, bulk-insert helper and schemas for the recovery header and
audit tables were not supplied. Complete deployment requirements therefore
cannot be confirmed from these sources alone.

## Loan selection and interest inputs

`LoanRepository.GetLoanDetails` reads loans for a division, village, grower and
inclusive loan-type range. It joins `LoanType` on division and type and
`village` on division and village, then orders by loan-type priority and loan
ID. The query does not explicitly filter by loan status or outstanding balance.

For each loan it returns the original and recovered principal, document and
season, society, priority, and interest inputs:

- Pending recorded interest is `lo_intAmt - lo_intRec`.
- The interest rate is `LoanType.lt_intrest` when `Lt_InterestAppFlg = 1`,
  otherwise zero.
- The interest start date is `lo_IntDate`, or `Lo_LoanDate` when
  `lo_IntDate` equals `1900-01-01`.
- When interest applies, days are `DATEDIFF(DAY, start date, realization date)`;
  otherwise they are zero.

The calculator selects loans with principal outstanding, ordered by priority
then loan ID. New interest is principal multiplied by annual rate and
nonnegative days, divided by 100 and 365, rounded to two decimal places using
midpoint-to-even rounding. For each loan, it pays recorded pending interest and
newly accrued interest first, then principal, before moving to the next loan.
Loans with no principal remaining are skipped even when interest is pending.
For cash recovery, a realization date before the interest date requires user
confirmation and adds no new interest.

## Cash recovery posting

`LoanRecoveryCashRepository.ProcessRecovery` expects an entry already
validated by its caller and runs the following in one SQL transaction:

1. Increments `season.S_CASHLDEDVOUCHER` for the division, requiring exactly
   one season row. The update locks that row until transaction completion.
2. Checks `CashLoanRecoveryEntry.RequestId`. If already posted, rolls back the
   counter increment and returns the existing entry ID.
3. Rereads loans and calls `LoanRecoveryCalculator.Allocate`. It rejects
   calculator errors, requires a nonempty back-date confirmation when the
   calculator identifies loans before their last interest date, and recomputes
   the preview token. A changed token requires another dry run.
4. Rejects an empty allocation, a voucher already used by a posted header or
   cash `Loan_Ded` row in the division, and a sheet already used for cash
   deductions in that division.
5. Inserts a posted recovery header, bulk-inserts one `Loan_Ded` row per posted
   allocation, logs old loan values, updates each loan, then logs new values.
6. Commits on success; exceptions trigger a rollback and are propagated.

Cash deductions use `LD_DEDTYPE = 1`. Each `Loan_Ded` row identifies the loan,
grower, division, sheet, document and voucher; it stores total, principal and
interest recovered, interest calculation inputs and dates. The exact bulk
insert mapping must be checked against `LoanRecoverySave`, `AsDataTable` and
the database schema.

For each posted loan, `ApplyRecovery` adds principal paid to `Lo_RecAmount`,
newly accrued interest to `lo_intAmt`, and interest paid to `lo_intRec`.
It changes `lo_IntDate` to the realization date only when accrued interest is
positive. The update must affect exactly one row. `updateLoanRec` is a
separate sheet-based update method for other deduction types; cash posting
uses `ApplyRecovery` instead.

## Viewing recoveries

The search combines new recovery headers with older `Loan_Ded` cash records.
Legacy records are grouped by division, sheet, grower, realization date,
voucher, creator and creation time to the second because old sheet numbers
could be reused. New entries retrieve loan-wise lines by division, sheet,
village and grower. Pending interest before and after a historical payment is
not stored in `Loan_Ded` and cannot be reconstructed by this code.

## Relationship to purchase tare

The supplied `gw_ptare` creates a `MILL_PUR` record from `GROSS`, copies
manual-token, yard-line and pretoken fields, writes a mill purchase log,
deletes the gross record and updates card status. It does not read or update
`Loan`, `Loan_Ded`, or `LoanType`; cash recovery logic is not currently part of
that procedure. The pasted procedure is input for analysis, not a verified
deployed definition.

The proposed integration is in [TARE_LOAN_RECOVERY.sql](CaneDevelopment/Database/TARE_LOAN_RECOVERY.sql)
and [GW_PTARE_LOAN_RECOVERY.sql](CaneDevelopment/Database/GW_PTARE_LOAN_RECOVERY.sql).
First apply [MILL_PUR_PURCHY_FEE.sql](CaneDevelopment/Database/MILL_PUR_PURCHY_FEE.sql),
then the loan procedure in `CMSDB2627`, then the tare procedure and updated
[VIB_MILL_PUR view](CaneDevelopment/Database/VIB_MILL_PUR.sql) in `MKDB_2627`.
Review the deployed objects and test in an isolated environment before applying
any of them. The separately requested [column alteration](CaneDevelopment/Database/ALTER_LOAN_DED_PURNO.sql)
is optional: the existing `numeric(10, 0)` fits a `numeric(9, 0)`
mill-purchase number.

The proposed tare flow considers all loan types and uses the calculator's
priority, interest and principal rules. Backdated tare charges no new interest;
no-principal loans are skipped. The configured `Season.PurchyFee` is reserved
first, capped at `M_AMOUNT`, and the remainder is available for loan recovery.
`M_AMOUNT` stays unchanged; `M_PurchyFee` records the charged fee, `M_LOAN`
records principal recovered, and `M_INTAMT` records interest recovered.
`M_FINAL_AMT` is the amount left after these deductions, with a floor of zero.
Existing rows receive zero for both new columns and are not recalculated.
`LD_PURNO` is the mill-purchase
number, not the indent number; the indent is passed separately and checked
against the purchase. Deduction type is 1, sheet numbers use the cash-recovery
season counter, and `ld_cr_by` is 99 as requested.

For example, with zero Purchy Fee, no interest and a first loan balance of
600, an amount of 500 leaves 100 outstanding. A later amount of 700 recovers
that 100 first, then up to 600 from the next loan. Interest accrued between
transactions is paid before the remaining principal.

## Integration and verification points

- The supplied loan tables are in `CMSDB2627`, while tare is in `MKDB_2627`.
  Confirm server placement, permissions, division mapping and transaction
  boundaries before implementing cross-database recovery.
- The cash transaction serializes postings using its season row, but its loan
  read has no explicit update locks or optimistic balance predicate. Other
  workflows updating the same loans could change balances between read and
  update; concurrency control must cover all participating writers.
- In the supplied `gw_ptare`, a missing mode group returns after starting a
  transaction without an explicit rollback. The procedure also does not check
  whether the `MILL_PUR` insert selected a gross row before continuing.
- `Loan.DIVN` is `varchar(5)` while `Loan_Ded.LD_DIVN` is `varchar(3)`.
  Confirm actual division codes and prevent truncation on deduction inserts.
- Confirm the current schemas and unique constraints for `season`,
  `CashLoanRecoveryEntry` and `Loan_logs`, and the deployed `Loan_Ded` bulk
  insert mapping. Verify whether writers outside this screen enforce voucher
  and sheet uniqueness.
- Tare deductions use `LD_DEDTYPE = 1`, so the supplied cash-recovery search
  treats them as legacy cash entries. The proposed tare procedure does not
  write `Loan_logs` audit records.
- `M_AMOUNT` remains the original amount. Verify that the downstream payment
  process uses `M_FINAL_AMT`, or subtracts the fee and both loan amounts
  exactly once; it was not supplied or changed here. Older rows have zero in
  `M_FINAL_AMT` and require separate handling by any downstream consumer.
- Verify interest calculation, rounding, idempotency, concurrency, rollback,
  permissions and cross-database execution end-to-end before financial use.
