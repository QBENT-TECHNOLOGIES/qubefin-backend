namespace QubeFin.Finance.Application.AccountGroups.Models
{
    public class AccountGroupRequest
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public Guid AccHeadId { get; set; }
        public Guid? ParentId { get; set; }
        public bool IsSystemDefined { get; set; }
    }
}
