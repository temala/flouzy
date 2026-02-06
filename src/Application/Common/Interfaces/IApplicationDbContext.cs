using ERP.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<ClientCompany> Clients { get; }
    DbSet<Mission> Missions { get; }
    DbSet<Cra> CraList { get; }
    DbSet<CraDay> CraDays { get; }

    DbSet<Invoice> Invoices { get; }
    DbSet<Domain.Entities.Estimate> Estimates { get; }
    DbSet<InvoiceLine> InvoiceLines { get; }
    DbSet<Domain.Entities.UserCompany> UserCompany { get; }
    DbSet<ERP.Domain.Entities.UserSettings> UserSettings { get; }
    DbSet<Domain.Entities.InvoiceIdPattern> InvoiceIdPatterns { get; }
    DbSet<Domain.Entities.MessageTemplate> MessageTemplates { get; }
    DbSet<Domain.Entities.Currency> Currencies { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
