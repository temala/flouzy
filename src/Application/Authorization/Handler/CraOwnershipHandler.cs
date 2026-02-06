using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Authorization;

public class CraOwnershipHandler(ICurrentUserService currentUserService, IApplicationDbContext dbContext): EntityAuthorizationRequirementBase(currentUserService)
{
    public override async Task<bool> IsValid(int id)
    {
        var userId = currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
        {
            return false;; // User is not authenticated
        }

        var cra = await dbContext.CraList
            .Include(cra=>cra.Mission)
            .FirstOrDefaultAsync(cra => cra.Id == id);
        
        if (cra is null || cra.Mission.UserId != userId)
        {
            return false;
        }

        return true;
    }
}