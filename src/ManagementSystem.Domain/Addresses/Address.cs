using JetBrains.Annotations;
using ManagementSystem.Customers;
using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace ManagementSystem.Addresses
{
    public class Address : FullAuditedAggregateRoot<Guid>
    {
        public virtual Guid CustomerId { get; set; }

        [NotNull]
        public virtual string AddressType { get; set; } 

        [NotNull]
        public virtual string Street { get; set; }

        [CanBeNull]
        public virtual string Street2 { get; set; }

        [NotNull]
        public virtual string City { get; set; }

        [CanBeNull]
        public virtual string State { get; set; }

        [NotNull]
        public virtual string PostalCode { get; set; }

        [NotNull]
        public virtual string Country { get; set; }

        public virtual bool IsDefault { get; set; }

        // Navigation Properties
        public virtual Customer Customer { get; set; }

        protected Address()
        {
        }

        public Address(
            Guid id,
            Guid customerId,
            [NotNull] string addressType,
            [NotNull] string street,
            [NotNull] string city,
            [NotNull] string postalCode,
            [NotNull] string country,
            [CanBeNull] string street2 = null,
            [CanBeNull] string state = null,
            bool isDefault = false)
        {
            Id = id;
            CustomerId = customerId;
            AddressType = Check.NotNullOrWhiteSpace(addressType, nameof(addressType));
            Street = Check.NotNullOrWhiteSpace(street, nameof(street));
            City = Check.NotNullOrWhiteSpace(city, nameof(city));
            PostalCode = Check.NotNullOrWhiteSpace(postalCode, nameof(postalCode));
            Country = Check.NotNullOrWhiteSpace(country, nameof(country));
            Street2 = street2;
            State = state;
            IsDefault = isDefault;
        }
    }
}