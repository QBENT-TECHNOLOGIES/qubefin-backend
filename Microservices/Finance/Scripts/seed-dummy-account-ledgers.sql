/*
  Dummy chart of accounts for testing the Loan product "Ledger Mapping" dropdowns.
  Tables: Finance.Tbl_AccountHead -> Finance.Tbl_AccountGroup -> Finance.Tbl_AccountLedger

  - Inserts what is missing, in order: account heads, account groups, then ledgers.
  - Safe to run more than once: a head is skipped when a head with that name exists, and a
    group or ledger is skipped when its Code already exists.
  - Dummy groups use codes 'DUM-xx' and dummy ledgers use codes 'DUM-xxxx', so they are easy to find
    and remove (see the end of the file).
  - CreatedBy uses the first user in Auth.Tbl_User.
  Run it in SSMS against the TEST database. Do not run it on production.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @CreatedBy uniqueidentifier = (SELECT TOP (1) Id FROM Auth.Tbl_User ORDER BY CreatedOn);
IF @CreatedBy IS NULL
BEGIN
    RAISERROR('No user found in Auth.Tbl_User; cannot set CreatedBy.', 16, 1);
    RETURN;
END

BEGIN TRAN;

/* 1. Account heads ---------------------------------------------------------------------------- */
DECLARE @Heads TABLE (Name nvarchar(50));
INSERT INTO @Heads (Name) VALUES ('Assets'), ('Liabilities'), ('Income'), ('Expenses');

INSERT INTO Finance.Tbl_AccountHead (Id, Name, IsSystemDefined, CreatedBy, CreatedOn)
SELECT NEWID(), h.Name, 0, @CreatedBy, GETDATE()
FROM @Heads h
WHERE NOT EXISTS (SELECT 1 FROM Finance.Tbl_AccountHead x WHERE x.Name = h.Name);
PRINT CONCAT(@@ROWCOUNT, ' account head(s) inserted.');

/* 2. Account groups --------------------------------------------------------------------------- */
DECLARE @Groups TABLE (RowNo int IDENTITY(1,1), Code nvarchar(10), Name nvarchar(50), HeadName nvarchar(50));
INSERT INTO @Groups (Code, Name, HeadName) VALUES
 ('DUM-LA', 'Loans and Advances',  'Assets'),
 ('DUM-CB', 'Cash and Bank',       'Assets'),
 ('DUM-DT', 'Duties and Taxes',    'Liabilities'),
 ('DUM-DI', 'Direct Income',       'Income'),
 ('DUM-IE', 'Indirect Expenses',   'Expenses');

DECLARE @GroupSeq int = ISNULL((SELECT MAX(CodeSequence) FROM Finance.Tbl_AccountGroup), 0);

INSERT INTO Finance.Tbl_AccountGroup (Id, Name, CodeSequence, Code, AccHeadId, ParentId, IsSystemDefined, CreatedBy, CreatedOn)
SELECT NEWID(), g.Name, @GroupSeq + ROW_NUMBER() OVER (ORDER BY g.RowNo), g.Code,
       (SELECT TOP (1) h.Id FROM Finance.Tbl_AccountHead h WHERE h.Name = g.HeadName),
       NULL, 0, @CreatedBy, GETDATE()
FROM @Groups g
WHERE NOT EXISTS (SELECT 1 FROM Finance.Tbl_AccountGroup x WHERE x.Code = g.Code);
PRINT CONCAT(@@ROWCOUNT, ' account group(s) inserted.');

/* 3. Account ledgers -------------------------------------------------------------------------- */
DECLARE @Ledgers TABLE (RowNo int IDENTITY(1,1), Code nvarchar(50), Description nvarchar(100), Alias nvarchar(100), GroupCode nvarchar(10));
INSERT INTO @Ledgers (Code, Description, Alias, GroupCode) VALUES
 ('DUM-1001', 'Loan Principal - Members',              'Loan Principal',        'DUM-LA'),
 ('DUM-1002', 'Interest Receivable',                   'Interest Receivable',   'DUM-LA'),
 ('DUM-1003', 'Processing Fees Receivable',            'Processing Fees',       'DUM-LA'),
 ('DUM-1004', 'Documentation Charges Receivable',      'Documentation Charges', 'DUM-LA'),
 ('DUM-1005', 'Insurance Premium Receivable',          'Insurance Receivable',  'DUM-LA'),
 ('DUM-1101', 'Cash in Hand',                          'Cash',                  'DUM-CB'),
 ('DUM-1102', 'Bank - Collection Account',             'Collection Bank',       'DUM-CB'),
 ('DUM-2001', 'SGST Payable',                          'SGST',                  'DUM-DT'),
 ('DUM-2002', 'CGST Payable',                          'CGST',                  'DUM-DT'),
 ('DUM-2003', 'IGST Payable',                          'IGST',                  'DUM-DT'),
 ('DUM-3001', 'Interest Income on Loans',              'Interest Income',       'DUM-DI'),
 ('DUM-3002', 'Processing Fee Income',                 'Processing Fee Income', 'DUM-DI'),
 ('DUM-3003', 'Documentation Charges Income',          'Documentation Income',  'DUM-DI'),
 ('DUM-3004', 'Loan Recovery (Written-off Accounts)',  'Loan Recovery',         'DUM-DI'),
 ('DUM-4001', 'Loan Written Off',                      'Loan Write-off',        'DUM-IE'),
 ('DUM-4002', 'Round-off Account',                     'Round-off',             'DUM-IE');

DECLARE @LedgerSeq int = ISNULL((SELECT MAX(CodeSequence) FROM Finance.Tbl_AccountLedger), 0);

INSERT INTO Finance.Tbl_AccountLedger
    (Id, CodeSequence, Code, Description, Alias, AccGroupId, OpeningBalance, OpeningDate,
     IsSystemDefined, CreatedBy, CreatedOn)
SELECT NEWID(), @LedgerSeq + ROW_NUMBER() OVER (ORDER BY l.RowNo), l.Code, l.Description, l.Alias,
       (SELECT TOP (1) g.Id FROM Finance.Tbl_AccountGroup g WHERE g.Code = l.GroupCode),
       0, NULL, 0, @CreatedBy, GETDATE()
FROM @Ledgers l
WHERE NOT EXISTS (SELECT 1 FROM Finance.Tbl_AccountLedger x WHERE x.Code = l.Code);
PRINT CONCAT(@@ROWCOUNT, ' account ledger(s) inserted.');

COMMIT TRAN;

-- Check
SELECT h.Name AS AccountHead, g.Name AS AccountGroup, l.Code, l.Description
FROM Finance.Tbl_AccountLedger l
JOIN Finance.Tbl_AccountGroup g ON g.Id = l.AccGroupId
JOIN Finance.Tbl_AccountHead  h ON h.Id = g.AccHeadId
WHERE l.Code LIKE 'DUM-%'
ORDER BY l.CodeSequence;

/* To remove the dummy data later (only if no loan product points at these ledgers).
   Delete in this order; heads are left in place because they may be used by real groups:
   DELETE FROM Finance.Tbl_AccountLedger WHERE Code LIKE 'DUM-%';
   DELETE FROM Finance.Tbl_AccountGroup  WHERE Code LIKE 'DUM-%';
*/
