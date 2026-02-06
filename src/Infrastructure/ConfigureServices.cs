using System.Net.Mail;
using System.Net;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;
using ERP.Application.Common.Interfaces;
using ERP.Application.Invoices.Dto;
using ERP.Domain.Entities;
using ERP.Infrastructure.FileGenerator;
using ERP.Infrastructure.Identity;
using ERP.Infrastructure.Persistence;
using ERP.Infrastructure.Persistence.Interceptors;
using ERP.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ERP.Infrastructure.FileGenerator.InvoiceTitleStrategy;
using IdentityResource = Duende.IdentityServer.EntityFramework.Entities.IdentityResource;

namespace Microsoft.Extensions.DependencyInjection;

public static class ConfigureServices
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<AuditableEntitySaveChangesInterceptor>();

        services.AddDbContext<IApplicationDbContext, ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        services.AddScoped<ApplicationDbContextInitialiser>();

        services
            .AddDefaultIdentity<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();
        services.AddIdentityServer()
            .AddApiAuthorization<ApplicationUser, ApplicationDbContext>();
        services
            .AddAuthentication()
            .AddIdentityServerJwt();
        services.AddAuthorization(options => options.AddPolicy("profile", policy => policy.RequireClaim("scope", "foo")));
        
        services.AddTransient<IDateTime, DateTimeService>();
        services.AddTransient<IIdentityService, IdentityService>();

        services.AddTransient<IPdfGenerator<Cra>, CraPdfGenerator>();
        services.AddTransient<IPdfGenerator<InvoiceGenerationDto>, InvoicePdfGenerator>();

        services.AddHttpClient<IImageDownloader, ImageDownloader>();
        services.AddScoped<IInvoiceTitleResolver, InvoiceTitleResolver>();
        services.AddScoped<IEmailService, SmtpEmailService>();

        services.AddSingleton(s =>
        {
            var smtpSettings = s.GetRequiredService<IConfiguration>().GetSection("SmtpSettings");
            var smtpClientFactory = new SmtpClientFactory(smtpSettings);
            return smtpClientFactory.CreateClient();
        });

        services.Configure<AzureStorageSettings>(configuration.GetSection("AzureStorage"));

        services.AddTransient<IStorageService, AzureStorageBlobService>();

        return services;
    }
}