using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Core.Results;
using QubeFin.Global.Application.Groups.Models;
using QubeFin.Global.Application.Members.Queries;
using QubeFin.Persistence;
using QubeFin.Persistence.Models;

namespace QubeFin.Global.Application.Groups.Queries;

public record GetGroupWiseMembersBySearchQuery(Guid GroupId, SearchParam SearchParam)
    : IRequest<Result<GroupWiseMembersResponse>>;

public class GetGroupWiseMembersBySearchQueryValidator : AbstractValidator<GetGroupWiseMembersBySearchQuery>
{
    public GetGroupWiseMembersBySearchQueryValidator()
    {
        RuleFor(v => v.GroupId).NotEmpty().WithMessage("Group Id is required.");
        RuleFor(v => v.SearchParam).NotNull().WithMessage("Search parameters are required.");

        When(v => v.SearchParam is not null, () =>
        {
            RuleFor(v => v.SearchParam.PageIndex)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Page Index must be 0 or more.");

            RuleFor(v => v.SearchParam.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Page Size must be between 1 and 100.");
        });
    }
}

internal sealed class GetGroupWiseMembersBySearchQueryHandler(QubeFinDataContext context)
    : IRequestHandler<GetGroupWiseMembersBySearchQuery, Result<GroupWiseMembersResponse>>
{
    public async Task<Result<GroupWiseMembersResponse>> Handle(
        GetGroupWiseMembersBySearchQuery request,
        CancellationToken cancellationToken)
    {
        var param = request.SearchParam;
        var skipRecordCount = param.PageIndex * param.PageSize;

        var query = context.TblMembers
            .AsNoTracking()
            .Where(m => m.GroupId == request.GroupId);

        if (!string.IsNullOrWhiteSpace(param.SearchText))
        {
            var text = param.SearchText.Trim();
            query = query.Where(m =>
                m.FullName.Contains(text) ||
                m.MobileNo.Contains(text) ||
                m.AadharNo.Contains(text) ||
                m.Code.Contains(text));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return Result.Ok(new GroupWiseMembersResponse { Members = [], TotalRecords = 0 });
        }

        var isDesc = string.Equals(param.SortDirection, "DESC", StringComparison.OrdinalIgnoreCase);
        query = param.SortOn?.ToLowerInvariant() switch
        {
            "name" => isDesc ? query.OrderByDescending(m => m.FullName) : query.OrderBy(m => m.FullName),
            "code" => isDesc ? query.OrderByDescending(m => m.Code) : query.OrderBy(m => m.Code),
            _ => isDesc ? query.OrderByDescending(m => m.Code) : query.OrderBy(m => m.Code)
        };

        var members = await query
            .Skip(skipRecordCount)
            .Take(param.PageSize)
            .Select(m => new GroupWiseMemberItem
            {
                Id = m.Id,
                Code = m.Code,
                FullName = m.FullName,
                GuardianName = m.GuardianName,
                MobileNo = m.MobileNo,
                MaritalStatus = m.MaritalStatus != null ? m.MaritalStatus.Trim() : null
            })
            .ToListAsync(cancellationToken);

        var memberIds = members.Select(m => m.Id).ToList();
        var statuses = await MemberKyc.StatusesAsync(context, memberIds, cancellationToken);
        var statusMap = statuses.ToDictionary(x => x.MemberId);

        foreach (var member in members)
        {
            if (!statusMap.TryGetValue(member.Id, out var s)) continue;

            member.MaskedAadhaarNo = s.Aadhaar.Number;
            member.SignedFormUploaded = s.ApplicationFormUploaded;
            member.KycStatus = new MemberKycDetail(
                s.IsMobileVerified,
                s.ApplicationFormUploaded,
                s.PersonalInfoSaved,
                s.Aadhaar,
                s.VoterId,
                s.BankAccount,
                s.Stage);
        }

        return Result.Ok(new GroupWiseMembersResponse { Members = members, TotalRecords = totalCount });
    }
}
