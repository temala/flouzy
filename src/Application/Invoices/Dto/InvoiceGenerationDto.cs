using AutoMapper;
using ERP.Application.Common.Mappings;
using ERP.Domain.Entities;

namespace ERP.Application.Invoices.Dto;

public record InvoiceGenerationDto : IMapFrom<Domain.Entities.Estimate>, IMapFrom<Invoice>
{
    public required int Id { get; init; }
    public int? IdentifierPatternId { get; init; }

    public DateTime? BillingDate { get; init; }

    public int? DueDate { get; init; }

    public InvoiceStatus? Status { get; init; }
    public string? Identifier { get; init; }
    public string? Message { get; init; }

    public decimal? TotalTTC { get; init; }
    public decimal? TotalTTCExclVat { get; init; }
    public decimal? TotalVatAmount { get; init; }

    public decimal? TotalVat { get; init; }
    public required ClientCompany Client { get; init; }
    
    public required Domain.Entities.Currency Currency { get; init; }

    public ERP.Domain.Entities.UserCompany? UserCompany { get; init; }

    public required List<InvoiceLine> InvoiceLines { get; init; }

    public required bool IsPreview { get; init; }

    public required bool IsInvoice { get; init; }

    public void Mapping(Profile profile)
    {
        profile.CreateMap<Domain.Entities.Estimate, InvoiceGenerationDto>()
            .ForMember(invoice => invoice.TotalTTC, opt => opt.MapFrom(src => src.GetTotalTTC()))
            .ForMember(invoice => invoice.TotalTTCExclVat, opt => opt.MapFrom(src => src.GetTotalNet()))
            .ForMember(invoice => invoice.TotalVatAmount, opt => opt.MapFrom(src => src.GetTotalVatAmount()))
            .ForMember(invoice => invoice.TotalVat, opt => opt.MapFrom(src => src.GetTotalVat()))
            .ForMember(invoice => invoice.IsInvoice, opt => opt.MapFrom(src => false));

        profile.CreateMap<Invoice, InvoiceGenerationDto>()
            .ForMember(invoice => invoice.TotalTTC, opt => opt.MapFrom(src => src.GetTotalTTC()))
            .ForMember(invoice => invoice.TotalTTCExclVat, opt => opt.MapFrom(src => src.GetTotalNet()))
            .ForMember(invoice => invoice.TotalVatAmount, opt => opt.MapFrom(src => src.GetTotalVatAmount()))
            .ForMember(invoice => invoice.TotalVat, opt => opt.MapFrom(src => src.GetTotalVat()))
            .ForMember(invoice => invoice.BillingDate, opt => opt.MapFrom(src => src.BillingDate))
            .ForMember(invoice => invoice.DueDate, opt => opt.MapFrom(src => src.DueDate))
            .ForMember(invoice => invoice.IdentifierPatternId, opt => opt.MapFrom(src => src.IdentifierPatternId))
            .ForMember(invoice => invoice.Identifier, opt => opt.MapFrom(src => src.Identifier))
            .ForMember(invoice => invoice.Status, opt => opt.MapFrom(src => src.Status))
            .ForMember(invoice => invoice.IsInvoice, opt => opt.MapFrom(src => true));
    }
}