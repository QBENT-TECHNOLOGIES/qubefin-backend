using System;

namespace QubeFin.Persistence.Models.Finance
{
    public class AccountLedger
    {
        public Guid Id { get; private set; }

        public int CodeSequence { get; private set; }

        public string Code { get; private set; } = null!;

        public string Description { get; private set; } = null!;

        public string Alias { get; private set; } = null!;

        public Guid AccGroupId { get; private set; }

        public decimal? OpeningBalance { get; private set; }

        public DateOnly? OpeningDate { get; private set; }

        public bool IsSystemDefined { get; private set; }

        public Guid CreatedBy { get; private set; }

        public DateTime CreatedOn { get; private set; }

        public Guid? LastModifiedBy { get; private set; }

        public DateTime? LastModifiedOn { get; private set; }

        protected AccountLedger() { }

        public AccountLedger(Guid id, int codeSequence, string code, string description, string alias, Guid accGroupId,
            decimal? openingBalance, DateOnly? openingDate, bool isSystemDefined, Guid createdBy, DateTime createdOn,
            Guid? lastModifiedBy, DateTime? lastModifiedOn)
        {
            Id = id;
            CodeSequence = codeSequence;
            Code = code;
            Description = description;
            Alias = alias;
            AccGroupId = accGroupId;
            OpeningBalance = openingBalance;
            OpeningDate = openingDate;
            IsSystemDefined = isSystemDefined;
            CreatedBy = createdBy;
            CreatedOn = createdOn;
            LastModifiedBy = lastModifiedBy;
            LastModifiedOn = lastModifiedOn;
        }

        public static AccountLedger Create(
    int codeSequence,
    string code,
    string description,
    string alias,
    Guid accGroupId,
    decimal? openingBalance,
    DateOnly? openingDate,
    bool isSystemDefined,
    Guid createdBy)
        {
            return new AccountLedger(
                Guid.NewGuid(),
                codeSequence,
                code.Trim().ToUpperInvariant(),
                description.Trim(),
                alias.Trim().ToUpperInvariant(),
                accGroupId,
                openingBalance,
                openingDate,
                isSystemDefined,
                createdBy,
                DateTime.UtcNow,
                null,
                null);
        }

        public static AccountLedger ForUpdate(
            Guid id,
            string code,
            string description,
            string alias,
            Guid accGroupId,
            decimal? openingBalance,
            DateOnly? openingDate,
            bool isSystemDefined,
            Guid modifiedBy)
        {
            return new AccountLedger(
                id,
                0,
                code.Trim().ToUpperInvariant(),
                description.Trim(),
                alias.Trim().ToUpperInvariant(),
                accGroupId,
                openingBalance,
                openingDate,
                isSystemDefined,
                Guid.Empty,
                default,
                modifiedBy,
                DateTime.UtcNow);
        }

    }
}
