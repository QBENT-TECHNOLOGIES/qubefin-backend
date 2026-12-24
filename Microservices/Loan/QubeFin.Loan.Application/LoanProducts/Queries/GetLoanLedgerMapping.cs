using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanProducts.Queries;

#region --- QUERY ---
public record GetLoanLedgerMappingQuery(Guid LoanProductId) : IRequest<Result<LoanLedgerMappingModel>>;
#endregion

#region --- VALIDATION ---
public class GetLoanLedgerMappingQueryValidator : AbstractValidator<GetLoanLedgerMappingQuery>
{
    public GetLoanLedgerMappingQueryValidator()
    {
        RuleFor(x => x.LoanProductId).NotEmpty().WithMessage("Loan Product Id is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetLoanLedgerMappingQueryHandler(ILoanProductRepository loanProductRepository)
    : IRequestHandler<GetLoanLedgerMappingQuery, Result<LoanLedgerMappingModel>>
{
    public async Task<Result<LoanLedgerMappingModel>> Handle(GetLoanLedgerMappingQuery request, CancellationToken cancellationToken)
    {
        var ids = await loanProductRepository.GetLedgerMappingAsync(request.LoanProductId, cancellationToken);
        if (ids is null)
        {
            return new RecordNotFoundError("Loan product not found for the given Id.");
        }

        var wanted = new[]
        {
            ids.Principal, ids.Interest, ids.ProcessingFees, ids.Documentation, ids.Insurance,
            ids.Sgst, ids.Cgst, ids.Igst, ids.WriteOff, ids.Recovery, ids.Roundoff,
        }
        .Where(id => id.HasValue && id.Value != Guid.Empty)
        .Select(id => id!.Value)
        .Distinct()
        .ToList();

        var ledgers = (await loanProductRepository.GetLedgersAsync(wanted, cancellationToken))
            .ToDictionary(l => l.Id);

        LedgerSelectionModel Pick(Guid? id)
        {
            if (id is null || id == Guid.Empty || !ledgers.TryGetValue(id.Value, out var ledger))
            {
                return new LedgerSelectionModel();
            }
            return new LedgerSelectionModel
            {
                LedgerId = ledger.Id,
                LedgerName = $"{ledger.Code} - {ledger.Description}",
            };
        }

        return Result.Ok(new LoanLedgerMappingModel
        {
            LoanProductId = ids.ProductId,
            LoanProductName = ids.ProductName,
            PrincipalGlAccount = Pick(ids.Principal),
            InterestGlAccount = Pick(ids.Interest),
            ProcessingFeesGlAccount = Pick(ids.ProcessingFees),
            DocumentationGlAccount = Pick(ids.Documentation),
            InsuranceGlAccount = Pick(ids.Insurance),
            SgstGlAccount = Pick(ids.Sgst),
            CgstGlAccount = Pick(ids.Cgst),
            IgstGlAccount = Pick(ids.Igst),
            LoanWriteOffGlAccount = Pick(ids.WriteOff),
            LoanRecoveryGlAccount = Pick(ids.Recovery),
            RoundoffGlAccount = Pick(ids.Roundoff),
        });
    }
}
#endregion
