using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Tenant.Application.Dtos
{
    public class CreateCompanyResponse
    {
        public Guid CompanyId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Currency { get; set; } = string.Empty;
    }
}
