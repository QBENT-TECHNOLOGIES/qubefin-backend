using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Global.Persistence.Repositories
{
    public interface IMobilizationRepository
    {
        Task<TblSurvey?> GetSurveyWithAssigneesAsync(Guid surveyId, CancellationToken cancellationToken);
        Task<TblSurvey?> GetSurveyAsync(Guid surveyId, CancellationToken cancellationToken);
        Task<TblGroupBorrower?> GetBorrowerAsync(Guid borrowerId, Guid surveyId, CancellationToken cancellationToken);
        Task AddBorrowerAsync(TblGroupBorrower borrower, CancellationToken cancellationToken);
    }
    public class MobilizationRepository(QubeFinDataContext context) : IMobilizationRepository
    {
        public async Task<TblSurvey?> GetSurveyWithAssigneesAsync(Guid surveyId, CancellationToken cancellationToken)
        {
            return await context.TblSurveys.AsNoTracking()
                .Include(s => s.TblSurveyAssigneds)
                .FirstOrDefaultAsync(s => s.Id == surveyId, cancellationToken);
        }
        public async Task<TblSurvey?> GetSurveyAsync(Guid surveyId, CancellationToken cancellationToken)
        {
            return await context.TblSurveys.AsNoTracking().FirstOrDefaultAsync(s => s.Id == surveyId, cancellationToken);
        }
        public async Task<TblGroupBorrower?> GetBorrowerAsync(Guid borrowerId, Guid surveyId, CancellationToken cancellationToken)
        {
            return await context.TblGroupBorrowers.FirstOrDefaultAsync(b => b.Id == borrowerId && b.SurveyId == surveyId, cancellationToken);
        }
        public async Task AddBorrowerAsync(TblGroupBorrower borrower, CancellationToken cancellationToken)
        {
            await context.TblGroupBorrowers.AddAsync(borrower, cancellationToken);
        }
    }
}
