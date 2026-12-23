using System;

namespace QubeFin.Persistence.Models.Finance
{
    public class AccountGroupResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int CodeSequence { get; set; }
        public string Code { get; set; } = null!;
        public Guid AccHeadId { get; set; }
        public string? AccHeadName { get; set; }
        public Guid? ParentId { get; set; }
        public string? ParentName { get; set; }
        public bool IsSystemDefined { get; set; }
    }
}
