using QubeFin.Persistence.Models;

namespace QubeFin.Global.Application.Groups.Models;

// POST groups/{id}/members/search. SearchText: name, code, mobile, or the last 4 digits of the Aadhaar number.
// SortOn: name, code, createdOn (default). PageIndex starts at 0; PageSize 1 to 100.
public class GroupMemberSearchParam : SearchParam
{
}
