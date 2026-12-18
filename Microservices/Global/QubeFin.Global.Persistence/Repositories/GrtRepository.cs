using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Global.Persistence.Repositories
{
    public interface IGrtRepository
    {
        Task<TblSurvey?> GetSurveyWithAssigneesAsync(Guid surveyId, CancellationToken cancellationToken);
        Task<bool> HasCompletedCgtAsync(Guid surveyId, string completedStatus, CancellationToken cancellationToken);
        Task<TblGroupGrt?> GetBySurveyIdWithComponentsAsync(Guid surveyId, CancellationToken cancellationToken);
        Task AddAsync(TblGroupGrt grt, CancellationToken cancellationToken);
    }
    public class GrtRepository(QubeFinDataContext context) : IGrtRepository
    {
        public async Task<TblSurvey?> GetSurveyWithAssigneesAsync(Guid surveyId, CancellationToken cancellationToken)
        {
            return await context.TblSurveys.AsNoTracking()
                .Include(s => s.TblSurveyAssigneds)
                .FirstOrDefaultAsync(s => s.Id == surveyId, cancellationToken);
        }
        public async Task<bool> HasCompletedCgtAsync(Guid surveyId, string completedStatus, CancellationToken cancellationToken)
        {
            return await context.TblGroupCgts.AnyAsync(c => c.SurveyId == surveyId && c.Status == completedStatus, cancellationToken);
        }
        public async Task<TblGroupGrt?> GetBySurveyIdWithComponentsAsync(Guid surveyId, CancellationToken cancellationToken)
        {
            return await context.TblGroupGrts
                .Include(g => g.TblGroupGrtComponents)
                .FirstOrDefaultAsync(g => g.SurveyId == surveyId, cancellationToken);
        }
        public async Task AddAsync(TblGroupGrt grt, CancellationToken cancellationToken)
        {
            await context.TblGroupGrts.AddAsync(grt, cancellationToken);
        }
    }
}
