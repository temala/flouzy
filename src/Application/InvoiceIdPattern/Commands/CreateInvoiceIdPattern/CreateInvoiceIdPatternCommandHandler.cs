using ERP.Application.Common.Interfaces;
using ERP.Application.Common.InvoiceIdPatternGenerator;
using ERP.Application.InvoiceIdPattern.Dto;
using ERP.Domain.Events;
using MediatR;


namespace ERP.Application.InvoiceIdPattern.Commands.CreateInvoiceIdPattern;

public class CreateInvoiceIdPatternCommandHandler : IRequestHandler<CreateInvoiceIdPatternCommand, InvoiceIdPatternDto>
{
    private readonly IApplicationDbContext context;
    private readonly ICurrentUserService _userService;
    private readonly IPatternGenerator patternGenerator;

    public CreateInvoiceIdPatternCommandHandler(IApplicationDbContext context,ICurrentUserService userService, IdPatternGenerator patternGenerator)
    {
        this.context = context;
        _userService = userService;
        this.patternGenerator = patternGenerator;
    }

    public async Task<InvoiceIdPatternDto> Handle(CreateInvoiceIdPatternCommand command, CancellationToken cancellationToken)
    {
        var entity = new Domain.Entities.InvoiceIdPattern {Label = command.Label, Pattern = command.Pattern, UserId = _userService.UserId};

        context.InvoiceIdPatterns.Add(entity);

        await context.SaveChangesAsync(cancellationToken);

        entity.AddDomainEvent(new InvoiceIdPatternCreatedEvent(entity));

        return new InvoiceIdPatternDto()
        {
            Id = entity.Id, Label = entity.Label, Pattern = entity.Pattern, GeneratedPattern = patternGenerator.GeneratePattern(entity.Pattern, new TokenResolverEmptyPreviewContext()),
        };
    }
}