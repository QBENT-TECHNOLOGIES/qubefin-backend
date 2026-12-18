namespace QubeFin.Loan.Application.LoanProducts.Models;

/// <summary>One mapped general ledger.</summary>
public class LedgerSelectionModel
{
    public Guid? LedgerId { get; set; }
    /// <summary>"Code - Description" of the ledger, so the dropdown can show it before its list is loaded.</summary>
    public string? LedgerName { get; set; }
}

/// <summary>The general ledgers a loan product posts to. Used as the GET response and the PUT body
/// (only <see cref="LedgerSelectionModel.LedgerId"/> is read on save).</summary>
public class LoanLedgerMappingModel
{
    public Guid LoanProductId { get; set; }
    public string LoanProductName { get; set; } = string.Empty;

    // Step 1 - Loan accounts
    public LedgerSelectionModel PrincipalGlAccount { get; set; } = new();
    public LedgerSelectionModel InterestGlAccount { get; set; } = new();

    // Step 2 - Fees and taxes
    public LedgerSelectionModel ProcessingFeesGlAccount { get; set; } = new();
    public LedgerSelectionModel DocumentationGlAccount { get; set; } = new();
    public LedgerSelectionModel InsuranceGlAccount { get; set; } = new();
    public LedgerSelectionModel SgstGlAccount { get; set; } = new();
    public LedgerSelectionModel CgstGlAccount { get; set; } = new();
    public LedgerSelectionModel IgstGlAccount { get; set; } = new();

    // Step 3 - Write-off, recovery and round-off
    public LedgerSelectionModel LoanWriteOffGlAccount { get; set; } = new();
    public LedgerSelectionModel LoanRecoveryGlAccount { get; set; } = new();
    public LedgerSelectionModel RoundoffGlAccount { get; set; } = new();
}
