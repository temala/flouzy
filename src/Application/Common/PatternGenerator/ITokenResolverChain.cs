using ERP.Application.Common.PatternGenerator;

namespace ERP.Application.Common.InvoiceIdPatternGenerator;
public interface ITokenResolverChain
{
    public string Resolve(string pattern, ITokenResolverContext context);
    public IEnumerable<Token> GetTokens();
}
