using JetBrains.Annotations;
using ManagementSystem.Customers;
using ManagementSystem.Orders;
using ManagementSystem.Payments;
using ManagementSystem.Quotations;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace ManagementSystem.Invoices
{
    public class Invoice : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public virtual Guid? TenantId { get; set; }

        public virtual Guid CustomerId { get; set; }

        public virtual Guid? QuotationId { get; set; }

        public virtual Guid? OrderId { get; set; }

        [NotNull]
        public virtual string InvoiceNumber { get; set; }

        public virtual DateTime InvoiceDate { get; set; }

        public virtual DateTime DueDate { get; set; }

        [NotNull]
        public virtual string Status { get; set; } // Draft, Sent, Paid, Overdue, Cancelled, PartiallyPaid

        public virtual decimal SubTotal { get; set; }

        public virtual decimal TaxAmount { get; set; }

        public virtual decimal DiscountAmount { get; set; }

        public virtual decimal ShippingAmount { get; set; }

        public virtual decimal TotalAmount { get; set; }

        public virtual decimal PaidAmount { get; set; }

        public virtual decimal BalanceDue { get; set; }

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
        public virtual Quotation Quotation { get; set; }
        public virtual Order Order { get; set; }
        public virtual ICollection<InvoiceLine> InvoiceLines { get; private set; }
        public virtual ICollection<Payment> Payments { get; private set; }

        protected Invoice()
        {
        }

        public Invoice(
            Guid id,
            Guid customerId,
            [NotNull] string invoiceNumber,
            DateTime invoiceDate,
            DateTime dueDate,
            [NotNull] string status,
            [NotNull] string currency = "USD",
            Guid? quotationId = null,
            Guid? orderId = null,
            [CanBeNull] string notes = null,
            [CanBeNull] string terms = null,
            [CanBeNull] string internalNotes = null)
        {
            Id = id;
            CustomerId = customerId;
            InvoiceNumber = Check.NotNullOrWhiteSpace(invoiceNumber, nameof(invoiceNumber));
            InvoiceDate = invoiceDate;
            DueDate = dueDate;
            Status = Check.NotNullOrWhiteSpace(status, nameof(status));
            Currency = Check.NotNullOrWhiteSpace(currency, nameof(currency));
            QuotationId = quotationId;
            OrderId = orderId;
            Notes = notes;
            Terms = terms;
            InternalNotes = internalNotes;

            SubTotal = 0;
            TaxAmount = 0;
            DiscountAmount = 0;
            ShippingAmount = 0;
            TotalAmount = 0;
            PaidAmount = 0;
            BalanceDue = 0;

            InvoiceLines = new Collection<InvoiceLine>();
            Payments = new Collection<Payment>();
        }

        public void CalculateTotals()
        {
            SubTotal = 0;
            TaxAmount = 0;
            DiscountAmount = 0;

            foreach (var line in InvoiceLines)
            {
                SubTotal += (line.Quantity * line.UnitPrice);
                TaxAmount += line.TaxAmount;
                DiscountAmount += line.DiscountAmount;
            }

            TotalAmount = SubTotal + TaxAmount - DiscountAmount + ShippingAmount;
            BalanceDue = TotalAmount - PaidAmount;
        }
    }
}