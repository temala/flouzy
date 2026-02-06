using ERP.Application.InvoiceIdPattern.Dto;
using MediatR;

namespace ERP.Application.InvoiceIdPattern.Queries.GetInvoiceIdPatternTokens;
public record GetMessageTemplateTokensQuery : IRequest<MessageTemplateTokensDto>
{

}