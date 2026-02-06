using ERP.Application.Common.InvoiceIdPatternGenerator;
using ERP.Application.InvoiceIdPattern.Resource;
using FluentValidation;

namespace ERP.Application.InvoiceIdPattern.Commands.CreateInvoiceIdPattern;

public class CreateInvoiceIdPatternCommandValidator : AbstractValidator<CreateInvoiceIdPatternCommand>
{
    private readonly IEnumerable<string> _requiredTokens = new[] {RequiredTokensKeys.CounterToken};

    public CreateInvoiceIdPatternCommandValidator()
    {
        RuleFor(command => command.Pattern)
            .Must(ContainRequiredTokens)
            .WithMessage(InvoiceIdPatternResourceUI.PatternMustIncludeOneCounter);
        
        RuleFor(command => command.Label)
            .NotEmpty()
            .WithMessage(InvoiceIdPatternResourceUI.PatternLabelEmpty);
    }

    private bool ContainRequiredTokens(string pattern)
    {
        return _requiredTokens.Any(pattern.Contains);
    }
}