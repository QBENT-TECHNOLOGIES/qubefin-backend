using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Persistence;
using QubeFin.Persistence.Models.Global;

namespace QubeFin.Loan.Application.LoanProducts.Queries;

#region --- QUERY ---
public record GetLoanProductViewDetailByIdQuery(Guid Id) : IRequest<Result<LoanProductViewResponse>>;
#endregion

#region --- HANDLER ---
internal sealed class GetLoanProductByIdQueryHandler(QubeFinDataContext context)
    : IRequestHandler<GetLoanProductViewDetailByIdQuery, Result<LoanProductViewResponse>>
{
    public async Task<Result<LoanProductViewResponse>> Handle(
        GetLoanProductViewDetailByIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = await context.TblLoanProducts
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Alias,
                p.ProductCode,
                p.LoanTypeId,
                LoanTypeName = p.LoanType != null ? p.LoanType.Name : null,
                p.Methodology,
                p.RepaymentFrequency,
                p.IsActive,
                p.CreatedBy,
                p.CreatedOn,
                p.LastModifiedBy,
                p.LastModifiedOn,
            })
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        if (product is null)
        {
            return new RecordNotFoundError("Loan product not found for the given Id.");
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        var allParams = await context.TblLoanSettingParameters
            .AsNoTracking()
            .Where(sp => sp.LoanProductId == product.Id)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var activeParams = allParams
            .Where(sp => sp.EffectedFrom <= today && (sp.EffectedTo == null || sp.EffectedTo >= today))
            .ToList();

        var effectiveParams = activeParams.Count > 0 ? activeParams : allParams;
        var primaryParam = effectiveParams
            .OrderByDescending(sp => sp.EffectedTo == null)
            .ThenByDescending(sp => sp.EffectedFrom)
            .FirstOrDefault();

        var mappedBranches = await context.TblLoanProductBranches
            .AsNoTracking()
            .Where(b => b.LoanProductId == product.Id)
            .Select(b => new LoanProductBranchItem
            {
                OrganizationUnitId = b.OrganizationUnitId,
                Name = b.OrganizationUnit.Name,
            })
            .OrderBy(b => b.Name)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var totalBranchCount = await context.TblOrganizationUnits
            .AsNoTracking()
            .Where(ou => ou.OrganizationUnitType.Name.ToLower() == "branch")
            .CountAsync(cancellationToken)
            .ConfigureAwait(false);

        if (totalBranchCount == 0)
        {
            totalBranchCount = await context.TblOrganizationUnits
                .AsNoTracking()
                .CountAsync(cancellationToken)
                .ConfigureAwait(false);
        }

        var isAllBranches = totalBranchCount > 0 && mappedBranches.Count >= totalBranchCount;

        var users = await context.TblUsers
            .AsNoTracking()
            .Where(u => u.Id == product.CreatedBy || u.Id == product.LastModifiedBy)
            .Select(u => new { u.Id, u.UserName })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var loanWorkFlows = await context.TblLoanWorkflows
            .AsNoTracking()
            .Where(w => w.LoanProductId == product.Id)
            .OrderBy(w => w.Sequence)
            .Select(w => new LoanWorkFlow
            {
                PostId = w.PostId,
                PostName = w.Post.Name,
                WorkflowStatus = w.WorkflowStatus,
                Sequence = w.Sequence,
            })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var response = new LoanProductViewResponse
        {
            Id = product.Id,
            Name = product.Name,
            Alias = product.Alias,
            ProductCode = product.ProductCode,
            LoanTypeId = product.LoanTypeId,
            LoanTypeName = product.LoanTypeName,
            Methodology = product.Methodology,
            RepaymentFrequency = product.RepaymentFrequency,
            IsActive = product.IsActive,

            DefaultInterestRate = primaryParam?.DefaultInterestRate,
            MinInterestRate = effectiveParams.Count > 0 ? effectiveParams.Min(sp => sp.MinInterestRate) : null,
            MaxInterestRate = effectiveParams.Count > 0 ? effectiveParams.Max(sp => sp.MaxInterestRate) : null,
            CalculationMethod = primaryParam?.CalculationMethod,
            MinLoanAmount = effectiveParams.Count > 0 ? effectiveParams.Min(sp => sp.MinLoanAmount) : null,
            MaxLoanAmount = effectiveParams.Count > 0 ? effectiveParams.Max(sp => sp.MaxLoanAmount) : null,
            MinTenure = effectiveParams.Count > 0 ? effectiveParams.Min(sp => sp.Tenure) : null,
            MaxTenure = effectiveParams.Count > 0 ? effectiveParams.Max(sp => sp.Tenure) : null,
            TenureUnit = primaryParam?.TenureUnit,

            IsAllBranches = isAllBranches,
            Branches = isAllBranches ? [] : mappedBranches,
            LoanWorkFlows = loanWorkFlows,
            AuditInfo = new AuditInfo
            {
                CreatedBy = users.FirstOrDefault(u => u.Id == product.CreatedBy)?.UserName ?? string.Empty,
                CreatedOn = product.CreatedOn,
                LastModifiedBy = users.FirstOrDefault(u => u.Id == product.LastModifiedBy)?.UserName ?? string.Empty,
                LastModifiedOn = product.LastModifiedOn,
            },
        };

        return Result.Ok(response);
    }
}
#endregion