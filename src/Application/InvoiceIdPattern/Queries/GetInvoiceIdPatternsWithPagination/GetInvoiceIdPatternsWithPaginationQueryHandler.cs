using ERP.Application.Common.Interfaces;
using ERP.Application.Common.InvoiceIdPatternGenerator;
using ERP.Application.Common.Models;
using ERP.Application.InvoiceIdPattern.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.InvoiceIdPattern.Queries.GetInvoiceIdPatternsWithPagination;

public class GetInvoiceIdPatternsWithPaginationQueryHandler : IRequestHandler<GetInvoiceIdPatternsWithPaginationQuery, IReadOnlyCollection<InvoiceIdPatternDto>>
{
    private readonly IApplicationDbContext context;
    private readonly ICurrentUserService _userService;
    private readonly IPatternGenerator patternGenerator;

    public GetInvoiceIdPatternsWithPaginationQueryHandler(IApplicationDbContext context,ICurrentUserService userService, IdPatternGenerator patternGenerator)
    {
        this.context = context;
        _userService = userService;
        this.patternGenerator = patternGenerator;
    }

    public async Task<IReadOnlyCollection<InvoiceIdPatternDto>> Handle(GetInvoiceIdPatternsWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var patterns = (await context.InvoiceIdPatterns.Where(p=>p.UserId==_userService.UserId).ToListAsync(cancellationToken: cancellationToken)).Select(
            patternObject => new InvoiceIdPatternDto
            {
                Id = patternObject.Id,
                Label = patternObject.Label,
                Pattern = patternObject.Pattern,
                GeneratedPattern = patternGenerator.GeneratePattern(
                patternObject.Pattern,
                request.ClientId.HasValue ?
                new IdPatternTokenResolverContext(patternObject.Counter, request.ClientId.Value) : new TokenResolverEmptyPreviewContext())
            }
            ).ToList();
        return patterns;
    }
}
