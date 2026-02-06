using AutoMapper;
using ERP.Application.Common.Mappings;
using ERP.Domain.Entities;

namespace ERP.Application.Invoices.Dto;

public record InvoiceListItemDto : IMapFrom<Invoice>
{
    public int Id { get; init; }

    public DateTime BillingDate { get; init; }

    public int DueDate { get; init; }

    public InvoiceStatus Status { get; init; }
    public string Identifier { get; init; }

    public decimal? TotalTTC { get; init; }
    public ClientCompany Client { get; init; }

    public List<InvoiceLine> InvoiceLines { get; init; }

    public Domain.Entities.Currency Currency { get; init; }

    public void Mapping(Profile profile)
    {
        var map = profile.CreateMap<Invoice, InvoiceListItemDto>()
            .ForMember(invoice => invoice.TotalTTC, invoiceListItem => invoiceListItem.MapFrom(l => l.GetTotalTTC()));
    }
}