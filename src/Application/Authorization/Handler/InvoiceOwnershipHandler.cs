using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Application.Authorization;

public class InvoiceOwnershipHandler(ICurrentUserService currentUserService, IServiceProvider serviceProvider): EntityAuthorizationRequirementBase(currentUserService)
{
    public override async Task<bool> IsValid(int id)
    {
        var userId = currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
        {
            return false;; // User is not authenticated
        }

        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
        var invoice = await dbContext.Invoices
            .Include(invoice => invoice.UserCompany)
            .FirstOrDefaultAsync(invoice => invoice.Id == id);
        
        if (invoice is null || invoice.UserCompany.UserId != userId)
        {
            return false;
        }

        return true;
    }
}