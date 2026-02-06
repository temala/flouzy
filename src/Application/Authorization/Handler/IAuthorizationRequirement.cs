namespace ERP.Application.Authorization;

public interface IEntityAuthorizationRequirement
{ 
    Task<bool> IsValid(int id);
}