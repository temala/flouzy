using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP.Domain.Entities;

namespace ERP.Application.Estimate.Dto;

public record UpdateEstimateListItemDto
{
    public required int Id { get; set; }
    public required Product Product { get; set; }

    public required int ProductId { get; set; }

    public required DateTime Date { get; set; }

    public required int Quantity { get; set; }
}