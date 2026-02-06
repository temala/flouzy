using System.Reflection;
using ERP.Application.Authorization;
using ERP.Application.Common.Behaviours;
using ERP.Application.Common.InvoiceIdPatternGenerator;
using FluentValidation;
using MediatR;

namespace Microsoft.Extensions.DependencyInjection;

public static class ConfigureServices
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddMediatR(Assembly.GetExecutingAssembly());
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehaviour<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehaviour<,>));
        services.AddSingleton<IdPatternTokenResolverChain>();
        services.AddSingleton<MessageTemplateTokenResolverChain>();
        services.AddSingleton<IdPatternGenerator>();
        services.AddSingleton<MessageTemplateGenerator>();
        services.RegisterTokenResolvers();
        
        services.AddScoped<InvoiceOwnershipHandler>();
        services.AddScoped<EstimateOwnershipHandler>();
        services.AddScoped<UserCompanyOwnershipHandler>();
        services.AddScoped<ClientOwnershipHandler>();
        services.AddScoped<CraOwnershipHandler>();
        services.AddScoped<MissionOwnershipHandler>();
        services.AddScoped<SettingsOwnershipHandler>();

        return services;
    }
}