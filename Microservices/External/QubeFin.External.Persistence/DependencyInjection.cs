using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QubeFin.Persistence;
using QubeFin.External.Persistence.Repositories;

namespace QubeFin.External.Persistence;

public static class DependencyInjection
{
    // For the External API itself: the database context and the repositories.
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<QubeFinDataContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DataConnection"), sqlOptions => sqlOptions.UseNetTopologySuite());
            options.EnableSensitiveDataLogging(false);
        });
        services.AddScoped<IUnitOfWork>(options => options.GetRequiredService<QubeFinDataContext>());
        return services.AddExternalRepositories();
    }

    // For a service that already has its own QubeFinDataContext (e.g. Global): only the repositories.
    public static IServiceCollection AddExternalRepositories(this IServiceCollection services)
    {
        services.AddScoped<IVerificationRepository, VerificationRepository>();
        services.AddScoped<ICreditBureauRepository, CreditBureauRepository>();
        services.AddSingleton<IAwsFileStorage, AwsFileStorage>();
        return services;
    }
}
