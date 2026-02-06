using ERP.Application.InvoiceIdPattern.Dto;
using MediatR;

namespace ERP.Application.InvoiceIdPattern.Commands.CreateInvoiceIdPattern;
public class CreateMessageTemplateCommand : IRequest<MessageTemplateDto>
{
    public required string Label { get; init; }
    public required string Pattern { get; init; }
    
    public required int UserId { get; init; }
}
