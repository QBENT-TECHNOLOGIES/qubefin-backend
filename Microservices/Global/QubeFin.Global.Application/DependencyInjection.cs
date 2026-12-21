using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace QubeFin.Global.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        services.AddValidatorsFromAssembly(assembly);
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(assembly);
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        // Aadhaar eKYC: mock until the real provider (Protean / UIDAI) is wired
        services.AddScoped<Members.Aadhaar.IAadhaarEkycProvider, Members.Aadhaar.MockAadhaarEkycProvider>();

        return services;
    }
}