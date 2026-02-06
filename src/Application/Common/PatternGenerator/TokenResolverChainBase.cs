using ERP.Application.Common.PatternGenerator;
using ERP.Application.Common.PatternGenerator.PatternGeneratorResource;

namespace ERP.Application.Common.InvoiceIdPatternGenerator;

public class TokenResolverChainBase : ITokenResolverChain
{
    private readonly ITokenResolver? chainHead;

    public TokenResolverChainBase(IEnumerable<ITokenResolver> resolvers)
    {
        var resolversList = resolvers.ToList();

        if (!resolversList.Any())
        {
            throw new ArgumentException(PatternGeneratorResource.NoTokenResolverRegistered);
        }

        chainHead = resolversList.First();

        Init(resolversList);
    }

    void Init(List<ITokenResolver> resolversList)
    {
        var resolver = chainHead;

        for (int i = 1; i < resolversList.Count; i++)
        {
            resolver.SetNext(resolversList[i]);

            resolver = resolversList[i];
        }
    }


    public string Resolve(string pattern, ITokenResolverContext context)
    {
        return chainHead.Resolve(pattern, context);
    }

    public IEnumerable<Token> GetTokens()
    {
        var resolver = chainHead;

        while (resolver != null)
        {
            yield return resolver.Token;

            resolver = resolver.Next;
        }
    }
}

public class IdPatternTokenResolverChain : TokenResolverChainBase
{
    public IdPatternTokenResolverChain(IEnumerable<IIdPatternTokenResolver> resolvers)
        : base(resolvers) { }
}

public class MessageTemplateTokenResolverChain : TokenResolverChainBase
{
    public MessageTemplateTokenResolverChain(IEnumerable<IMessageTemplateTokenResolver> resolvers)
        : base(resolvers) { }
}


public record TokenResolverEmptyPreviewContext : ITokenResolverContext;
public class IdPatternTokenResolverContext : ICounterTokenResolverContext, IClientIdTokenResolverContext
{
    public IdPatternTokenResolverContext(int counter, int clientId)
    {
        Counter = counter;
        ClientId = clientId;
    }

    public int Counter { get; set; }
    public int ClientId { get; set; }
}

public class MessageTemplateTokenResolverContext : InvoiceNumberTokenResolverContext, DueDateTokenResolverContext, IClientNameTokenResolverContext
{
    public MessageTemplateTokenResolverContext(string invoiceIdentifier, int dueDate, string clientName)
    {
        InvoiceIdentifier = invoiceIdentifier;
        DueDate = dueDate;
        ClientName = clientName;
    }

    public string InvoiceIdentifier { get; set; }
    public int DueDate { get; set; }
    public string ClientName { get; set; }
}