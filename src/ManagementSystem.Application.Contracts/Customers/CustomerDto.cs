using System;
using Volo.Abp.Application.Dtos;

namespace ManagementSystem.Customers
{
    public class CustomerDto : FullAuditedEntityDto<Guid>
    {
        public Guid? TenantId { get; set; }
        public string CustomerNumber { get; set; }
        public string CompanyName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string TaxIdentification { get; set; }
        public string Website { get; set; }
        public decimal CreditLimit { get; set; }
        public string PaymentTerms { get; set; }
        public string CustomerType { get; set; }
        public bool IsActive { get; set; }
        public string Notes { get; set; }
    }
}