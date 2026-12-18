using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblSmsProviderToken
{
    public Guid Id { get; set; }

    public string Token { get; set; } = null!;

    public DateTime? ExpiryDate { get; set; }

    public DateTime UpdatedOn { get; set; }
}
