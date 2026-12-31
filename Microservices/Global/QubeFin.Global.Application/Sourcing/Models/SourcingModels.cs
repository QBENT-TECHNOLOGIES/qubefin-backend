using QubeFin.Global.Persistence.Repositories;

namespace QubeFin.Global.Application.Sourcing.Models;

public record SourcingStepResponse(int Sequence, string Key, string Name, string Status);

public record SourcingStepsResponse(Guid MemberId, bool IsLocked, List<SourcingStepResponse> Steps);

// Status is "Borrower" (has a loan application) or "Pending"
public record SourcingMemberItem(Guid Id, string? Code, string Name, string Status, string? MaskedAadhaarNo, string MaskedMobileNo);

public record SourcingMemberCountsInfo(int All, int Borrower, int Pending);

public record SourcingGroupInfo(Guid Id, string Name, string? Code, string? BranchName, int TotalMembers, int ActiveBorrowers, int Pending);

// TotalRecords is the count for the chosen tab and text (for "Showing 8 of 12"); Counts are the numbers on the three tabs.
public record SourcingMembersResponse(List<SourcingMemberItem> Members, int TotalRecords, SourcingMemberCountsInfo Counts, SourcingGroupInfo? Group);

public static class SourcingStatus
{
    public const string NotStarted = "NotStarted";
    public const string Pending = "Pending";      // started, not finished
    public const string Completed = "Completed";
}

// The seven steps of Business Sourcing and how each one is decided. After the last step is Completed nothing can be changed.
public static class SourcingSteps
{
    public static SourcingStepsResponse Build(SourcingStepFlags f)
    {
        var step1 = f.MobileVerified && f.AadhaarVerified ? SourcingStatus.Completed
            : f.MobileVerified || f.AadhaarVerified ? SourcingStatus.Pending : SourcingStatus.NotStarted;
        var step2 = f.AdditionalDocumentVerified ? SourcingStatus.Completed
            : f.AdditionalDocumentSaved ? SourcingStatus.Pending : SourcingStatus.NotStarted;
        var step3 = step1 == SourcingStatus.Completed && step2 == SourcingStatus.Completed ? SourcingStatus.Completed
            : step1 != SourcingStatus.NotStarted || step2 != SourcingStatus.NotStarted ? SourcingStatus.Pending : SourcingStatus.NotStarted;
        var step4 = f.HasApplication ? SourcingStatus.Completed : SourcingStatus.NotStarted;
        var step5 = f.HasIncomeExpense ? SourcingStatus.Completed : SourcingStatus.NotStarted;
        var step6 = f.HasCreditCheck ? SourcingStatus.Completed : SourcingStatus.NotStarted;
        var step7 = f.IsSubmitted ? SourcingStatus.Completed
            : f.HasApplication && f.HasIncomeExpense && f.HasCreditCheck ? SourcingStatus.Pending : SourcingStatus.NotStarted;

        return new SourcingStepsResponse(f.MemberId, f.IsSubmitted,
        [
            new(1, "aadhaar-ekyc", "Aadhaar eKYC", step1),
            new(2, "additional-document", "Additional document", step2),
            new(3, "review-confirm", "Review and confirm", step3),
            new(4, "loan-requirement", "Loan requirement", step4),
            new(5, "income-expense", "Income and expense", step5),
            new(6, "credit-check", "Credit check", step6),
            new(7, "application-submit", "Application submit", step7)
        ]);
    }
}
