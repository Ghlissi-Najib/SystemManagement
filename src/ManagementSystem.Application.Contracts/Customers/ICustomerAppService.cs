using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace ManagementSystem.Customers
{
    public interface ICustomerAppService :
        ICrudAppService<
            CustomerDto,                       // DTO retourned
            Guid,                             
            GetCustomersInput,                 // DTO filtre / pagination
            CreateUpdateCustomerDto>           // create/update
    {
        Task<CustomerDto> GetByCustomerNumberAsync(string customerNumber);
        Task<CustomerDto> GetByEmailAsync(string email);
    }
}
