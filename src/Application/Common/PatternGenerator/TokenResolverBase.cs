using ERP.Application.Common.PatternGenerator;

namespace ERP.Application.Common.InvoiceIdPatternGenerator;

public abstract class TokenResolverBase : ITokenResolver
{
    public ITokenResolver? Next { get; private set; }
    public Token Token { get; protected init; }

    protected TokenResolverBase(Token token)
    {
        this.Token = token;
    }

    public ITokenResolver SetNext(ITokenResolver resolver)
    {
        Next = resolver;
        return resolver;
    }

    public virtual string Resolve(string pattern, ITokenResolverContext context)
    {
        pattern = pattern.Replace(Token.Key, ResolveToken(Token.Key, context));
        return Next?.Resolve(pattern, context) ?? pattern;
    }

    protected abstract string ResolveToken(string token, ITokenResolverContext context);
}