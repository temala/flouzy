using ERP.Application.Common.Exceptions;

namespace ERP.Application.Authorization;

using ERP.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

public abstract class EntityAuthorizationRequirementBase(ICurrentUserService currentUserService) : IEntityAuthorizationRequirement
{
    public abstract Task<bool> IsValid(int id);

    public string GetUserId()
    {
        if (currentUserService.UserId == null)
        {
            throw new ForbiddenAccessException();
        }

        return currentUserService.UserId;
    }
}

public class UserCompanyOwnershipHandler(ICurrentUserService currentUserService, IApplicationDbContext dbContext) : EntityAuthorizationRequirementBase(currentUserService)
{
    public override async Task<bool> IsValid(int id)
    {
        var userId = currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
        {
            return false; // User is not authenticated
        }

        var userCompany = await dbContext.UserCompany
            .FirstOrDefaultAsync(cp => cp.Id == id);

        if (userCompany is null || userCompany.UserId != userId)
        {
            return false;
        }

        return true;
    }
}