using AutoMapper;
using ERP.Application.Common.Mappings;
using ERP.Domain.Entities;

namespace ERP.Application.Estimate.Dto;

public record EstimateListItemDto : IMapFrom<Domain.Entities.Estimate>
{
    public required int Id { get; init; }

    public DateTime? PublishDate { get; init; }

    public decimal? TotalTTC { get; init; }

    public required ClientCompany Client { get; init; }

    public required List<InvoiceLine> InvoiceLines { get; init; }

    public void Mapping(Profile profile)
    {
        var map = profile.CreateMap<Domain.Entities.Estimate, EstimateListItemDto>()
            .ForMember(invoice => invoice.TotalTTC, invoiceListItem => invoiceListItem.MapFrom(l => l.GetTotalTTC()));
    }
}