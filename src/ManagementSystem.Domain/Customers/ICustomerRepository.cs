using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ManagementSystem.Customers
{
    public interface ICustomerRepository : IRepository<Customer, Guid>
    {
        Task<Customer> FindByCustomerNumberAsync(
            string customerNumber,
            bool includeDetails = true,
            CancellationToken cancellationToken = default);

        Task<Customer> FindByEmailAsync(
            string email,
            bool includeDetails = true,
            CancellationToken cancellationToken = default);

        Task<List<Customer>> GetListAsync(
            string filterText = null,
            string customerNumber = null,
            string companyName = null,
            string email = null,
            string customerType = null,
            bool? isActive = null,
            string sorting = null,
            int maxResultCount = int.MaxValue,
            int skipCount = 0,
            bool includeDetails = false,
            CancellationToken cancellationToken = default);

        Task<long> GetCountAsync(
            string filterText = null,
            string customerNumber = null,
            string companyName = null,
            string email = null,
            string customerType = null,
            bool? isActive = null,
            CancellationToken cancellationToken = default);
    }
}