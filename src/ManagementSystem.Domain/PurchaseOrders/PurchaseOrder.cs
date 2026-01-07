using JetBrains.Annotations;
using ManagementSystem.Vendors;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace ManagementSystem.PurchaseOrders
{
    public class PurchaseOrder : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public virtual Guid? TenantId { get; set; }

        public virtual Guid VendorId { get; set; }

        [NotNull]
        public virtual string PurchaseOrderNumber { get; set; }

        public virtual DateTime OrderDate { get; set; }

        public virtual DateTime? DeliveryDate { get; set; }

        public virtual DateTime? ReceivedDate { get; set; }

        [NotNull]
        public virtual string Status { get; set; } // Draft, Sent, PartiallyReceived, Received, Cancelled

        public virtual decimal SubTotal { get; set; }

        public virtual decimal TaxAmount { get; set; }

        public virtual decimal ShippingAmount { get; set; }

        public virtual decimal TotalAmount { get; set; }

        [CanBeNull]
        public virtual string Notes { get; set; }

        [CanBeNull]
        public virtual string InternalNotes { get; set; }

        [NotNull]
        public virtual string Currency { get; set; }

        [CanBeNull]
        public virtual string ShippingAddress { get; set; }

        // Navigation Properties
        public virtual Vendor Vendor { get; set; }
        public virtual ICollection<PurchaseOrderLine> PurchaseOrderLines { get; private set; }

        protected PurchaseOrder()
        {
        }

        public PurchaseOrder(
            Guid id,
            Guid vendorId,
            [NotNull] string purchaseOrderNumber,
            DateTime orderDate,
            [NotNull] string status,
            [NotNull] string currency = "USD",
            DateTime? deliveryDate = null,
            [CanBeNull] string notes = null,
            [CanBeNull] string internalNotes = null,
            [CanBeNull] string shippingAddress = null)
        {
            Id = id;
            VendorId = vendorId;
            PurchaseOrderNumber = Check.NotNullOrWhiteSpace(purchaseOrderNumber, nameof(purchaseOrderNumber));
            OrderDate = orderDate;
            Status = Check.NotNullOrWhiteSpace(status, nameof(status));
            Currency = Check.NotNullOrWhiteSpace(currency, nameof(currency));
            DeliveryDate = deliveryDate;
            Notes = notes;
            InternalNotes = internalNotes;
            ShippingAddress = shippingAddress;

            SubTotal = 0;
            TaxAmount = 0;
            ShippingAmount = 0;
            TotalAmount = 0;

            PurchaseOrderLines = new Collection<PurchaseOrderLine>();
        }

        public void CalculateTotals()
        {
            SubTotal = 0;
            TaxAmount = 0;

            foreach (var line in PurchaseOrderLines)
            {
                SubTotal += (line.Quantity * line.UnitPrice);
                TaxAmount += line.TaxAmount;
            }

            TotalAmount = SubTotal + TaxAmount + ShippingAmount;
        }

        public void MarkAsReceived(DateTime receivedDate)
        {
            ReceivedDate = receivedDate;
            Status = "Received";
        }

        public void UpdateStatus(string newStatus)
        {
            Status = Check.NotNullOrWhiteSpace(newStatus, nameof(newStatus));
        }

        public void Cancel(string reason)
        {
            Status = "Cancelled";
            InternalNotes = $"Cancelled: {reason}";
        }
    }
}