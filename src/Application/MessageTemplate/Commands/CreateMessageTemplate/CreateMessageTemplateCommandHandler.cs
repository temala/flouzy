using ERP.Application.Common.Interfaces;
using ERP.Application.Common.InvoiceIdPatternGenerator;
using ERP.Application.InvoiceIdPattern.Dto;
using ERP.Domain.Events;
using MediatR;


namespace ERP.Application.InvoiceIdPattern.Commands.CreateInvoiceIdPattern;
public class CreateMessageTemplateCommandHandler : IRequestHandler<CreateMessageTemplateCommand, MessageTemplateDto>
{
    private readonly IApplicationDbContext context;
    private readonly IPatternGenerator messageTemplateGenerator;

    public CreateMessageTemplateCommandHandler(IApplicationDbContext context,MessageTemplateGenerator patternGenerator)
    {
        this.context = context;
        this.messageTemplateGenerator = patternGenerator;
    }

    public async Task<MessageTemplateDto> Handle(CreateMessageTemplateCommand request, CancellationToken cancellationToken)
    {
        var entity = new Domain.Entities.MessageTemplate
        {
            Label = request.Label,
            Pattern = request.Pattern
        };

        entity.AddDomainEvent(new MessagePatternCreatedEvent(entity));

        context.MessageTemplates.Add(entity);

        await context.SaveChangesAsync(cancellationToken);

        return new MessageTemplateDto()
        {
            Id = entity.Id,
            Pattern = entity.Pattern,
            Label = entity.Label,
            GeneratedPattern = messageTemplateGenerator.GeneratePattern(entity.Pattern,new TokenResolverEmptyPreviewContext()),
        };
    }
}