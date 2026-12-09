using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Persistence;

namespace QubeFin.Loan.Application.LoanProducts.Queries;

#region --- QUERY ---
public record GetLoanProductsBySearchQuery(LoanProductSearchParam SearchParam)
    : IRequest<GetLoanProductsBySearchResponse>;
#endregion

#region --- RESPONSE ---
public record GetLoanProductsBySearchResponse(
    IReadOnlyList<LoanProductResponse> Results,
    int TotalRecords);
#endregion

#region --- HANDLER ---
internal sealed class GetLoanProductsBySearchQueryHandler(QubeFinDataContext context)
    : IRequestHandler<GetLoanProductsBySearchQuery, GetLoanProductsBySearchResponse>
{
    public async Task<GetLoanProductsBySearchResponse> Handle(
        GetLoanProductsBySearchQuery request,
        CancellationToken cancellationToken)
    {
        var searchParam = request.SearchParam;
        var skipRecordCount = searchParam.PageIndex * searchParam.PageSize;

        var filterQuery = context.TblLoanProducts
            .AsNoTracking()
            .AsQueryable();

        // Filter by Category (LoanTypeId)
        if (searchParam.LoanTypeId is not null && searchParam.LoanTypeId != Guid.Empty)
        {
            filterQuery = filterQuery.Where(p => p.LoanTypeId == searchParam.LoanTypeId);
        }

        // Optional Filter by Status (IsActive)
        if (searchParam.IsActive.HasValue)
        {
            filterQuery = filterQuery.Where(p => p.IsActive == searchParam.IsActive.Value);
        }

        // Filter by SearchText (Name, ProductCode, Alias)
        if (!string.IsNullOrWhiteSpace(searchParam.SearchText))
        {
            var term = searchParam.SearchText.Trim();
            filterQuery = filterQuery.Where(p =>
                p.Name.Contains(term) ||
                p.ProductCode.Contains(term) ||
                p.Alias.Contains(term));
        }

        // Sorting
        var isDesc = string.Equals(
            searchParam.SortDirection,
            "DESC",
            StringComparison.CurrentCultureIgnoreCase);

        filterQuery = (searchParam.SortOn?.ToLowerInvariant()) switch
        {
            "name" or "productname" => isDesc
                ? filterQuery.OrderByDescending(p => p.Name)
                : filterQuery.OrderBy(p => p.Name),
            "code" or "productcode" => isDesc
                ? filterQuery.OrderByDescending(p => p.ProductCode)
                : filterQuery.OrderBy(p => p.ProductCode),
            "category" or "loantypename" => isDesc
                ? filterQuery.OrderByDescending(p => p.LoanType.Name)
                : filterQuery.OrderBy(p => p.LoanType.Name),
            "status" or "isactive" => isDesc
                ? filterQuery.OrderByDescending(p => p.IsActive)
                : filterQuery.OrderBy(p => p.IsActive),
            _ => isDesc
                ? filterQuery.OrderByDescending(p => p.CreatedOn)
                : filterQuery.OrderBy(p => p.Name),
        };

        var totalCount = await filterQuery
            .CountAsync(cancellationToken)
            .ConfigureAwait(false);

        var pagedProducts = await filterQuery
            .Skip(skipRecordCount)
            .Take(searchParam.PageSize)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Alias,
                p.ProductCode,
                p.LoanTypeId,
                LoanTypeName = p.LoanType != null ? p.LoanType.Name : null,
                p.Methodology,
                p.IsActive,
            })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        if (pagedProducts.Count == 0)
        {
            return new GetLoanProductsBySearchResponse([], totalCount);
        }

        var productIds = pagedProducts.Select(p => p.Id).ToList();
        var today = DateOnly.FromDateTime(DateTime.Today);

        var settingParameters = await context.TblLoanSettingParameters
            .AsNoTracking()
            .Where(sp => productIds.Contains(sp.LoanProductId))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var paramsByProduct = settingParameters
            .GroupBy(sp => sp.LoanProductId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var results = pagedProducts.Select(p =>
        {
            paramsByProduct.TryGetValue(p.Id, out var allParams);

            // Active parameters first (EffectedFrom <= today and not expired); fallback to all if none active
            var activeParams = allParams?
                .Where(sp => sp.EffectedFrom <= today && (sp.EffectedTo == null || sp.EffectedTo >= today))
                .ToList();

            var effectiveParams = (activeParams is { Count: > 0 } ? activeParams : allParams) ?? [];

            var primaryParam = effectiveParams
                .OrderByDescending(sp => sp.EffectedTo == null)
                .ThenByDescending(sp => sp.EffectedFrom)
                .FirstOrDefault();

            return new LoanProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Alias = p.Alias,
                ProductCode = p.ProductCode,
                LoanTypeId = p.LoanTypeId,
                LoanTypeName = p.LoanTypeName,
                Methodology = p.Methodology,
                IsActive = p.IsActive,

                DefaultInterestRate = primaryParam?.DefaultInterestRate,
                MinInterestRate = effectiveParams.Count > 0 ? effectiveParams.Min(sp => sp.MinInterestRate) : null,
                MaxInterestRate = effectiveParams.Count > 0 ? effectiveParams.Max(sp => sp.MaxInterestRate) : null,
                CalculationMethod = primaryParam?.CalculationMethod,
                MinLoanAmount = effectiveParams.Count > 0 ? effectiveParams.Min(sp => sp.MinLoanAmount) : null,
                MaxLoanAmount = effectiveParams.Count > 0 ? effectiveParams.Max(sp => sp.MaxLoanAmount) : null,
                MinTenure = effectiveParams.Count > 0 ? effectiveParams.Min(sp => sp.Tenure) : null,
                MaxTenure = effectiveParams.Count > 0 ? effectiveParams.Max(sp => sp.Tenure) : null,
                TenureUnit = primaryParam?.TenureUnit,
            };
        }).ToList();

        return new GetLoanProductsBySearchResponse(results, totalCount);
    }
}
#endregion