using ERP.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Authorization;

public class ClientOwnershipHandler(ICurrentUserService currentUserService, IApplicationDbContext dbContext): EntityAuthorizationRequirementBase(currentUserService)
{
    public override async Task<bool> IsValid(int id)
    {
        var userId = currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
        {
            return false; // User is not authenticated
        }

        var client = await dbContext.Clients
            .Include(client => client.UserCompany)
            .FirstOrDefaultAsync(client => client.Id == id);

        if (client is null || client.UserCompany.UserId != userId)
        {
            return false;
        }

        return true;
    }
}