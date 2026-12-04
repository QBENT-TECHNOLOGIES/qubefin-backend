using FluentResults;
using QubeFin.Core.Results;
using QubeFin.Persistence.Entities;
using QubeFin.Persistence.Models.Tracking;
using QubeFin.Tracking.Application.Enums;
using QubeFin.Tracking.Persistence.Repositories;

namespace QubeFin.Tracking.Application.Ews;

// What an OD follow-up completion saves for EWS: the validated choices, the server's own copy of the automatic values
// and the score. Score = the score of the chosen Risk Category / Key Indicator row (the borrower status is not scored).
public sealed record EwsEvaluation(
    TblEwsRiskCategory KeyIndicator,
    Guid RecommendationId,
    FollowUpFrequency FollowUpFrequency,
    bool EscalationRequired,
    BorrowerCondition BorrowerCondition,
    EwsTaskInfoResult Info,
    int Score);

// Used by Complete Task for OdFollowUp tasks only. Validates before anything is uploaded; Apply writes the columns onto the
// task, saved together with the task completion by the caller's single SaveChanges. The responsible officer is the person
// completing the task (TaskCompletedBy), so nothing else is stored for them.
public class EwsEvaluator(IEwsRepository ewsRepository)
{
    private const string KeyIndicatorType = "KeyIndicator";
    private const string RecommendationType = "Recommendation";

    public async Task<Result<EwsEvaluation>> EvaluateAsync(TblJobTask task, Guid? employeeId, EwsRequest? request, CancellationToken cancellationToken)
    {
        if (request is null) return new ValidationError("Fill in the EWS details.");
        if (request.KeyIndicatorId is null) return new ValidationError("Select the key indicator.");
        if (request.RecommendationId is null) return new ValidationError("Select the recommendation.");
        if (request.FollowUpFrequency is null) return new ValidationError("Select the follow-up frequency.");
        if (request.EscalationRequired is null) return new ValidationError("Say whether escalation is required.");
        if (request.BorrowerCondition is null) return new ValidationError("Select the borrower's condition.");

        var rows = await ewsRepository.GetActiveMasterRowsAsync(cancellationToken);
        var indicator = rows.FirstOrDefault(r => r.Id == request.KeyIndicatorId && r.ItemType == KeyIndicatorType);
        if (indicator is null) return new ValidationError("The key indicator is not valid.");
        if (!rows.Any(r => r.Id == request.RecommendationId && r.ItemType == RecommendationType)) return new ValidationError("The recommendation is not valid.");

        // The automatic values come from the database, never from the app
        var info = await ewsRepository.GetTaskInfoAsync(task.Id, employeeId, cancellationToken);
        if (info?.LoanId is null) return new ValidationError("No open loan was found for this member.");

        return new EwsEvaluation(
            indicator,
            request.RecommendationId.Value,
            request.FollowUpFrequency.Value,
            request.EscalationRequired.Value,
            request.BorrowerCondition.Value,
            info,
            indicator.Score ?? 0);
    }

    public void Apply(TblJobTask task, EwsEvaluation ews)
    {
        task.EwsKeyIndicatorId = ews.KeyIndicator.Id;
        task.EwsRecommendationId = ews.RecommendationId;
        task.EwsFollowUpFrequency = ews.FollowUpFrequency.ToString();
        task.EwsEscalationRequired = ews.EscalationRequired;
        task.EwsBorrowerCondition = ews.BorrowerCondition.ToString();
        task.EwsLoanId = ews.Info.LoanId;
        task.EwsBorrowerStatus = ews.Info.BorrowerStatus;
        task.EwsDpdDays = ews.Info.DpdDays;
        task.EwsLoanOutstanding = ews.Info.LoanOutstanding;
        task.EwsOverdueAmount = ews.Info.OverdueAmount;
        task.EwsPreviousFollowUpDate = ews.Info.PreviousFollowUpDate;
        task.EwsIndicatorScore = ews.Score;
        task.EwsScore = ews.Score;
    }
}
