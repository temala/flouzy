namespace ERP.Application.Common.InvoiceIdPatternGenerator;
public interface IPatternGenerator
{
    public string GeneratePattern(string tokenizerPattern, ITokenResolverContext options);
}
