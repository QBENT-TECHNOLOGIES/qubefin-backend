namespace QubeFin.Loan.Application.LoanWorkflows.Models;

/// <summary>An application step with its selection state (used for product steps and workflow steps).</summary>
public class LoanApplicationStepModel
{
    public Guid Id { get; set; }
    public string StepName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public bool IsSelect { get; set; }
    public bool IsEditable { get; set; }
    public Guid LoanWorkflowStepId { get; set; }
}

/// <summary>Steps selected for a loan product.</summary>
public class LoanProductStepModel
{
    public Guid LoanProductId { get; set; }
    public string LoanProductName { get; set; } = string.Empty;
    public List<LoanApplicationStepModel> ApplicationSteps { get; set; } = [];
}

/// <summary>A document with its selection state for a workflow.</summary>
public class LoanWorkflowDocumentModel
{
    public Guid DocumentId { get; set; }
    public string DocumentName { get; set; } = string.Empty;
    public bool IsSelect { get; set; }
    public bool IsUploadPermission { get; set; }
    public bool IsMandatory { get; set; }
    public Guid LoanWorkflowDocumentId { get; set; }
}

/// <summary>Workflow row (one per post) without its steps and documents.</summary>
public class LoanWorkflowSummaryModel
{
    public Guid LoanWorkflowId { get; set; }
    public Guid PostId { get; set; }
    public string PostName { get; set; } = string.Empty;
    public bool IsSelect { get; set; } = true;
    public int Sequence { get; set; }
    public bool IsReverse { get; set; }
    public bool IsApprovalAccess { get; set; }
    public bool IsAutofill { get; set; }
    public string? WorkflowStatus { get; set; }
    public int StepCount { get; set; }
    public int DocumentCount { get; set; }
}

/// <summary>Workflow row with steps and documents (request body of the save API).</summary>
public class LoanWorkflowModel : LoanWorkflowSummaryModel
{
    public bool IsDisabled { get; set; }
    /// <summary>Steps used when <see cref="LoanWorkflowSummaryModel.IsReverse"/> is false.</summary>
    public List<LoanApplicationStepModel> PostSteps { get; set; } = [];
    /// <summary>Steps used when <see cref="LoanWorkflowSummaryModel.IsReverse"/> is true.
    /// Saved in the same workflow step table as <see cref="PostSteps"/>.</summary>
    public List<LoanApplicationStepModel> PostReverseSteps { get; set; } = [];
    public List<LoanWorkflowDocumentModel> PostDocuments { get; set; } = [];
}

public class SaveLoanWorkflowRequest
{
    public Guid LoanProductId { get; set; }
    public LoanWorkflowModel LoanWorkflow { get; set; } = new();
}

public class ReorderLoanWorkflowItem
{
    public Guid LoanWorkflowId { get; set; }
    public int Sequence { get; set; }
}

public class ReorderLoanWorkflowsRequest
{
    public Guid LoanProductId { get; set; }
    public List<ReorderLoanWorkflowItem> Items { get; set; } = [];
}
