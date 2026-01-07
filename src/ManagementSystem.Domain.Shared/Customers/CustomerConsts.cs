namespace ManagementSystem.Customers
{
    public static class CustomerConsts
    {
        public const int MaxCustomerNumberLength = 50;
        public const int MaxCompanyNameLength = 200;
        public const int MaxFirstNameLength = 100;
        public const int MaxLastNameLength = 100;
        public const int MaxEmailLength = 256;
        public const int MaxPhoneLength = 20;
        public const int MaxMobileLength = 20;
        public const int MaxTaxIdentificationLength = 50;
        public const int MaxWebsiteLength = 200;
        public const int MaxPaymentTermsLength = 100;
        public const int MaxCustomerTypeLength = 50;
        public const int MaxNotesLength = 2000;

        public static string GetDefaultSorting(bool withEntityName = false)
        {
            return withEntityName
                ? "Customer.CustomerNumber"
                : "CustomerNumber";
        }
    }
}