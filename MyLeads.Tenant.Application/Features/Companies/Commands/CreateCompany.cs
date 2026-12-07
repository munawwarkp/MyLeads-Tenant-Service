using MyLeads.Tenant.Application.Dtos;
using MyLeads.Tenant.Application.Interfaces;
using MyLeads.Tenant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Tenant.Application.Features.Companies.Commands
{
    public class CreateCompany(ICompanyRespository companyRespository)
    {
        public async Task<CreateCompanyResponse> ExecuteAsync(
            CreateCompanyRequest request,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Company name is required.");

            var existingCompany = await companyRespository.GetByIdempotencyKeyAsync(
                request.IdempotencyKey, ct);

            if(existingCompany != null)
            {
                return new CreateCompanyResponse
                {
                    CompanyId = existingCompany.Id,
                    Name = existingCompany.Name,
                    Currency = existingCompany.Currency
                };
            }

            var company = new Company
            {
                Id = Guid.NewGuid(),
                IdempotencyKey = request.IdempotencyKey,
                Name = request.Name.Trim(),
                Email = request.Email?.Trim(),
                PhoneNumber = request.PhoneNumber?.Trim(),
                Address = request.Address?.Trim(),
                Currency = string.IsNullOrWhiteSpace(request.Currency)
                    ? "INR"
                    : request.Currency.Trim().ToUpperInvariant(),
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            await companyRespository.AddAsync(
               company, ct);

            await companyRespository.SaveChangesAsync(ct);

            return new CreateCompanyResponse
            {
                CompanyId = company.Id,
                Name = company.Name,
                Currency = company.Currency
            };
        }
    }
}
