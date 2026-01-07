using JetBrains.Annotations;
using ManagementSystem.Products;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace ManagementSystem.Taxes
{
    public class Tax : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public virtual Guid? TenantId { get; set; }

        [NotNull]
        public virtual string Name { get; set; }

        [NotNull]
        public virtual string TaxCode { get; set; }

        public virtual decimal Rate { get; set; }

        [NotNull]
        public virtual string TaxType { get; set; } // VAT, Sales Tax, GST, etc.

        public virtual bool IsActive { get; set; }

        public virtual DateTime EffectiveDate { get; set; }

        public virtual DateTime? EndDate { get; set; }

        [CanBeNull]
        public virtual string Description { get; set; }

        // Navigation Properties
        public virtual ICollection<ProductTax> ProductTaxes { get; private set; }

        protected Tax()
        {
        }

        public Tax(
            Guid id,
            [NotNull] string name,
            [NotNull] string taxCode,
            decimal rate,
            [NotNull] string taxType,
            DateTime effectiveDate,
            bool isActive = true,
            DateTime? endDate = null,
            [CanBeNull] string description = null)
        {
            Id = id;
            Name = Check.NotNullOrWhiteSpace(name, nameof(name));
            TaxCode = Check.NotNullOrWhiteSpace(taxCode, nameof(taxCode));
            TaxType = Check.NotNullOrWhiteSpace(taxType, nameof(taxType));
            Rate = rate;
            EffectiveDate = effectiveDate;
            IsActive = isActive;
            EndDate = endDate;
            Description = description;

            ProductTaxes = new Collection<ProductTax>();
        }
    }
}