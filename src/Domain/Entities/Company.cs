using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Domain.Entities;
public class Company : BaseAuditableEntity
{
    public string? Email { get; set; }

    public string? Telephone { get; set; }

    public string? CompanyName { get; set; }

    public string? Siret { get; set; }

    public string? Tva { get; set; }

    public string? Title { get; set; }

    public string? Address { get; set; }

    public string? PostalCode { get; set; }

    public string? Town { get; set; }

    public string? Country { get; set; }
}
