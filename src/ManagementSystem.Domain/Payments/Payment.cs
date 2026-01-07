using JetBrains.Annotations;
using ManagementSystem.Customers;
using ManagementSystem.Invoices;
using ManagementSystem.PaymentMethods;
using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace ManagementSystem.Payments
{
    public class Payment : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public virtual Guid? TenantId { get; set; }

        public virtual Guid InvoiceId { get; set; }

        public virtual Guid CustomerId { get; set; }

        public virtual Guid PaymentMethodId { get; set; }

        [NotNull]
        public virtual string PaymentNumber { get; set; }

        public virtual DateTime PaymentDate { get; set; }

        public virtual decimal Amount { get; set; }

        [NotNull]
        public virtual string Status { get; set; } // Pending, Completed, Failed, Refunded

        [CanBeNull]
        public virtual string ReferenceNumber { get; set; }

        [CanBeNull]
        public virtual string TransactionId { get; set; }

        [CanBeNull]
        public virtual string Notes { get; set; }

        [NotNull]
        public virtual string Currency { get; set; }

        // Navigation Properties
        public virtual Invoice Invoice { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual PaymentMethod PaymentMethod { get; set; }

        protected Payment()
        {
        }

        public Payment(
            Guid id,
            Guid invoiceId,
            Guid customerId,
            Guid paymentMethodId,
            [NotNull] string paymentNumber,
            DateTime paymentDate,
            decimal amount,
            [NotNull] string status,
            [NotNull] string currency = "USD",
            [CanBeNull] string referenceNumber = null,
            [CanBeNull] string transactionId = null,
            [CanBeNull] string notes = null)
        {
            Id = id;
            InvoiceId = invoiceId;
            CustomerId = customerId;
            PaymentMethodId = paymentMethodId;
            PaymentNumber = Check.NotNullOrWhiteSpace(paymentNumber, nameof(paymentNumber));
            PaymentDate = paymentDate;
            Amount = amount;
            Status = Check.NotNullOrWhiteSpace(status, nameof(status));
            Currency = Check.NotNullOrWhiteSpace(currency, nameof(currency));
            ReferenceNumber = referenceNumber;
            TransactionId = transactionId;
            Notes = notes;
        }

        public void MarkAsCompleted(string transactionId)
        {
            Status = "Completed";
            TransactionId = transactionId;
        }

        public void MarkAsFailed(string reason)
        {
            Status = "Failed";
            Notes = reason;
        }

        public void MarkAsRefunded(string reason)
        {
            Status = "Refunded";
            Notes = $"Refunded: {reason}";
        }

        public void UpdateStatus(string newStatus)
        {
            Status = Check.NotNullOrWhiteSpace(newStatus, nameof(newStatus));
        }
    }
}