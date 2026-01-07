using Asp.Versioning;
using ManagementSystem.Customers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Mvc;

namespace ManagementSystem.Controllers.Customers
{
    [RemoteService(Name = "ManagementSystem")]
    [Area("managementSystem")]
    [ControllerName("Customer")]
    [Route("api/management-system/customers")]
    public class CustomerController : AbpControllerBase, ManagementSystem.Customers.ICustomerAppService
    {
        private readonly ICustomerAppService _customerAppService;

        public CustomerController(ICustomerAppService customerAppService)
        {
            _customerAppService = customerAppService;
        }

        [HttpGet]
        public virtual Task<PagedResultDto<CustomerDto>> GetListAsync(GetCustomersInput input)
        {
            return _customerAppService.GetListAsync(input);
        }

        [HttpGet]
        [Route("{id}")]
        public virtual Task<CustomerDto> GetAsync(Guid id)
        {
            return _customerAppService.GetAsync(id);
        }

        [HttpGet]
        [Route("by-customer-number/{customerNumber}")]
        public virtual Task<CustomerDto> GetByCustomerNumberAsync(string customerNumber)
        {
            return _customerAppService.GetByCustomerNumberAsync(customerNumber);
        }

        [HttpGet]
        [Route("by-email/{email}")]
        public virtual Task<CustomerDto> GetByEmailAsync(string email)
        {
            return _customerAppService.GetByEmailAsync(email);
        }

        [HttpPost]
        public virtual Task<CustomerDto> CreateAsync(CreateUpdateCustomerDto input)
        {
            return _customerAppService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public virtual Task<CustomerDto> UpdateAsync(Guid id, CreateUpdateCustomerDto input)
        {
            return _customerAppService.UpdateAsync(id, input);
        }

        [HttpDelete]
        [Route("{id}")]
        public virtual Task DeleteAsync(Guid id)
        {
            return _customerAppService.DeleteAsync(id);
        }
    }
}