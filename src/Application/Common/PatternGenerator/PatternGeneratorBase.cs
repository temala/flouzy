namespace ERP.Application.Common.InvoiceIdPatternGenerator;

public class PatternGeneratorBase : IPatternGenerator
{
    private readonly ITokenResolverChain tokenResolverChain;

    public PatternGeneratorBase(ITokenResolverChain tokenResolverChain)
    {
        this.tokenResolverChain = tokenResolverChain;
    }
    public string GeneratePattern(string pattern, ITokenResolverContext context)
    {
        return tokenResolverChain.Resolve(pattern, context);
    }
}

public class IdPatternGenerator : PatternGeneratorBase
{
    public IdPatternGenerator(IdPatternTokenResolverChain tokenResolverChain)
        : base(tokenResolverChain) { }
}

public class MessageTemplateGenerator : PatternGeneratorBase
{
    public MessageTemplateGenerator(MessageTemplateTokenResolverChain tokenResolverChain)
        : base(tokenResolverChain) { }
}
