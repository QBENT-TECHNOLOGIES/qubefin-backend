using System;

namespace QubeFin.Persistence.Models.Finance
{
    public class AccountGroup
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; } = null!;

        public int CodeSequence { get; private set; }

        public string Code { get; private set; } = null!;

        public Guid AccHeadId { get; private set; }

        public Guid? ParentId { get; private set; }

        public bool IsSystemDefined { get; private set; }

        public Guid CreatedBy { get; private set; }

        public DateTime CreatedOn { get; private set; }

        public Guid? LastModifiedBy { get; private set; }

        public DateTime? LastModifiedOn { get; private set; }

        protected AccountGroup() { }

        public AccountGroup(Guid id, string name, int codeSequence, string code, Guid accHeadId, Guid? parentId,
            bool isSystemDefined, Guid createdBy, DateTime createdOn, Guid? lastModifiedBy, DateTime? lastModifiedOn)
        {
            Id = id;
            Name = name;
            CodeSequence = codeSequence;
            Code = code;
            AccHeadId = accHeadId;
            ParentId = parentId;
            IsSystemDefined = isSystemDefined;
            CreatedBy = createdBy;
            CreatedOn = createdOn;
            LastModifiedBy = lastModifiedBy;
            LastModifiedOn = lastModifiedOn;
        }

        public static AccountGroup Create(string name, int codeSequence, string code, Guid accHeadId, Guid? parentId,
            Guid createdBy, bool isSystemDefined = false)
        {
            return new AccountGroup(Guid.NewGuid(), name.Trim(), codeSequence, code.Trim(), accHeadId, parentId,
                isSystemDefined, createdBy, DateTime.Now, null, null);
        }

        public static AccountGroup ForUpdate(Guid id, string name, string code, Guid accHeadId, Guid? parentId,
            Guid modifiedBy, bool isSystemDefined)
        {
            return new AccountGroup(id, name.Trim(), 0, code.Trim(), accHeadId, parentId,
                isSystemDefined, Guid.Empty, default, modifiedBy, DateTime.Now);
        }
    }
}
