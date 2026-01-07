using System.ComponentModel.DataAnnotations;

namespace ManagementSystem.Customers
{
    public class CreateUpdateCustomerDto
    {
        [Required]
        [StringLength(CustomerConsts.MaxCustomerNumberLength)]
        public string CustomerNumber { get; set; }

        [StringLength(CustomerConsts.MaxCompanyNameLength)]
        public string CompanyName { get; set; }

        [StringLength(CustomerConsts.MaxFirstNameLength)]
        public string FirstName { get; set; }

        [StringLength(CustomerConsts.MaxLastNameLength)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(CustomerConsts.MaxEmailLength)]
        public string Email { get; set; }

        [Phone]
        [StringLength(CustomerConsts.MaxPhoneLength)]
        public string Phone { get; set; }

        [Phone]
        [StringLength(CustomerConsts.MaxMobileLength)]
        public string Mobile { get; set; }

        [StringLength(CustomerConsts.MaxTaxIdentificationLength)]
        public string TaxIdentification { get; set; }

        [Url]
        [StringLength(CustomerConsts.MaxWebsiteLength)]
        public string Website { get; set; }

        [Range(0, double.MaxValue)]
        public decimal CreditLimit { get; set; }

        [StringLength(CustomerConsts.MaxPaymentTermsLength)]
        public string PaymentTerms { get; set; }

        [Required]
        [StringLength(CustomerConsts.MaxCustomerTypeLength)]
        public string CustomerType { get; set; }

        public bool IsActive { get; set; } = true;

        [StringLength(CustomerConsts.MaxNotesLength)]
        public string Notes { get; set; }
    }
}