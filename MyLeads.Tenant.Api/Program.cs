using Microsoft.EntityFrameworkCore;
using MyLeads.Tenant.Application.Features.Companies.Commands;
using MyLeads.Tenant.Application.Features.Companies.Queries;
using MyLeads.Tenant.Application.Interfaces;
using MyLeads.Tenant.Infrastructure.Persistence;
using MyLeads.Tenant.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

var serviceName = builder.Configuration.GetSection("Service:Name").Value;

builder.Services.AddDbContext<AppDbContext>(option => 
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICompanyRespository, CompanyRepostory>();
builder.Services.AddScoped<CreateCompany>();
builder.Services.AddScoped<GetCompanyById>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();


app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        Service = serviceName,
        Status = "Healthy"
    });
});

app.Run();

