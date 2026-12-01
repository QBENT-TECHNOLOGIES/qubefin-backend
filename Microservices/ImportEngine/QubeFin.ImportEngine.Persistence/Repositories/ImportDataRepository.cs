using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;

namespace QubeFin.ImportEngine.Persistence.Repositories;

public interface IImportDataRepository
{
    Task ExecuteImportSpAsync(string spName, string dataJson, Guid importJobId, CancellationToken cancellationToken = default);
}

public class ImportDataRepository(QubeFinDataContext context) : IImportDataRepository
{
    public async Task ExecuteImportSpAsync(string spName, string dataJson, Guid importJobId, CancellationToken cancellationToken = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        await context.Database.ExecuteSqlRawAsync(
            $"EXEC {spName} @Data = @Data, @ImportJobId = @ImportJobId",
            [new SqlParameter("@Data", dataJson), new SqlParameter("@ImportJobId", importJobId)], cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }
}
