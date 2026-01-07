using ManagementSystem.Permissions;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;

namespace ManagementSystem.Customers
{
    [Authorize(ManagementSystemPermissions.Customers.Default)]
    public class CustomerAppService : CrudAppService<
        Customer,                     // Entity
        CustomerDto,                  // DTO reeesultat
        Guid,                         // TKey
        GetCustomersInput,            // GetList input
        CreateUpdateCustomerDto>,     // Create/Update DTO
    ICustomerAppService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly CustomerManager _customerManager;

        public CustomerAppService(
            ICustomerRepository customerRepository,
            CustomerManager customerManager)
            : base(customerRepository)
        {
            _customerRepository = customerRepository;
            _customerManager = customerManager;

            GetPolicyName = ManagementSystemPermissions.Customers.Default;
            GetListPolicyName = ManagementSystemPermissions.Customers.Default;
            CreatePolicyName = ManagementSystemPermissions.Customers.Create;
            UpdatePolicyName = ManagementSystemPermissions.Customers.Edit;
            DeletePolicyName = ManagementSystemPermissions.Customers.Delete;
        }

        public async Task<PagedResultDto<CustomerDto>> GetListAsync(GetCustomersInput input)
        {
            var totalCount = await _customerRepository.GetCountAsync(
                input.FilterText,
                input.CustomerNumber,
                input.CompanyName,
                input.Email,
                input.CustomerType,
                input.IsActive);

            var items = await _customerRepository.GetListAsync(
                input.FilterText,
                input.CustomerNumber,
                input.CompanyName,
                input.Email,
                input.CustomerType,
                input.IsActive,
                input.Sorting,
                input.MaxResultCount,
                input.SkipCount);

            return new PagedResultDto<CustomerDto>
            {
                TotalCount = totalCount,
                Items = ObjectMapper.Map<List<Customer>, List<CustomerDto>>(items)
            };
        }

        public async Task<CustomerDto> GetByCustomerNumberAsync(string customerNumber)
        {
            var customer = await _customerRepository.FindByCustomerNumberAsync(customerNumber);
            return ObjectMapper.Map<Customer, CustomerDto>(customer);
        }

        public async Task<CustomerDto> GetByEmailAsync(string email)
        {
            var customer = await _customerRepository.FindByEmailAsync(email);
            return ObjectMapper.Map<Customer, CustomerDto>(customer);
        }

        [Authorize(ManagementSystemPermissions.Customers.Create)]
        public override async Task<CustomerDto> CreateAsync(CreateUpdateCustomerDto input)
        {
            var customer = await _customerManager.CreateAsync(
                input.CustomerNumber,
                input.Email,
                input.CustomerType,
                input.CompanyName,
                input.FirstName,
                input.LastName,
                input.Phone,
                input.Mobile,
                input.TaxIdentification,
                input.Website,
                input.CreditLimit,
                input.PaymentTerms,
                input.IsActive,
                input.Notes
            );

            await _customerRepository.InsertAsync(customer);

            return ObjectMapper.Map<Customer, CustomerDto>(customer);
        }

        [Authorize(ManagementSystemPermissions.Customers.Edit)]
        public override async Task<CustomerDto> UpdateAsync(Guid id, CreateUpdateCustomerDto input)
        {
            var customer = await _customerRepository.GetAsync(id);

            if (customer.CustomerNumber != input.CustomerNumber)
            {
                await _customerManager.ChangeCustomerNumberAsync(customer, input.CustomerNumber);
            }

            if (customer.Email != input.Email)
            {
                await _customerManager.ChangeEmailAsync(customer, input.Email);
            }

            customer.CompanyName = input.CompanyName;
            customer.FirstName = input.FirstName;
            customer.LastName = input.LastName;
            customer.Phone = input.Phone;
            customer.Mobile = input.Mobile;
            customer.TaxIdentification = input.TaxIdentification;
            customer.Website = input.Website;
            customer.CreditLimit = input.CreditLimit;
            customer.PaymentTerms = input.PaymentTerms;
            customer.CustomerType = input.CustomerType;
            customer.IsActive = input.IsActive;
            customer.Notes = input.Notes;

            await _customerRepository.UpdateAsync(customer);

            return ObjectMapper.Map<Customer, CustomerDto>(customer);
        }

        [Authorize(ManagementSystemPermissions.Customers.Delete)]
        public override Task DeleteAsync(Guid id)
        {
            return base.DeleteAsync(id);
        }
    }
}