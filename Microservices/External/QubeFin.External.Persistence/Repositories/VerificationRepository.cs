using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;
using QubeFin.Persistence.Models.External;

namespace QubeFin.External.Persistence.Repositories;

public record NewVerificationTransaction(
    Guid Id,
    string Provider,
    string VerificationType,
    string VerificationId,
    string? InputIdentifier,
    string? InputName,
    string? LinkedType,
    Guid? LinkedId,
    Guid? RequestedBy);

// The result of a provider call (or webhook) written onto the transaction.
public record VerificationUpdate(
    string Status,
    string? ProviderStatus,
    string? ProviderReferenceId,
    string? ResultName,
    string? ResultJson,
    string? ErrorMessage);

public record ApiAuditEntry(
    Guid? TransactionId,
    string Provider,
    string Operation,
    string? HttpMethod,
    string? Url,
    string? RequestJson,
    string? ResponseJson,
    int? HttpStatus,
    bool IsSuccess,
    string? ErrorMessage,
    int? DurationMs,
    Guid? CalledBy);

public interface IVerificationRepository
{
    Task AddTransactionAsync(NewVerificationTransaction transaction, CancellationToken cancellationToken = default);
    Task UpdateTransactionAsync(Guid id, VerificationUpdate update, CancellationToken cancellationToken = default);
    Task AddAuditAsync(ApiAuditEntry entry, CancellationToken cancellationToken = default);
    Task<VerificationTransactionResult?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<VerificationTransactionResult?> GetByVerificationIdAsync(string provider, string verificationType, string verificationId, CancellationToken cancellationToken = default);
    Task<List<VerificationTransactionResult>> GetLinkedAsync(string linkedType, Guid linkedId, CancellationToken cancellationToken = default);
}

// Writes use the scaffolded entities (TblVerificationTransaction, TblApiAuditLog); every read goes through
// [External].[USP_GetVerificationTransaction].
public class VerificationRepository(QubeFinDataContext context) : IVerificationRepository
{
    public async Task AddTransactionAsync(NewVerificationTransaction t, CancellationToken cancellationToken = default)
    {
        context.TblVerificationTransactions.Add(new TblVerificationTransaction
        {
            Id = t.Id,
            Provider = t.Provider,
            VerificationType = t.VerificationType,
            VerificationId = t.VerificationId,
            Status = "Pending",
            InputIdentifier = t.InputIdentifier,
            InputName = t.InputName,
            LinkedType = t.LinkedType,
            LinkedId = t.LinkedId,
            RequestedBy = t.RequestedBy,
            CreatedOn = DateTime.Now
        });
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateTransactionAsync(Guid id, VerificationUpdate u, CancellationToken cancellationToken = default)
    {
        var transaction = await context.TblVerificationTransactions.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (transaction is null) return;

        transaction.Status = u.Status;
        transaction.ProviderStatus = u.ProviderStatus;
        transaction.ProviderReferenceId = u.ProviderReferenceId ?? transaction.ProviderReferenceId;
        transaction.ResultName = u.ResultName ?? transaction.ResultName;
        transaction.ResultJson = u.ResultJson ?? transaction.ResultJson;
        transaction.ErrorMessage = u.ErrorMessage;
        transaction.LastModifiedOn = DateTime.Now;
        if (u.Status != "Pending") transaction.CompletedOn = DateTime.Now;
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task AddAuditAsync(ApiAuditEntry a, CancellationToken cancellationToken = default)
    {
        context.TblApiAuditLogs.Add(new TblApiAuditLog
        {
            Id = Guid.NewGuid(),
            TransactionId = a.TransactionId,
            Provider = a.Provider,
            Operation = a.Operation,
            HttpMethod = a.HttpMethod,
            Url = a.Url,
            RequestJson = a.RequestJson,
            ResponseJson = a.ResponseJson,
            HttpStatus = a.HttpStatus,
            IsSuccess = a.IsSuccess,
            ErrorMessage = a.ErrorMessage,
            DurationMs = a.DurationMs,
            CalledBy = a.CalledBy,
            CreatedOn = DateTime.Now
        });
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<VerificationTransactionResult?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        (await context.Set<VerificationTransactionResult>()
            .FromSqlInterpolated($"EXEC [Global].[USP_GetVerificationTransaction] @Id = {id}")
            .AsNoTracking()
            .ToListAsync(cancellationToken))
            .FirstOrDefault();

    public async Task<VerificationTransactionResult?> GetByVerificationIdAsync(string provider, string verificationType, string verificationId, CancellationToken cancellationToken = default) =>
        (await context.Set<VerificationTransactionResult>()
            .FromSqlInterpolated($"EXEC [Global].[USP_GetVerificationTransaction] @Provider = {provider}, @VerificationType = {verificationType}, @VerificationId = {verificationId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken))
            .FirstOrDefault();

    public async Task<List<VerificationTransactionResult>> GetLinkedAsync(string linkedType, Guid linkedId, CancellationToken cancellationToken = default) =>
        await context.Set<VerificationTransactionResult>()
            .FromSqlInterpolated($"EXEC [Global].[USP_GetVerificationTransaction] @LinkedType = {linkedType}, @LinkedId = {linkedId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);
}
