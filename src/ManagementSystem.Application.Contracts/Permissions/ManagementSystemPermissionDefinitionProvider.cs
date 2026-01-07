using ManagementSystem.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace ManagementSystem.Permissions;

public class ManagementSystemPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var managementGroup = context.AddGroup(ManagementSystemPermissions.GroupName, L("Permission:ManagementSystem"));

       
        // Customers
        var customersPermission = managementGroup.AddPermission(ManagementSystemPermissions.Customers.Default, L("Permission:Customers"));
        customersPermission.AddChild(ManagementSystemPermissions.Customers.Create, L("Permission:Customers.Create"));
        customersPermission.AddChild(ManagementSystemPermissions.Customers.Edit, L("Permission:Customers.Edit"));
        customersPermission.AddChild(ManagementSystemPermissions.Customers.Delete, L("Permission:Customers.Delete"));

        // Products
        var productsPermission = managementGroup.AddPermission(ManagementSystemPermissions.Products.Default, L("Permission:Products"));
        productsPermission.AddChild(ManagementSystemPermissions.Products.Create, L("Permission:Products.Create"));
        productsPermission.AddChild(ManagementSystemPermissions.Products.Edit, L("Permission:Products.Edit"));
        productsPermission.AddChild(ManagementSystemPermissions.Products.Delete, L("Permission:Products.Delete"));

        // Categories
        var categoriesPermission = managementGroup.AddPermission(ManagementSystemPermissions.Categories.Default, L("Permission:Categories"));
        categoriesPermission.AddChild(ManagementSystemPermissions.Categories.Create, L("Permission:Categories.Create"));
        categoriesPermission.AddChild(ManagementSystemPermissions.Categories.Edit, L("Permission:Categories.Edit"));
        categoriesPermission.AddChild(ManagementSystemPermissions.Categories.Delete, L("Permission:Categories.Delete"));

        // Quotations
        var quotationsPermission = managementGroup.AddPermission(ManagementSystemPermissions.Quotations.Default, L("Permission:Quotations"));
        quotationsPermission.AddChild(ManagementSystemPermissions.Quotations.Create, L("Permission:Quotations.Create"));
        quotationsPermission.AddChild(ManagementSystemPermissions.Quotations.Edit, L("Permission:Quotations.Edit"));
        quotationsPermission.AddChild(ManagementSystemPermissions.Quotations.Delete, L("Permission:Quotations.Delete"));

        // Orders
        var ordersPermission = managementGroup.AddPermission(ManagementSystemPermissions.Orders.Default, L("Permission:Orders"));
        ordersPermission.AddChild(ManagementSystemPermissions.Orders.Create, L("Permission:Orders.Create"));
        ordersPermission.AddChild(ManagementSystemPermissions.Orders.Edit, L("Permission:Orders.Edit"));
        ordersPermission.AddChild(ManagementSystemPermissions.Orders.Delete, L("Permission:Orders.Delete"));

        // Invoices
        var invoicesPermission = managementGroup.AddPermission(ManagementSystemPermissions.Invoices.Default, L("Permission:Invoices"));
        invoicesPermission.AddChild(ManagementSystemPermissions.Invoices.Create, L("Permission:Invoices.Create"));
        invoicesPermission.AddChild(ManagementSystemPermissions.Invoices.Edit, L("Permission:Invoices.Edit"));
        invoicesPermission.AddChild(ManagementSystemPermissions.Invoices.Delete, L("Permission:Invoices.Delete"));

        // Discounts
        var discountsPermission = managementGroup.AddPermission(ManagementSystemPermissions.Discounts.Default, L("Permission:Discounts"));
        discountsPermission.AddChild(ManagementSystemPermissions.Discounts.Create, L("Permission:Discounts.Create"));
        discountsPermission.AddChild(ManagementSystemPermissions.Discounts.Edit, L("Permission:Discounts.Edit"));
        discountsPermission.AddChild(ManagementSystemPermissions.Discounts.Delete, L("Permission:Discounts.Delete"));

        // Vendors
        var vendorsPermission = managementGroup.AddPermission(ManagementSystemPermissions.Vendors.Default, L("Permission:Vendors"));
        vendorsPermission.AddChild(ManagementSystemPermissions.Vendors.Create, L("Permission:Vendors.Create"));
        vendorsPermission.AddChild(ManagementSystemPermissions.Vendors.Edit, L("Permission:Vendors.Edit"));
        vendorsPermission.AddChild(ManagementSystemPermissions.Vendors.Delete, L("Permission:Vendors.Delete"));

        // Purchase Orders
        var purchaseOrdersPermission = managementGroup.AddPermission(ManagementSystemPermissions.PurchaseOrders.Default, L("Permission:PurchaseOrders"));
        purchaseOrdersPermission.AddChild(ManagementSystemPermissions.PurchaseOrders.Create, L("Permission:PurchaseOrders.Create"));
        purchaseOrdersPermission.AddChild(ManagementSystemPermissions.PurchaseOrders.Edit, L("Permission:PurchaseOrders.Edit"));
        purchaseOrdersPermission.AddChild(ManagementSystemPermissions.PurchaseOrders.Delete, L("Permission:PurchaseOrders.Delete"));

        // Payment Methods
        var paymentMethodsPermission = managementGroup.AddPermission(ManagementSystemPermissions.PaymentMethods.Default, L("Permission:PaymentMethods"));
        paymentMethodsPermission.AddChild(ManagementSystemPermissions.PaymentMethods.Create, L("Permission:PaymentMethods.Create"));
        paymentMethodsPermission.AddChild(ManagementSystemPermissions.PaymentMethods.Edit, L("Permission:PaymentMethods.Edit"));
        paymentMethodsPermission.AddChild(ManagementSystemPermissions.PaymentMethods.Delete, L("Permission:PaymentMethods.Delete"));

        // Taxes
        var taxesPermission = managementGroup.AddPermission(ManagementSystemPermissions.Taxes.Default, L("Permission:Taxes"));
        taxesPermission.AddChild(ManagementSystemPermissions.Taxes.Create, L("Permission:Taxes.Create"));
        taxesPermission.AddChild(ManagementSystemPermissions.Taxes.Edit, L("Permission:Taxes.Edit"));
        taxesPermission.AddChild(ManagementSystemPermissions.Taxes.Delete, L("Permission:Taxes.Delete"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ManagementSystemResource>(name);
    }
}