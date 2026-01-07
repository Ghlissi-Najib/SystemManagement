using Volo.Abp.Application.Dtos;

namespace ManagementSystem.Customers
{
    public class GetCustomersInput : PagedAndSortedResultRequestDto
    {
        public string FilterText { get; set; }
        public string CustomerNumber { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public string CustomerType { get; set; }
        public bool? IsActive { get; set; }
    }
}