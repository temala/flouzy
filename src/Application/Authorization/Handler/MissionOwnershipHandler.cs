using ERP.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Authorization;

public class MissionOwnershipHandler(ICurrentUserService currentUserService, IApplicationDbContext dbContext): EntityAuthorizationRequirementBase(currentUserService)
{
    public override async Task<bool> IsValid(int id)
    {
        var userId = currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
        {
            return false; // User is not authenticated
        }
 
        var mission = await dbContext.Missions
            .FirstOrDefaultAsync(mission => mission.Id == id);
        
        if (mission is null || mission.UserId != userId)
        {
            return false;
        }

        return true;
    }
}