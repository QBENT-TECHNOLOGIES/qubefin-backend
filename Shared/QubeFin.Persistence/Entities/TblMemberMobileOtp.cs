using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblMemberMobileOtp
{
    public Guid Id { get; set; }

    public Guid MemberId { get; set; }

    public string MobileNo { get; set; } = null!;

    public string OtpHash { get; set; } = null!;

    public bool IsVerified { get; set; }

    public int AttemptCount { get; set; }

    public DateTime GenerationDateTime { get; set; }

    public DateTime ExpirationDateTime { get; set; }
}
