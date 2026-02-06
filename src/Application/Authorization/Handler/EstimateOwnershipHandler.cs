using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Authorization;

public class EstimateOwnershipHandler(ICurrentUserService currentUserService, IApplicationDbContext dbContext): EntityAuthorizationRequirementBase(currentUserService)
{
    public override async Task<bool> IsValid(int id)
    {
        var userId = currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
        {
            return false;; // User is not authenticated
        }

        var invoice = await dbContext.Estimates
            .Include(invoice => invoice.UserCompany)
            .FirstOrDefaultAsync(invoice => invoice.Id == id);
        
        if (invoice is null || invoice.UserCompany.UserId != userId)
        {
            return false;
        }

        return true;
    }
}