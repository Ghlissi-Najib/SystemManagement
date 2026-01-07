using JetBrains.Annotations;
using ManagementSystem.Invoices;
using ManagementSystem.Orders;
using ManagementSystem.Quotations;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace ManagementSystem.Discounts
{
    public class Discount : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public virtual Guid? TenantId { get; set; }

        [NotNull]
        public virtual string Name { get; set; }

        [NotNull]
        public virtual string DiscountCode { get; set; }

        [NotNull]
        public virtual string DiscountType { get; set; } // Percentage, FixedAmount

        public virtual decimal DiscountValue { get; set; }

        public virtual DateTime? StartDate { get; set; }

        public virtual DateTime? EndDate { get; set; }

        public virtual bool IsActive { get; set; }

        public virtual int? MaxUsageCount { get; set; }

        public virtual int UsageCount { get; set; }

        public virtual decimal? MinimumOrderAmount { get; set; }

        [CanBeNull]
        public virtual string Description { get; set; }

        // Navigation Properties
        public virtual ICollection<InvoiceLine> InvoiceLines { get; private set; }
        public virtual ICollection<QuotationLine> QuotationLines { get; private set; }
        public virtual ICollection<OrderLine> OrderLines { get; private set; }

        protected Discount()
        {
        }

        public Discount(
            Guid id,
            [NotNull] string name,
            [NotNull] string discountCode,
            [NotNull] string discountType,
            decimal discountValue,
            bool isActive = true,
            DateTime? startDate = null,
            DateTime? endDate = null,
            int? maxUsageCount = null,
            decimal? minimumOrderAmount = null,
            [CanBeNull] string description = null)
        {
            Id = id;
            Name = Check.NotNullOrWhiteSpace(name, nameof(name));
            DiscountCode = Check.NotNullOrWhiteSpace(discountCode, nameof(discountCode));
            DiscountType = Check.NotNullOrWhiteSpace(discountType, nameof(discountType));
            DiscountValue = discountValue;
            IsActive = isActive;
            StartDate = startDate;
            EndDate = endDate;
            MaxUsageCount = maxUsageCount;
            MinimumOrderAmount = minimumOrderAmount;
            Description = description;
            UsageCount = 0;

            InvoiceLines = new Collection<InvoiceLine>();
            QuotationLines = new Collection<QuotationLine>();
            OrderLines = new Collection<OrderLine>();
        }

        public bool IsValid(decimal orderAmount, DateTime checkDate)
        {
            if (!IsActive)
                return false;

            if (StartDate.HasValue && checkDate < StartDate.Value)
                return false;

            if (EndDate.HasValue && checkDate > EndDate.Value)
                return false;

            if (MinimumOrderAmount.HasValue && orderAmount < MinimumOrderAmount.Value)
                return false;

            if (MaxUsageCount.HasValue && UsageCount >= MaxUsageCount.Value)
                return false;

            return true;
        }

        public decimal CalculateDiscountAmount(decimal amount)
        {
            if (DiscountType == "Percentage")
            {
                return amount * (DiscountValue / 100);
            }
            else if (DiscountType == "FixedAmount")
            {
                return Math.Min(DiscountValue, amount);
            }

            return 0;
        }

        public void IncrementUsageCount()
        {
            UsageCount++;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}