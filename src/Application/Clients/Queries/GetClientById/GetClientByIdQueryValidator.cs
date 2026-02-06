using ERP.Application.Authorization;
using ERP.Application.Clients.Resource;
using FluentValidation;

namespace ERP.Application.Clients.Queries.GetClientById;

// ReSharper disable once UnusedType.Global
public class GetClientByIdQueryValidator : AbstractValidator<GetClientByIdQuery>
{
    public GetClientByIdQueryValidator(ClientOwnershipHandler ownershipHandler)
    {
        RuleFor(q=>q.Id)
            .GreaterThanOrEqualTo(1)
            .WithMessage(ClientResourceUI.ClientReferenceIdValidation);
        
        RuleFor(x => x.Id)
            .MustAsync((clientId, cancellationToken) => ownershipHandler.IsValid(clientId))
            .WithMessage(ClientResourceUI.CompanyOwnershipValidation);
    }
}