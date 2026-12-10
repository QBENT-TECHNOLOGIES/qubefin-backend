using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QubeFin.App.Persistence.Repositories;
using QubeFin.Hrms.Persistence.Repositories;
using QubeFin.Core.Security;
using QubeFin.Persistence;

namespace QubeFin.Hrms.Persistence;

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
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IAttendanceRepository, AttendanceRepository>();
        services.AddScoped<IApprovalWorkflowRepository, ApprovalWorkflowRepository>();
        services.AddScoped<IApprovalWorkflowEventRepository, ApprovalWorkflowEventRepository>();
        services.AddScoped<IHolidayRepository, HolidayRepository>();
        services.AddScoped<ISalaryComponentRepository, SalaryComponentRepository>();
        services.AddScoped<ISalaryComponentCategoryRepository, SalaryComponentCategoryRepository>();
        services.AddScoped<ILeaveRepository, LeaveRepository>();
        // AWS file storage shared with the External project
        services.AddSingleton<QubeFin.External.Persistence.Repositories.IAwsFileStorage, QubeFin.External.Persistence.Repositories.AwsFileStorage>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository > ();
        services.AddScoped<ICandidateRepository, CandidateRepository > ();
        services.AddScoped<IInterviewPanelRepository, InterviewPanelRepository> ();
        return services;
    }
}
