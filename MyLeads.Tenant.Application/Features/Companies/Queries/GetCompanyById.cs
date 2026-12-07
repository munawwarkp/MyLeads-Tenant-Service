using MyLeads.Tenant.Application.Interfaces;
using MyLeads.Tenant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Tenant.Application.Features.Companies.Queries
{
    public class GetCompanyById(ICompanyRespository companyRespository)
    {
        public async Task<Company?> ExecuteAsync(
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            return await companyRespository.GetByIdAsync(
                companyId,
                cancellationToken);
        }
    }
}
