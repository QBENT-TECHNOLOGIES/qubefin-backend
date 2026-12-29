using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QubeFin.Core.Security;
using QubeFin.Loan.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Loan.Persistence;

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

        services.AddScoped<ITokenGenerator, TokenGenerator>();
        services.AddScoped<ILoanProductRepository, LoanProductRepository>();
        services.AddScoped<ILoanWorkflowRepository, LoanWorkflowRepository>();
        services.AddScoped<ILoanPurposeRepository, LoanPurposeRepository>();
        services.AddScoped<ILoanCreditAssessmentRepository, LoanCreditAssessmentRepository>();
        services.AddScoped<ILoanApplicationRepository, LoanApplicationRepository>();
        services.AddScoped<IIncomeExpenseRepository, IncomeExpenseRepository>();
        return services;
    }
}
