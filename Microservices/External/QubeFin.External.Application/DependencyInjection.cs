using QubeFin.External.Application.Equifax;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QubeFin.External.Application.Cashfree;
using QubeFin.External.Application.Sms;
using QubeFin.External.Application.Verifications;
using QubeFin.External.Persistence;

namespace QubeFin.External.Application;

public static class DependencyInjection
{
    // For the External API: the MediatR handlers and validators, plus the services below.
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(assembly);
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);
        return services.AddExternalServices(configuration);
    }

    // For a service that only calls the verifications (e.g. Global): the Cashfree client, the verification service and
    // the repositories. The host must already have its QubeFinDataContext and a "Cashfree" configuration section.
    public static IServiceCollection AddExternalServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<CashfreeSettings>(configuration.GetSection("Cashfree"));
        services.AddHttpClient<ICashfreeClient, CashfreeClient>(client => client.Timeout = TimeSpan.FromSeconds(30));
        services.Configure<EquifaxSettings>(configuration.GetSection("Equifax"));
        services.AddHttpClient<IEquifaxClient, EquifaxClient>(client => client.Timeout = TimeSpan.FromSeconds(60));
        services.AddScoped<IVerificationService, VerificationService>();
        services.AddExternalRepositories();
        return services.AddSmsServices(configuration);
    }

    // The SMS provider: a typed HttpClient (TLS 1.2+, 30s).
    private static IServiceCollection AddSmsServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient<ISmsService, SmsService>(client => client.Timeout = TimeSpan.FromSeconds(30))
            .ConfigurePrimaryHttpMessageHandler(() =>
            {
                var handler = new SocketsHttpHandler
                {
                    SslOptions = { EnabledSslProtocols = System.Security.Authentication.SslProtocols.Tls12 | System.Security.Authentication.SslProtocols.Tls13 }
                };
                if (configuration.GetValue<bool>("Sms:SkipCertValidation"))
                    handler.SslOptions.RemoteCertificateValidationCallback = (_, _, _, _) => true;
                return handler;
            });
        return services;
    }
}
