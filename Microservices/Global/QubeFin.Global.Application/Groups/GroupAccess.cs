using QubeFin.Global.Persistence.Repositories;

namespace QubeFin.Global.Application.Groups
{
    // Who is adding a group: the Head of a branch (any Credit Officer of the branch) or a Credit Officer (himself).
    public record GroupAdder(Guid BranchId, string BranchName, bool IsHead, List<CreditOfficerPost> CreditOfficers);

    public static class GroupAccess
    {
        public static async Task<GroupAdder?> GetAdderAsync(ISurveyRepository surveyRepository, IGroupRepository groupRepository, Guid employeeId)
        {
            var headBranch = await surveyRepository.GetHeadBranchAsync(employeeId);
            if (headBranch is not null)
                return new GroupAdder(headBranch.Id, headBranch.Name, true, await groupRepository.GetCreditOfficerPostsOfBranchAsync(headBranch.Id));

            var post = await groupRepository.GetCreditOfficerPostOfEmployeeAsync(employeeId);
            return post is null ? null : new GroupAdder(post.BranchId, post.BranchName, false, [post]);
        }
    }
}
