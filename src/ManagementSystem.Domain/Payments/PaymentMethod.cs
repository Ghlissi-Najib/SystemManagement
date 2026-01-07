using JetBrains.Annotations;
using ManagementSystem.Payments;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace ManagementSystem.PaymentMethods
{
    public class PaymentMethod : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public virtual Guid? TenantId { get; set; }

        [NotNull]
        public virtual string Name { get; set; }

        [NotNull]
        public virtual string MethodType { get; set; } // Cash, BankTransfer, CreditCard, PayPal, Stripe, Check

        public virtual bool IsActive { get; set; }

        [CanBeNull]
        public virtual string Description { get; set; }

        [CanBeNull]
        public virtual string AccountDetails { get; set; }

        public virtual int DisplayOrder { get; set; }

        [CanBeNull]
        public virtual string Icon { get; set; }

        public virtual bool RequiresReference { get; set; }

        // Navigation Properties
        public virtual ICollection<Payment> Payments { get; private set; }

        protected PaymentMethod()
        {
        }

        public PaymentMethod(
            Guid id,
            [NotNull] string name,
            [NotNull] string methodType,
            bool isActive = true,
            [CanBeNull] string description = null,
            [CanBeNull] string accountDetails = null,
            int displayOrder = 0,
            [CanBeNull] string icon = null,
            bool requiresReference = false)
        {
            Id = id;
            Name = Check.NotNullOrWhiteSpace(name, nameof(name));
            MethodType = Check.NotNullOrWhiteSpace(methodType, nameof(methodType));
            IsActive = isActive;
            Description = description;
            AccountDetails = accountDetails;
            DisplayOrder = displayOrder;
            Icon = icon;
            RequiresReference = requiresReference;

            Payments = new Collection<Payment>();
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void UpdateAccountDetails(string newAccountDetails)
        {
            AccountDetails = newAccountDetails;
        }
    }
}