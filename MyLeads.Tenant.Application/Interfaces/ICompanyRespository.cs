using MyLeads.Tenant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Tenant.Application.Interfaces
{
    public interface ICompanyRespository
    {
        Task<Company?> GetByIdempotencyKeyAsync(
            string idempotencyKey,
            CancellationToken cancellationToken = default);

        Task AddAsync(
           Company company,
           CancellationToken cancellationToken = default);

        Task SaveChangesAsync(
            CancellationToken cancellationToken = default);

        Task<Company?> GetByIdAsync(
            Guid companyId,
            CancellationToken cancellationToken = default);
    }
}
