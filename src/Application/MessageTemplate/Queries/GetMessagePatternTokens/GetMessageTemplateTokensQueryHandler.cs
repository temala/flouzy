using ERP.Application.Common.InvoiceIdPatternGenerator;
using ERP.Application.InvoiceIdPattern.Dto;
using MediatR;

namespace ERP.Application.InvoiceIdPattern.Queries.GetInvoiceIdPatternTokens;
public class GetMessageTemplateTokensQueryHandler : IRequestHandler<GetMessageTemplateTokensQuery, MessageTemplateTokensDto>
{
    private readonly ITokenResolverChain tokenResolverChain;

    public GetMessageTemplateTokensQueryHandler(MessageTemplateTokenResolverChain tokenResolverChain)
    {
        this.tokenResolverChain = tokenResolverChain;
    }

    public Task<MessageTemplateTokensDto> Handle(GetMessageTemplateTokensQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new MessageTemplateTokensDto() { 
            Tokens = tokenResolverChain.GetTokens().ToList(),
        });
    }
}
