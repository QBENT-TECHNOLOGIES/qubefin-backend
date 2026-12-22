using MediatR;
using QubeFin.Global.Persistence.Repositories;

namespace QubeFin.Global.Application.Groups.Queries;

public record GetGroupAndIndividualSummaryQuery(Guid EmployeeId)
    : IRequest<GetCoWiseMemberGroupSummaryResponse>;

internal sealed class GetGroupAndIndividualSummaryQueryHandler(IGroupRepository groupRepository)
    : IRequestHandler<GetGroupAndIndividualSummaryQuery, GetCoWiseMemberGroupSummaryResponse>
{
    public async Task<GetCoWiseMemberGroupSummaryResponse> Handle(
        GetGroupAndIndividualSummaryQuery request, CancellationToken cancellationToken)
    {
        return await groupRepository.GetCoWiseMemberGroupSummary(request.EmployeeId);
    }
}