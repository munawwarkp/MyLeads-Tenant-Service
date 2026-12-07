using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Tenant.Domain.Entities
{
    public class Company
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }

        public string Currency { get; set; } = "INR";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAtUtc { get; set; }

        public string IdempotencyKey { get; set; } = string.Empty;
    }
}
