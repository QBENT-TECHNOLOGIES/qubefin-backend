using QubeFin.Persistence.Models.Global;
using System;
using System.Collections.Generic;
using System.Text;

namespace QubeFin.Loan.Application.LoanProducts.Models;

public class LoanTypeResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
}
public class LoanTypeRequest
{
    public string Name { get; set; } = null!;
    public string Alias { get; set; } = null!;
    public bool IsActive { get; set; }
}
