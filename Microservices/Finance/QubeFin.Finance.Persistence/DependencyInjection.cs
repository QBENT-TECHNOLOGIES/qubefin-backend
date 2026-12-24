using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QubeFin.Finance.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Finance.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<QubeFinDataContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DataConnection"), sqlOptions => sqlOptions.UseNetTopologySuite());
            options.EnableSensitiveDataLogging(false);
        });
        services.AddScoped<IUnitOfWork>(options => options.GetRequiredService<QubeFinDataContext>());

        services.AddScoped<IAccountLedgerRepository, AccountLedgerRepository>();
        services.AddScoped<IAccountGroupRepository, AccountGroupRepository>();
        services.AddScoped<IAccountHeadRepository, AccountHeadRepository>();
        return services;
    }
}
