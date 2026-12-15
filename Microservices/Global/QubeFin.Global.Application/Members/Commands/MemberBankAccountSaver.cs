using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QubeFin.Global.Application.Members.Models;
using QubeFin.Global.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Global.Application.Members.Commands;

// What a verified account is saved with: from the instant penny drop (what the officer typed + Cashfree's answer)
// or from the reverse penny drop (the account the member paid Rs 1 from, as Cashfree reports it).
internal sealed record VerifiedBankAccount(
    Guid MemberId,
    Guid UserId,
    string AccountNumber,
    string Ifsc,
    string? AccountType,
    string AccountHolderName,
    string? NameAtBank,
    decimal? NameMatchScore,
    string? NameMatchResult,
    string? BankName,
    string? BranchName,
    string? City,
    string? Utr,
    Guid VerificationTransactionId,
    DateTime? VerifiedOn);

// Saving a verified account as the member's active bank account, shared by the two verification methods.
internal static class MemberBankAccountSaver
{
    // Cashfree's name match score at or above this counts as the same person
    public const decimal NameMatchThreshold = 80m;

    public static bool NameMatches(decimal? score, string? matchResult) =>
        score is not null
            ? score >= NameMatchThreshold
            : matchResult is not null
              && matchResult.Contains("MATCH", StringComparison.OrdinalIgnoreCase)
              && !matchResult.Contains("NO_MATCH", StringComparison.OrdinalIgnoreCase)
              && !matchResult.Contains("POOR", StringComparison.OrdinalIgnoreCase);

    // "SAVINGS" / "savings" -> "Savings"; anything else -> Savings
    public static string AccountType(string? type) =>
        MemberBankAccounts.AccountTypes.FirstOrDefault(t => t.Equals(type?.Trim(), StringComparison.OrdinalIgnoreCase)) ?? "Savings";

    // The new account becomes the active one; the previous active account is deactivated in the same transaction.
    public static async Task<TblMemberBankAccount> SaveAsync(
        QubeFinDataContext context, IUnitOfWork unitOfWork, VerifiedBankAccount a, CancellationToken cancellationToken)
    {
        var now = DateTime.Now;
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        // Switched off without loading it: the scaffold maps member -> bank account as one-to-one (filtered unique index),
        // so tracking the old and the new row together would make EF delete the old one.
        await context.TblMemberBankAccounts
            .Where(b => b.MemberId == a.MemberId && b.IsActive)
            .ExecuteUpdateAsync(s => s
                .SetProperty(b => b.IsActive, false)
                .SetProperty(b => b.LastModifiedBy, a.UserId)
                .SetProperty(b => b.LastModifiedOn, now), cancellationToken);

        var bank = new TblMemberBankAccount
        {
            Id = Guid.NewGuid(),
            MemberId = a.MemberId,
            AccountNumber = Cut(a.AccountNumber, 20)!,
            Ifsc = Cut(a.Ifsc.ToUpperInvariant(), 11)!,
            AccountType = AccountType(a.AccountType),
            AccountHolderName = Cut(a.AccountHolderName, 200)!,
            NameAtBank = Cut(a.NameAtBank, 200),
            NameMatchScore = a.NameMatchScore,
            NameMatchResult = Cut(a.NameMatchResult, 50),
            BankName = Cut(a.BankName, 200),
            BranchName = Cut(a.BranchName, 200),
            City = Cut(a.City, 100),
            Utr = a.Utr,
            VerificationTransactionId = a.VerificationTransactionId,
            IsVerified = true,
            VerifiedOn = a.VerifiedOn ?? now,
            IsActive = true,
            CreatedBy = a.UserId,
            CreatedOn = now
        };
        context.TblMemberBankAccounts.Add(bank);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return bank;
    }

    // ---- reading Cashfree's JSON ----
    public static string? Str(JsonElement? e, string name)
    {
        if (e is not { ValueKind: JsonValueKind.Object } root || !root.TryGetProperty(name, out var v)) return null;
        return v.ValueKind switch
        {
            JsonValueKind.String => string.IsNullOrWhiteSpace(v.GetString()) ? null : v.GetString()!.Trim(),
            JsonValueKind.Number => v.GetRawText(),
            _ => null
        };
    }

    // Cashfree sends the score as a number or as text ("90.00")
    public static decimal? Decimal(JsonElement? e, string name) =>
        decimal.TryParse(Str(e, name), NumberStyles.Number, CultureInfo.InvariantCulture, out var d) ? Math.Round(d, 2) : null;

    private static string? Cut(string? s, int max) => s is null ? null : s.Length <= max ? s : s[..max];
}
