using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using ManagementSystem.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ManagementSystem.Customers
{
    public class EfCoreCustomerRepository : EfCoreRepository<ManagementSystemDbContext, Customer, Guid>, ICustomerRepository
    {
        public EfCoreCustomerRepository(IDbContextProvider<ManagementSystemDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }

        public async Task<Customer> FindByCustomerNumberAsync(
            string customerNumber,
            bool includeDetails = true,
            CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .IncludeDetails(includeDetails)
                .FirstOrDefaultAsync(x => x.CustomerNumber == customerNumber, GetCancellationToken(cancellationToken));
        }

        public async Task<Customer> FindByEmailAsync(
            string email,
            bool includeDetails = true,
            CancellationToken cancellationToken = default)
        {
            return await (await GetDbSetAsync())
                .IncludeDetails(includeDetails)
                .FirstOrDefaultAsync(x => x.Email == email, GetCancellationToken(cancellationToken));
        }

        public async Task<List<Customer>> GetListAsync(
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
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter((await GetQueryableAsync()), filterText, customerNumber, companyName, email, customerType, isActive);
            query = query.OrderBy(string.IsNullOrWhiteSpace(sorting) ? CustomerConsts.GetDefaultSorting(false) : sorting);
            return await query.PageBy(skipCount, maxResultCount).ToListAsync(cancellationToken);
        }

        public async Task<long> GetCountAsync(
            string filterText = null,
            string customerNumber = null,
            string companyName = null,
            string email = null,
            string customerType = null,
            bool? isActive = null,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter((await GetDbSetAsync()), filterText, customerNumber, companyName, email, customerType, isActive);
            return await query.LongCountAsync(GetCancellationToken(cancellationToken));
        }

        protected virtual IQueryable<Customer> ApplyFilter(
            IQueryable<Customer> query,
            string filterText,
            string customerNumber = null,
            string companyName = null,
            string email = null,
            string customerType = null,
            bool? isActive = null)
        {
            return query
                .WhereIf(!string.IsNullOrWhiteSpace(filterText), e =>
                    e.CustomerNumber.Contains(filterText) ||
                    e.CompanyName.Contains(filterText) ||
                    e.FirstName.Contains(filterText) ||
                    e.LastName.Contains(filterText) ||
                    e.Email.Contains(filterText))
                .WhereIf(!string.IsNullOrWhiteSpace(customerNumber), e => e.CustomerNumber.Contains(customerNumber))
                .WhereIf(!string.IsNullOrWhiteSpace(companyName), e => e.CompanyName.Contains(companyName))
                .WhereIf(!string.IsNullOrWhiteSpace(email), e => e.Email.Contains(email))
                .WhereIf(!string.IsNullOrWhiteSpace(customerType), e => e.CustomerType == customerType)
                .WhereIf(isActive.HasValue, e => e.IsActive == isActive);
        }

        public override async Task<IQueryable<Customer>> WithDetailsAsync()
        {
            return (await GetQueryableAsync()).IncludeDetails();
        }
    }

    public static class CustomerEfCoreQueryableExtensions
    {
        public static IQueryable<Customer> IncludeDetails(this IQueryable<Customer> queryable, bool include = true)
        {
            if (!include)
            {
                return queryable;
            }

            return queryable
                .Include(x => x.Addresses)
                .Include(x => x.Invoices)
                .Include(x => x.Quotations)
                .Include(x => x.Orders)
                .Include(x => x.Payments);
        }
    }
}