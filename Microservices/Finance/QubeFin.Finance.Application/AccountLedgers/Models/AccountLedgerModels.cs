namespace QubeFin.Finance.Application.AccountLedgers.Models;

public class AccountLedgerRequest
{
    public string Code { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Alias { get; set; } = string.Empty;
    public Guid AccGroupId { get; set; }
    public decimal? OpeningBalance { get; set; }
    public DateOnly? OpeningDate { get; set; }
    public bool IsSystemDefined { get; set; } = false;
}

public class AccountLedgerSearchRequest
{
    public string? SearchText { get; set; }
    public Guid? AccGroupId { get; set; }
    public string? SortOn { get; set; } = "codeSequence";
    public string? SortDirection { get; set; } = "asc";
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 10;
}

public record PagedAccountLedgerResponse<T>(
    List<T> Results,
    int TotalRecords
);
