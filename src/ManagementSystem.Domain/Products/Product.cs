using JetBrains.Annotations;
using ManagementSystem.Categories;
using ManagementSystem.Invoices;
using ManagementSystem.Orders;
using ManagementSystem.Quotations;
using ManagementSystem.Vendors;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace ManagementSystem.Products
{
    public class Product : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public virtual Guid? TenantId { get; set; }

        public virtual Guid? CategoryId { get; set; }

        public virtual Guid? VendorId { get; set; }

        [NotNull]
        public virtual string SKU { get; set; }

        [NotNull]
        public virtual string Name { get; set; }

        [CanBeNull]
        public virtual string Description { get; set; }

        public virtual decimal UnitPrice { get; set; }

        public virtual decimal CostPrice { get; set; }

        [NotNull]
        public virtual string Unit { get; set; } // pcs, kg, liter, etc.

        public virtual int StockQuantity { get; set; }

        public virtual int ReorderLevel { get; set; }

        public virtual bool IsActive { get; set; }

        public virtual bool IsTaxable { get; set; }

        [NotNull]
        public virtual string ProductType { get; set; } // Physical, Service, Digital

        [CanBeNull]
        public virtual string ImageUrl { get; set; }

        [CanBeNull]
        public virtual string Barcode { get; set; }

        // Navigation Properties
        public virtual Category Category { get; set; }
        public virtual Vendor Vendor { get; set; }
        public virtual ICollection<ProductTax> ProductTaxes { get; private set; }
        public virtual ICollection<InvoiceLine> InvoiceLines { get; private set; }
        public virtual ICollection<QuotationLine> QuotationLines { get; private set; }
        public virtual ICollection<OrderLine> OrderLines { get; private set; }

        protected Product()
        {
        }

        public Product(
            Guid id,
            [NotNull] string sku,
            [NotNull] string name,
            decimal unitPrice,
            [NotNull] string unit,
            [NotNull] string productType,
            Guid? categoryId = null,
            Guid? vendorId = null,
            [CanBeNull] string description = null,
            decimal costPrice = 0,
            int stockQuantity = 0,
            int reorderLevel = 0,
            bool isActive = true,
            bool isTaxable = true,
            [CanBeNull] string imageUrl = null,
            [CanBeNull] string barcode = null)
        {
            Id = id;
            SKU = Check.NotNullOrWhiteSpace(sku, nameof(sku));
            Name = Check.NotNullOrWhiteSpace(name, nameof(name));
            Unit = Check.NotNullOrWhiteSpace(unit, nameof(unit));
            ProductType = Check.NotNullOrWhiteSpace(productType, nameof(productType));
            CategoryId = categoryId;
            VendorId = vendorId;
            Description = description;
            UnitPrice = unitPrice;
            CostPrice = costPrice;
            StockQuantity = stockQuantity;
            ReorderLevel = reorderLevel;
            IsActive = isActive;
            IsTaxable = isTaxable;
            ImageUrl = imageUrl;
            Barcode = barcode;

            ProductTaxes = new Collection<ProductTax>();
            InvoiceLines = new Collection<InvoiceLine>();
            QuotationLines = new Collection<QuotationLine>();
            OrderLines = new Collection<OrderLine>();
        }
    }
}