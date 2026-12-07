using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Tenant.Application.Dtos;
using MyLeads.Tenant.Application.Features.Companies.Commands;
using MyLeads.Tenant.Application.Features.Companies.Queries;

namespace MyLeads.Tenant.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController(
        CreateCompany createCompany,
        GetCompanyById getCompanyById) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(
            CreateCompanyRequest request,
            CancellationToken cancellationToken)
        {
            var result = await createCompany.ExecuteAsync(
                request, cancellationToken);

            //local failure simulation.remove after testing
            //HttpContext.Abort();

            return StatusCode(
                StatusCodes.Status201Created,
                result);
        }

        [HttpGet("{companyId:guid}")]
        public async Task<IActionResult> GetById(
            Guid companyId,
            CancellationToken cancellationToken)
        {
            var company = await getCompanyById.ExecuteAsync(
                companyId,
                cancellationToken);

            if (company == null)
            {
                return NotFound();
            }

            return Ok(new CreateCompanyResponse
            {
                CompanyId = company.Id,
                Name = company.Name,
                Currency = company.Currency
            });
        }
    }
}
