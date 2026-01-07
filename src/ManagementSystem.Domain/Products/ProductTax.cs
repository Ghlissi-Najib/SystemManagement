using ManagementSystem.Taxes;
using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace ManagementSystem.Products
{
    public class ProductTax : CreationAuditedEntity<Guid>
    {
        public virtual Guid ProductId { get; set; }

        public virtual Guid TaxId { get; set; }

        // Navigation Properties
        public virtual Product Product { get; set; }
        public virtual Tax Tax { get; set; }

        protected ProductTax()
        {
        }

        public ProductTax(Guid id, Guid productId, Guid taxId)
        {
            Id = id;
            ProductId = productId;
            TaxId = taxId;
        }
    }
}