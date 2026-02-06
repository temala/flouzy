using System.Reflection;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Entities;
using ERP.Infrastructure.Persistence.Interceptors;
using Duende.IdentityServer.EntityFramework.Options;
using MediatR;
using Microsoft.AspNetCore.ApiAuthorization.IdentityServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ERP.Infrastructure.Persistence;
public class ApplicationDbContext : ApiAuthorizationDbContext<ApplicationUser>, IApplicationDbContext
{
    private readonly IMediator _mediator;
    private readonly AuditableEntitySaveChangesInterceptor _auditableEntitySaveChangesInterceptor;
    
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IOptions<OperationalStoreOptions> operationalStoreOptions,
        IMediator mediator,
        AuditableEntitySaveChangesInterceptor auditableEntitySaveChangesInterceptor) 
        : base(options, operationalStoreOptions)
    {
        _mediator = mediator;
        _auditableEntitySaveChangesInterceptor = auditableEntitySaveChangesInterceptor;
    }    
    public DbSet<ClientCompany> Clients => Set<ClientCompany>();
    public DbSet<Mission> Missions => Set<Mission>();
    public DbSet<Cra> CraList => Set<Cra>();
    public DbSet<CraDay> CraDays => Set<CraDay>();
    public DbSet<Estimate> Estimates => Set<Estimate>();
    public DbSet<Invoice> Invoices  => Set<Invoice>();
    public DbSet<InvoiceLine> InvoiceLines  => Set<InvoiceLine>();
    public DbSet<UserCompany> UserCompany => Set<UserCompany>();

    public DbSet<UserSettings> UserSettings => Set<UserSettings>();
    public DbSet<InvoiceIdPattern> InvoiceIdPatterns => Set<InvoiceIdPattern>();
    public DbSet<MessageTemplate> MessageTemplates => Set<MessageTemplate>();
    public DbSet<Currency> Currencies => Set<Currency>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        builder.Entity<InvoiceBase>()
        .HasDiscriminator<string>("Discriminator")
        .HasValue<Estimate>("Estimate")
        .HasValue<Invoice>("Invoice");

        builder.Entity<Estimate>()
            .HasMany(i => i.InvoiceLines);

        builder.Entity<Invoice>()
            .HasMany(i => i.InvoiceLines);
        
        base.OnModelCreating(builder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(_auditableEntitySaveChangesInterceptor);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _mediator.DispatchDomainEvents(this);

        return await base.SaveChangesAsync(cancellationToken);
    }
}