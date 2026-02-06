using AutoMapper;
using ERP.Application.Common.Mappings;
using ERP.Domain.Entities;


namespace ERP.Application.Estimate.Dto;
public record EstimateDto : IMapFrom<Domain.Entities.Estimate>
{
    public required int Id { get; init; }

    public DateTime? PublishDate { get; init; }

    public string? Message { get; init; }

    public decimal? TotalTTC { get; init; }
    public decimal? TotalTTCExclVat { get; init; }
    public decimal? TotalVatAmount { get; init; }

    public decimal? TotalVat { get; init; }
    public required ClientCompany Client { get; init; }

    public Domain.Entities.UserCompany? UserCompany { get; init; }

    public required Domain.Entities.Currency Currency { get; init; }
    
    public required List<InvoiceLine> InvoiceLines { get; init; }

    public void Mapping(Profile profile)
    {
        var map = profile.CreateMap<Domain.Entities.Estimate, EstimateDto>()
            .ForMember(invoice => invoice.TotalTTC, invoiceListItem => invoiceListItem.MapFrom(l => l.GetTotalTTC()))
            .ForMember(invoice => invoice.TotalTTCExclVat, invoiceListItem => invoiceListItem.MapFrom(l => l.GetTotalNet()))
            .ForMember(invoice => invoice.TotalVatAmount, invoiceListItem => invoiceListItem.MapFrom(l => l.GetTotalVatAmount()))
            .ForMember(invoice => invoice.TotalVat, invoiceListItem => invoiceListItem.MapFrom(l => l.GetTotalVat()));
    }
}
