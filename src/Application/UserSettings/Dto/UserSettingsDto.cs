namespace ERP.Application.UserSettings.Dto;
public record UserSettingsDto
{
    public int? Id { get; init; }
    public string? PreferredLanguage { get; init; }
    
    public int DefaultUserCompanyId { get; init; }
    public Domain.Entities.Currency? Currency { get; init; }
}
