using JetBrains.Annotations;
using ManagementSystem.Products;
using ManagementSystem.PurchaseOrders;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace ManagementSystem.Vendors
{
    public class Vendor : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public virtual Guid? TenantId { get; set; }

        [NotNull]
        public virtual string VendorNumber { get; set; }

        [NotNull]
        public virtual string CompanyName { get; set; }

        [CanBeNull]
        public virtual string ContactName { get; set; }

        [NotNull]
        public virtual string Email { get; set; }

        [CanBeNull]
        public virtual string Phone { get; set; }

        [CanBeNull]
        public virtual string Mobile { get; set; }

        [CanBeNull]
        public virtual string TaxIdentification { get; set; }

        [CanBeNull]
        public virtual string Website { get; set; }

        [CanBeNull]
        public virtual string PaymentTerms { get; set; }

        public virtual bool IsActive { get; set; }

        [CanBeNull]
        public virtual string Notes { get; set; }

        [CanBeNull]
        public virtual string Address { get; set; }

        [CanBeNull]
        public virtual string City { get; set; }

        [CanBeNull]
        public virtual string Country { get; set; }

        // Navigation Properties
        public virtual ICollection<Product> Products { get; private set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrders { get; private set; }

        protected Vendor()
        {
        }

        public Vendor(
            Guid id,
            [NotNull] string vendorNumber,
            [NotNull] string companyName,
            [NotNull] string email,
            [CanBeNull] string contactName = null,
            [CanBeNull] string phone = null,
            [CanBeNull] string mobile = null,
            [CanBeNull] string taxIdentification = null,
            [CanBeNull] string website = null,
            [CanBeNull] string paymentTerms = null,
            bool isActive = true,
            [CanBeNull] string notes = null,
            [CanBeNull] string address = null,
            [CanBeNull] string city = null,
            [CanBeNull] string country = null)
        {
            Id = id;
            VendorNumber = Check.NotNullOrWhiteSpace(vendorNumber, nameof(vendorNumber));
            CompanyName = Check.NotNullOrWhiteSpace(companyName, nameof(companyName));
            Email = Check.NotNullOrWhiteSpace(email, nameof(email));
            ContactName = contactName;
            Phone = phone;
            Mobile = mobile;
            TaxIdentification = taxIdentification;
            Website = website;
            PaymentTerms = paymentTerms;
            IsActive = isActive;
            Notes = notes;
            Address = address;
            City = city;
            Country = country;

            Products = new Collection<Product>();
            PurchaseOrders = new Collection<PurchaseOrder>();
        }
    }
}