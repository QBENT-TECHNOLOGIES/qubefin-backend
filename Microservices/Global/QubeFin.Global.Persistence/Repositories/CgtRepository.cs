using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Global.Persistence.Repositories
{
    public interface ICgtRepository
    {
        Task<TblSurvey?> GetSurveyWithAssigneesAsync(Guid surveyId, CancellationToken cancellationToken);
        Task<TblGroupCgt?> GetBySurveyIdWithTopicsAsync(Guid surveyId, CancellationToken cancellationToken);
        Task<int> CountBorrowersAsync(Guid surveyId, CancellationToken cancellationToken);
        Task AddAsync(TblGroupCgt cgt, CancellationToken cancellationToken);
    }
    public class CgtRepository(QubeFinDataContext context) : ICgtRepository
    {
        public async Task<TblSurvey?> GetSurveyWithAssigneesAsync(Guid surveyId, CancellationToken cancellationToken)
        {
            return await context.TblSurveys.AsNoTracking()
                .Include(s => s.TblSurveyAssigneds)
                .FirstOrDefaultAsync(s => s.Id == surveyId, cancellationToken);
        }
        public async Task<TblGroupCgt?> GetBySurveyIdWithTopicsAsync(Guid surveyId, CancellationToken cancellationToken)
        {
            return await context.TblGroupCgts
                .Include(c => c.TblGroupCgtTopics)
                .FirstOrDefaultAsync(c => c.SurveyId == surveyId, cancellationToken);
        }
        public async Task<int> CountBorrowersAsync(Guid surveyId, CancellationToken cancellationToken)
        {
            return await context.TblGroupBorrowers.AsNoTracking().CountAsync(b => b.SurveyId == surveyId, cancellationToken);
        }
        public async Task AddAsync(TblGroupCgt cgt, CancellationToken cancellationToken)
        {
            await context.TblGroupCgts.AddAsync(cgt, cancellationToken);
        }
    }
}
