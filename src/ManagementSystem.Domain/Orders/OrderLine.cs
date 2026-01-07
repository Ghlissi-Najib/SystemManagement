using JetBrains.Annotations;
using ManagementSystem.Discounts;
using ManagementSystem.Products;
using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace ManagementSystem.Orders
{
    public class OrderLine : CreationAuditedEntity<Guid>
    {
        public virtual Guid OrderId { get; set; }

        public virtual Guid? ProductId { get; set; }

        public virtual Guid? DiscountId { get; set; }

        [NotNull]
        public virtual string Description { get; set; }

        public virtual decimal Quantity { get; set; }

        public virtual decimal UnitPrice { get; set; }

        public virtual decimal TaxRate { get; set; }

        public virtual decimal TaxAmount { get; set; }

        public virtual decimal DiscountAmount { get; set; }

        public virtual decimal LineTotal { get; set; }

        public virtual int SortOrder { get; set; }

        // Navigation Properties
        public virtual Order Order { get; set; }
        public virtual Product Product { get; set; }
        public virtual Discount Discount { get; set; }

        protected OrderLine()
        {
        }

        public OrderLine(
            Guid id,
            Guid orderId,
            [NotNull] string description,
            decimal quantity,
            decimal unitPrice,
            int sortOrder = 0,
            Guid? productId = null,
            Guid? discountId = null,
            decimal taxRate = 0,
            decimal discountAmount = 0)
        {
            Id = id;
            OrderId = orderId;
            Description = Check.NotNullOrWhiteSpace(description, nameof(description));
            Quantity = quantity;
            UnitPrice = unitPrice;
            ProductId = productId;
            DiscountId = discountId;
            TaxRate = taxRate;
            DiscountAmount = discountAmount;
            SortOrder = sortOrder;

            CalculateLineTotal();
        }

        public void CalculateLineTotal()
        {
            var subtotal = Quantity * UnitPrice;
            TaxAmount = subtotal * (TaxRate / 100);
            LineTotal = subtotal + TaxAmount - DiscountAmount;
        }

        public void UpdateQuantity(decimal newQuantity)
        {
            Quantity = newQuantity;
            CalculateLineTotal();
        }

        public void UpdatePrice(decimal newUnitPrice)
        {
            UnitPrice = newUnitPrice;
            CalculateLineTotal();
        }
    }
}
