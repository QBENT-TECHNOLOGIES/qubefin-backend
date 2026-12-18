// Namespace: QubeFin.Persistence.Models.Finance  (AccountGroupResponse er pashe)
using System;

namespace QubeFin.Persistence.Models.Finance
{
    public class AccountHeadResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsSystemDefined { get; set; }
        public int GroupCount { get; set; }
    }
}
