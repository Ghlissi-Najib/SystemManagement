using JetBrains.Annotations;
using ManagementSystem.Customers;
using ManagementSystem.Invoices;
using ManagementSystem.Quotations;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace ManagementSystem.Orders
{
    public class Order : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public virtual Guid? TenantId { get; set; }

        public virtual Guid CustomerId { get; set; }

        public virtual Guid? QuotationId { get; set; }

        [NotNull]
        public virtual string OrderNumber { get; set; }

        public virtual DateTime OrderDate { get; set; }

        public virtual DateTime? DeliveryDate { get; set; }

        public virtual DateTime? ShippedDate { get; set; }

        [NotNull]
        public virtual string Status { get; set; } // Pending, Processing, Shipped, Delivered, Cancelled, Completed

        public virtual decimal SubTotal { get; set; }

        public virtual decimal TaxAmount { get; set; }

        public virtual decimal DiscountAmount { get; set; }

        public virtual decimal ShippingAmount { get; set; }

        public virtual decimal TotalAmount { get; set; }

        [CanBeNull]
        public virtual string ShippingAddress { get; set; }

        [CanBeNull]
        public virtual string ShippingMethod { get; set; }

        [CanBeNull]
        public virtual string TrackingNumber { get; set; }

        [CanBeNull]
        public virtual string Notes { get; set; }

        [CanBeNull]
        public virtual string InternalNotes { get; set; }

        [NotNull]
        public virtual string Currency { get; set; }

        // Navigation Properties
        public virtual Customer Customer { get; set; }
        public virtual Quotation Quotation { get; set; }
        public virtual ICollection<OrderLine> OrderLines { get; private set; }
        public virtual ICollection<Invoice> Invoices { get; private set; }

        protected Order()
        {
        }

        public Order(
            Guid id,
            Guid customerId,
            [NotNull] string orderNumber,
            DateTime orderDate,
            [NotNull] string status,
            [NotNull] string currency = "USD",
            Guid? quotationId = null,
            DateTime? deliveryDate = null,
            DateTime? shippedDate = null,
            [CanBeNull] string shippingAddress = null,
            [CanBeNull] string shippingMethod = null,
            [CanBeNull] string trackingNumber = null,
            [CanBeNull] string notes = null,
            [CanBeNull] string internalNotes = null)
        {
            Id = id;
            CustomerId = customerId;
            OrderNumber = Check.NotNullOrWhiteSpace(orderNumber, nameof(orderNumber));
            OrderDate = orderDate;
            Status = Check.NotNullOrWhiteSpace(status, nameof(status));
            Currency = Check.NotNullOrWhiteSpace(currency, nameof(currency));
            QuotationId = quotationId;
            DeliveryDate = deliveryDate;
            ShippedDate = shippedDate;
            ShippingAddress = shippingAddress;
            ShippingMethod = shippingMethod;
            TrackingNumber = trackingNumber;
            Notes = notes;
            InternalNotes = internalNotes;

            SubTotal = 0;
            TaxAmount = 0;
            DiscountAmount = 0;
            ShippingAmount = 0;
            TotalAmount = 0;

            OrderLines = new Collection<OrderLine>();
            Invoices = new Collection<Invoice>();
        }

        public void CalculateTotals()
        {
            SubTotal = 0;
            TaxAmount = 0;
            DiscountAmount = 0;

            foreach (var line in OrderLines)
            {
                SubTotal += (line.Quantity * line.UnitPrice);
                TaxAmount += line.TaxAmount;
                DiscountAmount += line.DiscountAmount;
            }

            TotalAmount = SubTotal + TaxAmount - DiscountAmount + ShippingAmount;
        }

        public void UpdateStatus(string newStatus)
        {
            Status = Check.NotNullOrWhiteSpace(newStatus, nameof(newStatus));
        }

        public void SetShippingInfo(string shippingMethod, string trackingNumber, DateTime shippedDate)
        {
            ShippingMethod = shippingMethod;
            TrackingNumber = trackingNumber;
            ShippedDate = shippedDate;
            UpdateStatus("Shipped");
        }
    }
}