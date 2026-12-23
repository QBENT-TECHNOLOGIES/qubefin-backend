using System;

namespace QubeFin.Persistence.Models.Finance
{
    public class AccountGroupSearchParam : SearchParam
    {
        public Guid? AccHeadId { get; set; }
        public Guid? ParentId { get; set; }
    }
}
