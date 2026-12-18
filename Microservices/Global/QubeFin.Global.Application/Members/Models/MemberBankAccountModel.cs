using QubeFin.Persistence.Entities;

namespace QubeFin.Global.Application.Members.Models;

// The member's disbursal account. The full account number is never sent back, only the last 4 digits.
public record MemberBankAccountResponse(
    Guid Id,
    Guid MemberId,
    string MaskedAccountNumber,
    string Ifsc,
    string? BankName,
    string? BranchName,
    string? City,
    string? AccountType,
    string AccountHolderName,
    string? NameAtBank,
    decimal? NameMatchScore,
    string? NameMatchResult,
    bool IsVerified,
    DateTime? VerifiedOn,
    string? VerificationId);

public static class MemberBankAccounts
{
    public static readonly string[] AccountTypes = ["Savings", "Current"];

    public static string Mask(string account) =>
        account.Length <= 4 ? account : "XXXX XXXX " + account[^4..];

    public static MemberBankAccountResponse Map(TblApplicationBankAccount b, string? verificationId) =>
        new(b.Id, b.MemberId, Mask(b.AccountNumber), b.Ifsc, b.BankName, b.BranchName, b.City, b.AccountType,
            b.AccountHolderName, b.NameAtBank, b.NameMatchScore, b.NameMatchResult, b.IsVerified, b.VerifiedOn, verificationId);
}
