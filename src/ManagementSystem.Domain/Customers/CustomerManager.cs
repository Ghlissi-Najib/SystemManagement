using System;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Volo.Abp;
using Volo.Abp.Domain.Services;

namespace ManagementSystem.Customers
{
    public class CustomerManager : DomainService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerManager(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<Customer> CreateAsync(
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
            Check.NotNullOrWhiteSpace(customerNumber, nameof(customerNumber));
            Check.NotNullOrWhiteSpace(email, nameof(email));
            Check.NotNullOrWhiteSpace(customerType, nameof(customerType));

            // Check if customer number already exists
            var existingCustomer = await _customerRepository.FindByCustomerNumberAsync(customerNumber);
            if (existingCustomer != null)
            {
                throw new BusinessException(ManagementSystemDomainErrorCodes.CustomerNumberAlreadyExists)
                    .WithData("CustomerNumber", customerNumber);
            }

            // Check if email already exists
            var existingEmail = await _customerRepository.FindByEmailAsync(email);
            if (existingEmail != null)
            {
                throw new BusinessException(ManagementSystemDomainErrorCodes.CustomerEmailAlreadyExists)
                    .WithData("Email", email);
            }

            return new Customer(
                GuidGenerator.Create(),
                customerNumber,
                email,
                customerType,
                companyName,
                firstName,
                lastName,
                phone,
                mobile,
                taxIdentification,
                website,
                creditLimit,
                paymentTerms,
                isActive,
                notes
            );
        }

        public async Task ChangeCustomerNumberAsync(
            [NotNull] Customer customer,
            [NotNull] string newCustomerNumber)
        {
            Check.NotNull(customer, nameof(customer));
            Check.NotNullOrWhiteSpace(newCustomerNumber, nameof(newCustomerNumber));

            var existingCustomer = await _customerRepository.FindByCustomerNumberAsync(newCustomerNumber);
            if (existingCustomer != null && existingCustomer.Id != customer.Id)
            {
                throw new BusinessException(ManagementSystemDomainErrorCodes.CustomerNumberAlreadyExists)
                    .WithData("CustomerNumber", newCustomerNumber);
            }

            customer.CustomerNumber = newCustomerNumber;
        }

        public async Task ChangeEmailAsync(
            [NotNull] Customer customer,
            [NotNull] string newEmail)
        {
            Check.NotNull(customer, nameof(customer));
            Check.NotNullOrWhiteSpace(newEmail, nameof(newEmail));

            var existingCustomer = await _customerRepository.FindByEmailAsync(newEmail);
            if (existingCustomer != null && existingCustomer.Id != customer.Id)
            {
                throw new BusinessException(ManagementSystemDomainErrorCodes.CustomerEmailAlreadyExists)
                    .WithData("Email", newEmail);
            }

            customer.Email = newEmail;
        }
    }
}