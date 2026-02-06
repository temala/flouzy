namespace ERP.Application.Common.PatternGenerator;
public record Token
{
    public required string Key { get; init; }

    public required string DisplayName { get; init; }
}
