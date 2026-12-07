using Microsoft.EntityFrameworkCore;
using MyLeads.Tenant.Application.Interfaces;
using MyLeads.Tenant.Domain.Entities;
using MyLeads.Tenant.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Tenant.Infrastructure.Repositories
{
    public class CompanyRepostory(AppDbContext context) : ICompanyRespository
    {
        public async Task<Company?> GetByIdempotencyKeyAsync(
            string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            return await context.Companies
                .FirstOrDefaultAsync(
                    x => x.IdempotencyKey == idempotencyKey,
                    cancellationToken);
        }

        public async Task AddAsync(Company company, CancellationToken cancellationToken = default)
        {
            await context.Companies.AddAsync(
               company,
               cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task<Company?> GetByIdAsync(
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            return await context.Companies
                .FirstOrDefaultAsync(
                    x => x.Id == companyId,
                    cancellationToken);
        }
    }
}
