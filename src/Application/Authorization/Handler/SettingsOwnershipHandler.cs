using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Authorization;

public class SettingsOwnershipHandler(ICurrentUserService currentUserService, IApplicationDbContext dbContext): EntityAuthorizationRequirementBase(currentUserService)
{
    public override async Task<bool> IsValid(int id)
    {
        var userId = currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
        {
            return false; // User is not authenticated
        }

        var settings = await dbContext.UserSettings
            .FirstOrDefaultAsync(setting => setting.UserId == userId);
        
        if (settings is null || settings.UserId != userId)
        {
            return false;
        }

        return true;
    }
}