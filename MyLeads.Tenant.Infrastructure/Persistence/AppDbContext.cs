using Microsoft.EntityFrameworkCore;
using MyLeads.Tenant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Tenant.Infrastructure.Persistence
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Company> Companies { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
