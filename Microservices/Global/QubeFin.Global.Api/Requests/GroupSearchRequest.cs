using QubeFin.Persistence.Models;

namespace QubeFin.Global.Api.Requests
{
    public class GroupSearchRequest : SearchParam
    {
        public string? Status { get; set; }
        public Guid? GroupId { get; set; }
        public Guid? CreditOfficerId { get; set; }
    }
}
