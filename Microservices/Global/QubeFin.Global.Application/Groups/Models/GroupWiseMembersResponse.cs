using QubeFin.Global.Application.Groups.Queries;
using QubeFin.Global.Application.Members.Models;
using QubeFin.Global.Application.Members.Queries;

namespace QubeFin.Global.Application.Groups.Models;

public class GroupWiseMembersResponse
{
    public List<GroupWiseMemberItem> Members { get; set; } = new();
    public int TotalRecords { get; set; }
    public bool CanManage { get; set; }
}

public class GroupWiseMemberItem : GroupMemberItem
{
    public MemberKycDetail? KycStatus { get; set; }
}

public record MemberKycDetail(
    bool IsMobileVerified,
    bool ApplicationFormUploaded,
    bool PersonalInfoSaved,
    MemberKycDocumentStatus Aadhaar,
    MemberKycDocumentStatus VoterId,
    MemberBankAccountResponse? BankAccount,
    string Stage);