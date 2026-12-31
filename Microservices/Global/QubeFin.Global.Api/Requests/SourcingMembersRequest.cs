using QubeFin.Persistence.Models;

namespace QubeFin.Global.Api.Requests
{
    public class SourcingMembersRequest: SearchParam
    {
        public string? Status { get; set; }
    }
}
