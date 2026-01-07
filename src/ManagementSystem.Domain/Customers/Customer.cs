using JetBrains.Annotations;
using ManagementSystem.Addresses;
using ManagementSystem.Invoices;
using ManagementSystem.Orders;
using ManagementSystem.Payments;
using ManagementSystem.Quotations;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace ManagementSystem.Customers
{
    public class Customer : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public virtual Guid? TenantId { get; set; }

        [NotNull]
        public virtual string CustomerNumber { get; set; }

        [CanBeNull]
        public virtual string CompanyName { get; set; }

        [CanBeNull]
        public virtual string FirstName { get; set; }

        [CanBeNull]
        public virtual string LastName { get; set; }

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

        public virtual decimal CreditLimit { get; set; }

        [CanBeNull]
        public virtual string PaymentTerms { get; set; }

        [NotNull]
        public virtual string CustomerType { get; set; } // Individual, Business

        public virtual bool IsActive { get; set; }

        [CanBeNull]
        public virtual string Notes { get; set; }

        // Navigation Properties
        public virtual ICollection<Address> Addresses { get; private set; }
        public virtual ICollection<Invoice> Invoices { get; private set; }
        public virtual ICollection<Quotation> Quotations { get; private set; }
        public virtual ICollection<Order> Orders { get; private set; }
        public virtual ICollection<Payment> Payments { get; private set; }

        protected Customer()
        {
        }

        public Customer(
            Guid id,
            [NotNull] string customerNumber,
            [NotNull] string email,
            [NotNull] string customerType,
            [CanBeNull] string companyName = null,
            [CanBeNull] string firstName = null,
            [CanBeNull] string lastName = null,
            [CanBeNull] string phone = null,
            [CanBeNull] string mobile = null,
            [CanBeNull] string taxIdentification = null,
            [CanBeNull] string website = null,
            decimal creditLimit = 0,
            [CanBeNull] string paymentTerms = null,
            bool isActive = true,
            [CanBeNull] string notes = null)
        {
            Id = id;
            CustomerNumber = Check.NotNullOrWhiteSpace(customerNumber, nameof(customerNumber));
            Email = Check.NotNullOrWhiteSpace(email, nameof(email));
            CustomerType = Check.NotNullOrWhiteSpace(customerType, nameof(customerType));
            CompanyName = companyName;
            FirstName = firstName;
            LastName = lastName;
            Phone = phone;
            Mobile = mobile;
            TaxIdentification = taxIdentification;
            Website = website;
            CreditLimit = creditLimit;
            PaymentTerms = paymentTerms;
            IsActive = isActive;
            Notes = notes;

            Addresses = new Collection<Address>();
            Invoices = new Collection<Invoice>();
            Quotations = new Collection<Quotation>();
            Orders = new Collection<Order>();
            Payments = new Collection<Payment>();
        }
    }
}