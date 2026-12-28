using System;
using System.Collections.Generic;
using System.Text;

namespace QubeFin.Finance.Application.AccountHeads.Models;

public class AccountHeadRequest
{
    public Guid? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsSystemDefined { get; set; }
}