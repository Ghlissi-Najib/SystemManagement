using JetBrains.Annotations;
using ManagementSystem.Products;
using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace ManagementSystem.PurchaseOrders
{
    public class PurchaseOrderLine : CreationAuditedEntity<Guid>
    {
        public virtual Guid PurchaseOrderId { get; set; }

        public virtual Guid ProductId { get; set; }

        [NotNull]
        public virtual string Description { get; set; }

        public virtual decimal Quantity { get; set; }

        public virtual decimal ReceivedQuantity { get; set; }

        public virtual decimal UnitPrice { get; set; }

        public virtual decimal TaxRate { get; set; }

        public virtual decimal TaxAmount { get; set; }

        public virtual decimal LineTotal { get; set; }

        public virtual int SortOrder { get; set; }

        [CanBeNull]
        public virtual string Notes { get; set; }

        // Navigation Properties
        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual Product Product { get; set; }

        protected PurchaseOrderLine()
        {
        }

        public PurchaseOrderLine(
            Guid id,
            Guid purchaseOrderId,
            Guid productId,
            [NotNull] string description,
            decimal quantity,
            decimal unitPrice,
            int sortOrder = 0,
            decimal taxRate = 0,
            [CanBeNull] string notes = null)
        {
            Id = id;
            PurchaseOrderId = purchaseOrderId;
            ProductId = productId;
            Description = Check.NotNullOrWhiteSpace(description, nameof(description));
            Quantity = quantity;
            UnitPrice = unitPrice;
            TaxRate = taxRate;
            SortOrder = sortOrder;
            Notes = notes;
            ReceivedQuantity = 0;

            CalculateLineTotal();
        }

        public void CalculateLineTotal()
        {
            var subtotal = Quantity * UnitPrice;
            TaxAmount = subtotal * (TaxRate / 100);
            LineTotal = subtotal + TaxAmount;
        }

        public void ReceiveQuantity(decimal quantityReceived)
        {
            if (ReceivedQuantity + quantityReceived > Quantity)
            {
                throw new InvalidOperationException("Received quantity cannot exceed ordered quantity.");
            }

            ReceivedQuantity += quantityReceived;
        }

        public bool IsFullyReceived()
        {
            return ReceivedQuantity >= Quantity;
        }

        public decimal GetRemainingQuantity()
        {
            return Quantity - ReceivedQuantity;
        }
    }
}