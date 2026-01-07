using JetBrains.Annotations;
using ManagementSystem.Customers;
using ManagementSystem.Invoices;
using ManagementSystem.Orders;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace ManagementSystem.Quotations
{
    public class Quotation : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public virtual Guid? TenantId { get; set; }

        public virtual Guid CustomerId { get; set; }

        [NotNull]
        public virtual string QuotationNumber { get; set; }

        public virtual DateTime QuotationDate { get; set; }

        public virtual DateTime ExpiryDate { get; set; }

        [NotNull]
        public virtual string Status { get; set; } // Draft, Sent, Accepted, Declined, Expired, Converted

        public virtual decimal SubTotal { get; set; }

        public virtual decimal TaxAmount { get; set; }

        public virtual decimal DiscountAmount { get; set; }

        public virtual decimal ShippingAmount { get; set; }

        public virtual decimal TotalAmount { get; set; }

        [CanBeNull]
        public virtual string Notes { get; set; }

        [CanBeNull]
        public virtual string Terms { get; set; }

        [CanBeNull]
        public virtual string InternalNotes { get; set; }

        [NotNull]
        public virtual string Currency { get; set; }

        // Navigation Properties
        public virtual Customer Customer { get; set; }
        public virtual ICollection<QuotationLine> QuotationLines { get; private set; }
        public virtual ICollection<Order> Orders { get; private set; }
        public virtual ICollection<Invoice> Invoices { get; private set; }

        protected Quotation()
        {
        }

        public Quotation(
            Guid id,
            Guid customerId,
            [NotNull] string quotationNumber,
            DateTime quotationDate,
            DateTime expiryDate,
            [NotNull] string status,
            [NotNull] string currency = "USD",
            [CanBeNull] string notes = null,
            [CanBeNull] string terms = null,
            [CanBeNull] string internalNotes = null)
        {
            Id = id;
            CustomerId = customerId;
            QuotationNumber = Check.NotNullOrWhiteSpace(quotationNumber, nameof(quotationNumber));
            QuotationDate = quotationDate;
            ExpiryDate = expiryDate;
            Status = Check.NotNullOrWhiteSpace(status, nameof(status));
            Currency = Check.NotNullOrWhiteSpace(currency, nameof(currency));
            Notes = notes;
            Terms = terms;
            InternalNotes = internalNotes;

            SubTotal = 0;
            TaxAmount = 0;
            DiscountAmount = 0;
            ShippingAmount = 0;
            TotalAmount = 0;

            QuotationLines = new Collection<QuotationLine>();
            Orders = new Collection<Order>();
            Invoices = new Collection<Invoice>();
        }

        public void CalculateTotals()
        {
            SubTotal = 0;
            TaxAmount = 0;
            DiscountAmount = 0;

            foreach (var line in QuotationLines)
            {
                SubTotal += (line.Quantity * line.UnitPrice);
                TaxAmount += line.TaxAmount;
                DiscountAmount += line.DiscountAmount;
            }

            TotalAmount = SubTotal + TaxAmount - DiscountAmount + ShippingAmount;
        }
    }
}