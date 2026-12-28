using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QubeFin.Core.Security;
using QubeFin.Global.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Global.Persistence;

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
        services.AddScoped<IAdministrativeUnitRepository, AdministrativeUnitRepository>();
        services.AddScoped<IOrganizationUnitTypeRepository, OrganizationUnitTypeRepository>();
        services.AddScoped<IOrganizationUnitRepository, OrganizationUnitRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<IBankRepository, BankRepository>();
        services.AddScoped<ISurveyCommitteeRepository, SurveyCommitteeRepository>();
        services.AddScoped<ISurveyRepository, SurveyRepository>();
        services.AddScoped<IBranchSurveyRepository, BranchSurveyRepository>();
        services.AddScoped<ISurveyDocumentRepository, SurveyDocumentRepository>();
        services.AddScoped<ISurveyEvaluationRepository, SurveyEvaluationRepository>();
        services.AddScoped<ISurveyApprovalRepository, SurveyApprovalRepository>();
        services.AddScoped<IGroupSurveyRepository, GroupSurveyRepository>();
        services.AddScoped<IGroupRepository, GroupRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IMemberRepository, MemberRepository>();
        services.AddScoped<IMobileOtpRepository, MobileOtpRepository>();
        services.AddScoped<IListScopeRepository, ListScopeRepository>();
        services.AddScoped<ISourcingRepository, SourcingRepository>();
        services.AddScoped<ICgtRepository, CgtRepository>();
        services.AddScoped<IGrtRepository, GrtRepository>();
        services.AddScoped<IMobilizationRepository, MobilizationRepository>();
        services.AddScoped<IGroupTransferRepository, GroupTransferRepository>();
        return services;
    }
}