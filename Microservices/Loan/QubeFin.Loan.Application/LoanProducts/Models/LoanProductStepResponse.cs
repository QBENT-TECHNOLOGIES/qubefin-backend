namespace QubeFin.Loan.Application.LoanProducts.Models;

public class UpdateLoanProductStepsRequest
{
    public List<Guid> ApplicationStepIds { get; set; } = [];
}
public record LoanProductStepResponse(
    Guid ApplicationStepId,
    string StepName,
    int Sequence,
    bool IsSelected
);