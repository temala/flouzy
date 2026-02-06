using ERP.Application.Common.InvoiceIdPatternGenerator;
using ERP.Application.InvoiceIdPattern.Dto;
using MediatR;

namespace ERP.Application.InvoiceIdPattern.Queries.GetInvoiceIdPatternTokens;
public class GetInvoiceIdPatternTokensQueryHandler : IRequestHandler<GetInvoiceIdPatternTokensQuery, InvoiceIdPatternTokensDto>
{
    private readonly ITokenResolverChain tokenResolverChain;

    public GetInvoiceIdPatternTokensQueryHandler(IdPatternTokenResolverChain tokenResolverChain)
    {
        this.tokenResolverChain = tokenResolverChain;
    }

    public Task<InvoiceIdPatternTokensDto> Handle(GetInvoiceIdPatternTokensQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new InvoiceIdPatternTokensDto() { 
            Tokens = tokenResolverChain.GetTokens().ToList(),
        });
    }
}
