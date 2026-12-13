using DaemonNexus.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace DaemonNexus.Permissions;

public class DaemonNexusPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(DaemonNexusPermissions.GroupName);

        var companiesPermission = myGroup.AddPermission(DaemonNexusPermissions.Companies.Default, L("Permission:Companies"));
        companiesPermission.AddChild(DaemonNexusPermissions.Companies.Create, L("Permission:Companies.Create"));
        companiesPermission.AddChild(DaemonNexusPermissions.Companies.Edit, L("Permission:Companies.Edit"));
        companiesPermission.AddChild(DaemonNexusPermissions.Companies.Delete, L("Permission:Companies.Delete"));

        var branchesPermission = myGroup.AddPermission(DaemonNexusPermissions.Branches.Default, L("Permission:Branches"));
        branchesPermission.AddChild(DaemonNexusPermissions.Branches.Create, L("Permission:Branches.Create"));
        branchesPermission.AddChild(DaemonNexusPermissions.Branches.Edit, L("Permission:Branches.Edit"));
        branchesPermission.AddChild(DaemonNexusPermissions.Branches.Delete, L("Permission:Branches.Delete"));

        var accountsPermission = myGroup.AddPermission(DaemonNexusPermissions.Accounts.Default, L("Permission:Accounts"));
        accountsPermission.AddChild(DaemonNexusPermissions.Accounts.Create, L("Permission:Accounts.Create"));
        accountsPermission.AddChild(DaemonNexusPermissions.Accounts.Edit, L("Permission:Accounts.Edit"));
        accountsPermission.AddChild(DaemonNexusPermissions.Accounts.Delete, L("Permission:Accounts.Delete"));

        var customersPermission = myGroup.AddPermission(DaemonNexusPermissions.Customers.Default, L("Permission:Customers"));
        customersPermission.AddChild(DaemonNexusPermissions.Customers.Create, L("Permission:Customers.Create"));
        customersPermission.AddChild(DaemonNexusPermissions.Customers.Edit, L("Permission:Customers.Edit"));
        customersPermission.AddChild(DaemonNexusPermissions.Customers.Delete, L("Permission:Customers.Delete"));

        var suppliersPermission = myGroup.AddPermission(DaemonNexusPermissions.Suppliers.Default, L("Permission:Suppliers"));
        suppliersPermission.AddChild(DaemonNexusPermissions.Suppliers.Create, L("Permission:Suppliers.Create"));
        suppliersPermission.AddChild(DaemonNexusPermissions.Suppliers.Edit, L("Permission:Suppliers.Edit"));
        suppliersPermission.AddChild(DaemonNexusPermissions.Suppliers.Delete, L("Permission:Suppliers.Delete"));

        var itemsPermission = myGroup.AddPermission(DaemonNexusPermissions.Items.Default, L("Permission:Items"));
        itemsPermission.AddChild(DaemonNexusPermissions.Items.Create, L("Permission:Items.Create"));
        itemsPermission.AddChild(DaemonNexusPermissions.Items.Edit, L("Permission:Items.Edit"));
        itemsPermission.AddChild(DaemonNexusPermissions.Items.Delete, L("Permission:Items.Delete"));

        var warehousesPermission = myGroup.AddPermission(DaemonNexusPermissions.Warehouses.Default, L("Permission:Warehouses"));
        warehousesPermission.AddChild(DaemonNexusPermissions.Warehouses.Create, L("Permission:Warehouses.Create"));
        warehousesPermission.AddChild(DaemonNexusPermissions.Warehouses.Edit, L("Permission:Warehouses.Edit"));
        warehousesPermission.AddChild(DaemonNexusPermissions.Warehouses.Delete, L("Permission:Warehouses.Delete"));

        var posProfilesPermission = myGroup.AddPermission(DaemonNexusPermissions.PosProfiles.Default, L("Permission:PosProfiles"));
        posProfilesPermission.AddChild(DaemonNexusPermissions.PosProfiles.Create, L("Permission:PosProfiles.Create"));
        posProfilesPermission.AddChild(DaemonNexusPermissions.PosProfiles.Edit, L("Permission:PosProfiles.Edit"));
        posProfilesPermission.AddChild(DaemonNexusPermissions.PosProfiles.Delete, L("Permission:PosProfiles.Delete"));

        var taxCategoriesPermission = myGroup.AddPermission(DaemonNexusPermissions.TaxCategories.Default, L("Permission:TaxCategories"));
        taxCategoriesPermission.AddChild(DaemonNexusPermissions.TaxCategories.Create, L("Permission:TaxCategories.Create"));
        taxCategoriesPermission.AddChild(DaemonNexusPermissions.TaxCategories.Edit, L("Permission:TaxCategories.Edit"));
        taxCategoriesPermission.AddChild(DaemonNexusPermissions.TaxCategories.Delete, L("Permission:TaxCategories.Delete"));

        var salesInvoicesPermission = myGroup.AddPermission(DaemonNexusPermissions.SalesInvoices.Default, L("Permission:SalesInvoices"));
        salesInvoicesPermission.AddChild(DaemonNexusPermissions.SalesInvoices.Create, L("Permission:SalesInvoices.Create"));
        salesInvoicesPermission.AddChild(DaemonNexusPermissions.SalesInvoices.Edit, L("Permission:SalesInvoices.Edit"));
        salesInvoicesPermission.AddChild(DaemonNexusPermissions.SalesInvoices.Delete, L("Permission:SalesInvoices.Delete"));
        salesInvoicesPermission.AddChild(DaemonNexusPermissions.SalesInvoices.Submit, L("Permission:SalesInvoices.Submit"));
        salesInvoicesPermission.AddChild(DaemonNexusPermissions.SalesInvoices.Cancel, L("Permission:SalesInvoices.Cancel"));

        var journalEntriesPermission = myGroup.AddPermission(DaemonNexusPermissions.JournalEntries.Default, L("Permission:JournalEntries"));
        journalEntriesPermission.AddChild(DaemonNexusPermissions.JournalEntries.Create, L("Permission:JournalEntries.Create"));
        journalEntriesPermission.AddChild(DaemonNexusPermissions.JournalEntries.Post, L("Permission:JournalEntries.Post"));

        var repostAccountingLedgerPermission = myGroup.AddPermission(DaemonNexusPermissions.RepostAccountingLedger.Default, L("Permission:RepostAccountingLedger"));
        repostAccountingLedgerPermission.AddChild(DaemonNexusPermissions.RepostAccountingLedger.Create, L("Permission:RepostAccountingLedger.Create"));
        repostAccountingLedgerPermission.AddChild(DaemonNexusPermissions.RepostAccountingLedger.Submit, L("Permission:RepostAccountingLedger.Submit"));
        repostAccountingLedgerPermission.AddChild(DaemonNexusPermissions.RepostAccountingLedger.Cancel, L("Permission:RepostAccountingLedger.Cancel"));

        var processPaymentReconciliationPermission = myGroup.AddPermission(DaemonNexusPermissions.ProcessPaymentReconciliation.Default, L("Permission:ProcessPaymentReconciliation"));
        processPaymentReconciliationPermission.AddChild(DaemonNexusPermissions.ProcessPaymentReconciliation.Create, L("Permission:ProcessPaymentReconciliation.Create"));
        processPaymentReconciliationPermission.AddChild(DaemonNexusPermissions.ProcessPaymentReconciliation.Submit, L("Permission:ProcessPaymentReconciliation.Submit"));
        processPaymentReconciliationPermission.AddChild(DaemonNexusPermissions.ProcessPaymentReconciliation.Cancel, L("Permission:ProcessPaymentReconciliation.Cancel"));

        var quotationsPermission = myGroup.AddPermission(DaemonNexusPermissions.Quotations.Default, L("Permission:Quotations"));
        quotationsPermission.AddChild(DaemonNexusPermissions.Quotations.Create, L("Permission:Quotations.Create"));
        quotationsPermission.AddChild(DaemonNexusPermissions.Quotations.Edit, L("Permission:Quotations.Edit"));
        quotationsPermission.AddChild(DaemonNexusPermissions.Quotations.Delete, L("Permission:Quotations.Delete"));
        quotationsPermission.AddChild(DaemonNexusPermissions.Quotations.Submit, L("Permission:Quotations.Submit"));
        quotationsPermission.AddChild(DaemonNexusPermissions.Quotations.Cancel, L("Permission:Quotations.Cancel"));

        var salesOrdersPermission = myGroup.AddPermission(DaemonNexusPermissions.SalesOrders.Default, L("Permission:SalesOrders"));
        salesOrdersPermission.AddChild(DaemonNexusPermissions.SalesOrders.Create, L("Permission:SalesOrders.Create"));
        salesOrdersPermission.AddChild(DaemonNexusPermissions.SalesOrders.Edit, L("Permission:SalesOrders.Edit"));
        salesOrdersPermission.AddChild(DaemonNexusPermissions.SalesOrders.Delete, L("Permission:SalesOrders.Delete"));
        salesOrdersPermission.AddChild(DaemonNexusPermissions.SalesOrders.Submit, L("Permission:SalesOrders.Submit"));
        salesOrdersPermission.AddChild(DaemonNexusPermissions.SalesOrders.Cancel, L("Permission:SalesOrders.Cancel"));

        var stockEntriesPermission = myGroup.AddPermission(DaemonNexusPermissions.StockEntries.Default, L("Permission:StockEntries"));
        stockEntriesPermission.AddChild(DaemonNexusPermissions.StockEntries.Create, L("Permission:StockEntries.Create"));
        stockEntriesPermission.AddChild(DaemonNexusPermissions.StockEntries.Edit, L("Permission:StockEntries.Edit"));
        stockEntriesPermission.AddChild(DaemonNexusPermissions.StockEntries.Delete, L("Permission:StockEntries.Delete"));
        stockEntriesPermission.AddChild(DaemonNexusPermissions.StockEntries.Submit, L("Permission:StockEntries.Submit"));
        stockEntriesPermission.AddChild(DaemonNexusPermissions.StockEntries.Post, L("Permission:StockEntries.Post"));
        stockEntriesPermission.AddChild(DaemonNexusPermissions.StockEntries.Cancel, L("Permission:StockEntries.Cancel"));

        var purchaseOrdersPermission = myGroup.AddPermission(DaemonNexusPermissions.PurchaseOrders.Default, L("Permission:PurchaseOrders"));
        purchaseOrdersPermission.AddChild(DaemonNexusPermissions.PurchaseOrders.Create, L("Permission:PurchaseOrders.Create"));
        purchaseOrdersPermission.AddChild(DaemonNexusPermissions.PurchaseOrders.Edit, L("Permission:PurchaseOrders.Edit"));
        purchaseOrdersPermission.AddChild(DaemonNexusPermissions.PurchaseOrders.Delete, L("Permission:PurchaseOrders.Delete"));
        purchaseOrdersPermission.AddChild(DaemonNexusPermissions.PurchaseOrders.Submit, L("Permission:PurchaseOrders.Submit"));
        purchaseOrdersPermission.AddChild(DaemonNexusPermissions.PurchaseOrders.Cancel, L("Permission:PurchaseOrders.Cancel"));

        var purchaseInvoicesPermission = myGroup.AddPermission(DaemonNexusPermissions.PurchaseInvoices.Default, L("Permission:PurchaseInvoices"));
        purchaseInvoicesPermission.AddChild(DaemonNexusPermissions.PurchaseInvoices.Create, L("Permission:PurchaseInvoices.Create"));
        purchaseInvoicesPermission.AddChild(DaemonNexusPermissions.PurchaseInvoices.Edit, L("Permission:PurchaseInvoices.Edit"));
        purchaseInvoicesPermission.AddChild(DaemonNexusPermissions.PurchaseInvoices.Delete, L("Permission:PurchaseInvoices.Delete"));
        purchaseInvoicesPermission.AddChild(DaemonNexusPermissions.PurchaseInvoices.Submit, L("Permission:PurchaseInvoices.Submit"));
        purchaseInvoicesPermission.AddChild(DaemonNexusPermissions.PurchaseInvoices.Cancel, L("Permission:PurchaseInvoices.Cancel"));

        var paymentEntriesPermission = myGroup.AddPermission(DaemonNexusPermissions.PaymentEntries.Default, L("Permission:PaymentEntries"));
        paymentEntriesPermission.AddChild(DaemonNexusPermissions.PaymentEntries.Create, L("Permission:PaymentEntries.Create"));
        paymentEntriesPermission.AddChild(DaemonNexusPermissions.PaymentEntries.Edit, L("Permission:PaymentEntries.Edit"));
        paymentEntriesPermission.AddChild(DaemonNexusPermissions.PaymentEntries.Delete, L("Permission:PaymentEntries.Delete"));
        paymentEntriesPermission.AddChild(DaemonNexusPermissions.PaymentEntries.Submit, L("Permission:PaymentEntries.Submit"));
        paymentEntriesPermission.AddChild(DaemonNexusPermissions.PaymentEntries.Cancel, L("Permission:PaymentEntries.Cancel"));

        var paymentOrdersPermission = myGroup.AddPermission(DaemonNexusPermissions.PaymentOrders.Default, L("Permission:PaymentOrders"));
        paymentOrdersPermission.AddChild(DaemonNexusPermissions.PaymentOrders.Create, L("Permission:PaymentOrders.Create"));
        paymentOrdersPermission.AddChild(DaemonNexusPermissions.PaymentOrders.Edit, L("Permission:PaymentOrders.Edit"));
        paymentOrdersPermission.AddChild(DaemonNexusPermissions.PaymentOrders.Delete, L("Permission:PaymentOrders.Delete"));
        paymentOrdersPermission.AddChild(DaemonNexusPermissions.PaymentOrders.Submit, L("Permission:PaymentOrders.Submit"));
        paymentOrdersPermission.AddChild(DaemonNexusPermissions.PaymentOrders.Cancel, L("Permission:PaymentOrders.Cancel"));

        var unreconcilePaymentsPermission = myGroup.AddPermission(DaemonNexusPermissions.UnreconcilePayments.Default, L("Permission:UnreconcilePayments"));
        unreconcilePaymentsPermission.AddChild(DaemonNexusPermissions.UnreconcilePayments.Create, L("Permission:UnreconcilePayments.Create"));
        unreconcilePaymentsPermission.AddChild(DaemonNexusPermissions.UnreconcilePayments.Submit, L("Permission:UnreconcilePayments.Submit"));
        unreconcilePaymentsPermission.AddChild(DaemonNexusPermissions.UnreconcilePayments.Cancel, L("Permission:UnreconcilePayments.Cancel"));

        var invoiceDiscountingPermission = myGroup.AddPermission(DaemonNexusPermissions.InvoiceDiscounting.Default, L("Permission:InvoiceDiscounting"));
        invoiceDiscountingPermission.AddChild(DaemonNexusPermissions.InvoiceDiscounting.Create, L("Permission:InvoiceDiscounting.Create"));
        invoiceDiscountingPermission.AddChild(DaemonNexusPermissions.InvoiceDiscounting.Edit, L("Permission:InvoiceDiscounting.Edit"));
        invoiceDiscountingPermission.AddChild(DaemonNexusPermissions.InvoiceDiscounting.Delete, L("Permission:InvoiceDiscounting.Delete"));
        invoiceDiscountingPermission.AddChild(DaemonNexusPermissions.InvoiceDiscounting.Submit, L("Permission:InvoiceDiscounting.Submit"));
        invoiceDiscountingPermission.AddChild(DaemonNexusPermissions.InvoiceDiscounting.Cancel, L("Permission:InvoiceDiscounting.Cancel"));
        invoiceDiscountingPermission.AddChild(DaemonNexusPermissions.InvoiceDiscounting.Disburse, L("Permission:InvoiceDiscounting.Disburse"));
        invoiceDiscountingPermission.AddChild(DaemonNexusPermissions.InvoiceDiscounting.Settle, L("Permission:InvoiceDiscounting.Settle"));

        var dunningsPermission = myGroup.AddPermission(DaemonNexusPermissions.Dunnings.Default, L("Permission:Dunnings"));
        dunningsPermission.AddChild(DaemonNexusPermissions.Dunnings.Create, L("Permission:Dunnings.Create"));
        dunningsPermission.AddChild(DaemonNexusPermissions.Dunnings.Edit, L("Permission:Dunnings.Edit"));
        dunningsPermission.AddChild(DaemonNexusPermissions.Dunnings.Delete, L("Permission:Dunnings.Delete"));
        dunningsPermission.AddChild(DaemonNexusPermissions.Dunnings.Submit, L("Permission:Dunnings.Submit"));
        dunningsPermission.AddChild(DaemonNexusPermissions.Dunnings.Cancel, L("Permission:Dunnings.Cancel"));

        var deliveryNotesPermission = myGroup.AddPermission(DaemonNexusPermissions.DeliveryNotes.Default, L("Permission:DeliveryNotes"));
        deliveryNotesPermission.AddChild(DaemonNexusPermissions.DeliveryNotes.Create, L("Permission:DeliveryNotes.Create"));
        deliveryNotesPermission.AddChild(DaemonNexusPermissions.DeliveryNotes.Edit, L("Permission:DeliveryNotes.Edit"));
        deliveryNotesPermission.AddChild(DaemonNexusPermissions.DeliveryNotes.Delete, L("Permission:DeliveryNotes.Delete"));
        deliveryNotesPermission.AddChild(DaemonNexusPermissions.DeliveryNotes.Submit, L("Permission:DeliveryNotes.Submit"));
        deliveryNotesPermission.AddChild(DaemonNexusPermissions.DeliveryNotes.Cancel, L("Permission:DeliveryNotes.Cancel"));

        var packingSlipsPermission = myGroup.AddPermission(DaemonNexusPermissions.PackingSlips.Default, L("Permission:PackingSlips"));
        packingSlipsPermission.AddChild(DaemonNexusPermissions.PackingSlips.Create, L("Permission:PackingSlips.Create"));
        packingSlipsPermission.AddChild(DaemonNexusPermissions.PackingSlips.Delete, L("Permission:PackingSlips.Delete"));
        packingSlipsPermission.AddChild(DaemonNexusPermissions.PackingSlips.Submit, L("Permission:PackingSlips.Submit"));
        packingSlipsPermission.AddChild(DaemonNexusPermissions.PackingSlips.Cancel, L("Permission:PackingSlips.Cancel"));

        var eInvoicePermission = myGroup.AddPermission(DaemonNexusPermissions.EInvoice.Default, L("Permission:EInvoice"));
        eInvoicePermission.AddChild(DaemonNexusPermissions.EInvoice.Submit, L("Permission:EInvoice.Submit"));
        eInvoicePermission.AddChild(DaemonNexusPermissions.EInvoice.Cancel, L("Permission:EInvoice.Cancel"));

        var purchaseReceiptsPermission = myGroup.AddPermission(DaemonNexusPermissions.PurchaseReceipts.Default, L("Permission:PurchaseReceipts"));
        purchaseReceiptsPermission.AddChild(DaemonNexusPermissions.PurchaseReceipts.Create, L("Permission:PurchaseReceipts.Create"));
        purchaseReceiptsPermission.AddChild(DaemonNexusPermissions.PurchaseReceipts.Edit, L("Permission:PurchaseReceipts.Edit"));
        purchaseReceiptsPermission.AddChild(DaemonNexusPermissions.PurchaseReceipts.Delete, L("Permission:PurchaseReceipts.Delete"));
        purchaseReceiptsPermission.AddChild(DaemonNexusPermissions.PurchaseReceipts.Submit, L("Permission:PurchaseReceipts.Submit"));
        purchaseReceiptsPermission.AddChild(DaemonNexusPermissions.PurchaseReceipts.Cancel, L("Permission:PurchaseReceipts.Cancel"));

        var approvalWorkflowPermission = myGroup.AddPermission(DaemonNexusPermissions.ApprovalWorkflows.Default, L("Permission:ApprovalWorkflows"));
        approvalWorkflowPermission.AddChild(DaemonNexusPermissions.ApprovalWorkflows.Create, L("Permission:ApprovalWorkflows.Create"));
        approvalWorkflowPermission.AddChild(DaemonNexusPermissions.ApprovalWorkflows.Edit, L("Permission:ApprovalWorkflows.Edit"));
        approvalWorkflowPermission.AddChild(DaemonNexusPermissions.ApprovalWorkflows.Delete, L("Permission:ApprovalWorkflows.Delete"));

        var importExportPermission = myGroup.AddPermission(DaemonNexusPermissions.ImportExport.Default, L("Permission:ImportExport"));
        importExportPermission.AddChild(DaemonNexusPermissions.ImportExport.Import, L("Permission:ImportExport.Import"));
        importExportPermission.AddChild(DaemonNexusPermissions.ImportExport.Export, L("Permission:ImportExport.Export"));

        var automationPermission = myGroup.AddPermission(DaemonNexusPermissions.AutomationRules.Default, L("Permission:AutomationRules"));
        automationPermission.AddChild(DaemonNexusPermissions.AutomationRules.Create, L("Permission:AutomationRules.Create"));
        automationPermission.AddChild(DaemonNexusPermissions.AutomationRules.Edit, L("Permission:AutomationRules.Edit"));
        automationPermission.AddChild(DaemonNexusPermissions.AutomationRules.Delete, L("Permission:AutomationRules.Delete"));

        var employeesPermission = myGroup.AddPermission(DaemonNexusPermissions.Employees.Default, L("Permission:Employees"));
        employeesPermission.AddChild(DaemonNexusPermissions.Employees.Create, L("Permission:Employees.Create"));
        employeesPermission.AddChild(DaemonNexusPermissions.Employees.Edit, L("Permission:Employees.Edit"));
        employeesPermission.AddChild(DaemonNexusPermissions.Employees.Delete, L("Permission:Employees.Delete"));

        var leadsPermission = myGroup.AddPermission(DaemonNexusPermissions.Leads.Default, L("Permission:Leads"));
        leadsPermission.AddChild(DaemonNexusPermissions.Leads.Create, L("Permission:Leads.Create"));
        leadsPermission.AddChild(DaemonNexusPermissions.Leads.Edit, L("Permission:Leads.Edit"));
        leadsPermission.AddChild(DaemonNexusPermissions.Leads.Delete, L("Permission:Leads.Delete"));
        leadsPermission.AddChild(DaemonNexusPermissions.Leads.Convert, L("Permission:Leads.Convert"));

        var opportunitiesPermission = myGroup.AddPermission(DaemonNexusPermissions.Opportunities.Default, L("Permission:Opportunities"));
        opportunitiesPermission.AddChild(DaemonNexusPermissions.Opportunities.Create, L("Permission:Opportunities.Create"));
        opportunitiesPermission.AddChild(DaemonNexusPermissions.Opportunities.Edit, L("Permission:Opportunities.Edit"));
        opportunitiesPermission.AddChild(DaemonNexusPermissions.Opportunities.Delete, L("Permission:Opportunities.Delete"));
        opportunitiesPermission.AddChild(DaemonNexusPermissions.Opportunities.Convert, L("Permission:Opportunities.Convert"));

        var payrollPermission = myGroup.AddPermission(DaemonNexusPermissions.Payroll.Default, L("Permission:Payroll"));
        payrollPermission.AddChild(DaemonNexusPermissions.Payroll.Create, L("Permission:Payroll.Create"));
        payrollPermission.AddChild(DaemonNexusPermissions.Payroll.Edit, L("Permission:Payroll.Edit"));
        payrollPermission.AddChild(DaemonNexusPermissions.Payroll.Delete, L("Permission:Payroll.Delete"));
        payrollPermission.AddChild(DaemonNexusPermissions.Payroll.Submit, L("Permission:Payroll.Submit"));
        payrollPermission.AddChild(DaemonNexusPermissions.Payroll.Cancel, L("Permission:Payroll.Cancel"));

        var projectsPermission = myGroup.AddPermission(DaemonNexusPermissions.Projects.Default, L("Permission:Projects"));
        projectsPermission.AddChild(DaemonNexusPermissions.Projects.Create, L("Permission:Projects.Create"));
        projectsPermission.AddChild(DaemonNexusPermissions.Projects.Edit, L("Permission:Projects.Edit"));
        projectsPermission.AddChild(DaemonNexusPermissions.Projects.Delete, L("Permission:Projects.Delete"));

        var assetsPermission = myGroup.AddPermission(DaemonNexusPermissions.Assets.Default, L("Permission:Assets"));
        assetsPermission.AddChild(DaemonNexusPermissions.Assets.Create, L("Permission:Assets.Create"));
        assetsPermission.AddChild(DaemonNexusPermissions.Assets.Edit, L("Permission:Assets.Edit"));
        assetsPermission.AddChild(DaemonNexusPermissions.Assets.Delete, L("Permission:Assets.Delete"));
        assetsPermission.AddChild(DaemonNexusPermissions.Assets.Submit, L("Permission:Assets.Submit"));

        var mfgPermission = myGroup.AddPermission(DaemonNexusPermissions.Manufacturing.Default, L("Permission:Manufacturing"));
        mfgPermission.AddChild(DaemonNexusPermissions.Manufacturing.Create, L("Permission:Manufacturing.Create"));
        mfgPermission.AddChild(DaemonNexusPermissions.Manufacturing.Edit, L("Permission:Manufacturing.Edit"));
        mfgPermission.AddChild(DaemonNexusPermissions.Manufacturing.Delete, L("Permission:Manufacturing.Delete"));

        var ppPermission = myGroup.AddPermission(DaemonNexusPermissions.ProductionPlans.Default, L("Permission:ProductionPlans"));
        ppPermission.AddChild(DaemonNexusPermissions.ProductionPlans.Create, L("Permission:ProductionPlans.Create"));
        ppPermission.AddChild(DaemonNexusPermissions.ProductionPlans.Edit, L("Permission:ProductionPlans.Edit"));
        ppPermission.AddChild(DaemonNexusPermissions.ProductionPlans.Delete, L("Permission:ProductionPlans.Delete"));
        ppPermission.AddChild(DaemonNexusPermissions.ProductionPlans.Submit, L("Permission:ProductionPlans.Submit"));
        ppPermission.AddChild(DaemonNexusPermissions.ProductionPlans.Cancel, L("Permission:ProductionPlans.Cancel"));

        var mpsPermission = myGroup.AddPermission(DaemonNexusPermissions.MasterProductionSchedules.Default, L("Permission:MasterProductionSchedules"));
        mpsPermission.AddChild(DaemonNexusPermissions.MasterProductionSchedules.Create, L("Permission:MasterProductionSchedules.Create"));
        mpsPermission.AddChild(DaemonNexusPermissions.MasterProductionSchedules.Edit, L("Permission:MasterProductionSchedules.Edit"));
        mpsPermission.AddChild(DaemonNexusPermissions.MasterProductionSchedules.Delete, L("Permission:MasterProductionSchedules.Delete"));
        mpsPermission.AddChild(DaemonNexusPermissions.MasterProductionSchedules.Submit, L("Permission:MasterProductionSchedules.Submit"));
        mpsPermission.AddChild(DaemonNexusPermissions.MasterProductionSchedules.Cancel, L("Permission:MasterProductionSchedules.Cancel"));

        var salesForecastsPermission = myGroup.AddPermission(DaemonNexusPermissions.SalesForecasts.Default, L("Permission:SalesForecasts"));
        salesForecastsPermission.AddChild(DaemonNexusPermissions.SalesForecasts.Create, L("Permission:SalesForecasts.Create"));
        salesForecastsPermission.AddChild(DaemonNexusPermissions.SalesForecasts.Edit, L("Permission:SalesForecasts.Edit"));
        salesForecastsPermission.AddChild(DaemonNexusPermissions.SalesForecasts.Delete, L("Permission:SalesForecasts.Delete"));
        salesForecastsPermission.AddChild(DaemonNexusPermissions.SalesForecasts.Submit, L("Permission:SalesForecasts.Submit"));
        salesForecastsPermission.AddChild(DaemonNexusPermissions.SalesForecasts.Cancel, L("Permission:SalesForecasts.Cancel"));

        var materialRequestsPermission = myGroup.AddPermission(DaemonNexusPermissions.MaterialRequests.Default, L("Permission:MaterialRequests"));
        materialRequestsPermission.AddChild(DaemonNexusPermissions.MaterialRequests.Create, L("Permission:MaterialRequests.Create"));
        materialRequestsPermission.AddChild(DaemonNexusPermissions.MaterialRequests.Edit, L("Permission:MaterialRequests.Edit"));
        materialRequestsPermission.AddChild(DaemonNexusPermissions.MaterialRequests.Delete, L("Permission:MaterialRequests.Delete"));
        materialRequestsPermission.AddChild(DaemonNexusPermissions.MaterialRequests.Submit, L("Permission:MaterialRequests.Submit"));
        materialRequestsPermission.AddChild(DaemonNexusPermissions.MaterialRequests.Cancel, L("Permission:MaterialRequests.Cancel"));

        var issuesPermission = myGroup.AddPermission(DaemonNexusPermissions.Issues.Default, L("Permission:Issues"));
        issuesPermission.AddChild(DaemonNexusPermissions.Issues.Create, L("Permission:Issues.Create"));
        issuesPermission.AddChild(DaemonNexusPermissions.Issues.Edit, L("Permission:Issues.Edit"));
        issuesPermission.AddChild(DaemonNexusPermissions.Issues.Delete, L("Permission:Issues.Delete"));

        var slaPermission = myGroup.AddPermission(DaemonNexusPermissions.ServiceLevelAgreements.Default, L("Permission:ServiceLevelAgreements"));
        slaPermission.AddChild(DaemonNexusPermissions.ServiceLevelAgreements.Create, L("Permission:ServiceLevelAgreements.Create"));
        slaPermission.AddChild(DaemonNexusPermissions.ServiceLevelAgreements.Edit, L("Permission:ServiceLevelAgreements.Edit"));
        slaPermission.AddChild(DaemonNexusPermissions.ServiceLevelAgreements.Delete, L("Permission:ServiceLevelAgreements.Delete"));

        var issuePrioritiesPermission = myGroup.AddPermission(DaemonNexusPermissions.IssuePriorities.Default, L("Permission:IssuePriorities"));
        issuePrioritiesPermission.AddChild(DaemonNexusPermissions.IssuePriorities.Create, L("Permission:IssuePriorities.Create"));
        issuePrioritiesPermission.AddChild(DaemonNexusPermissions.IssuePriorities.Edit, L("Permission:IssuePriorities.Edit"));
        issuePrioritiesPermission.AddChild(DaemonNexusPermissions.IssuePriorities.Delete, L("Permission:IssuePriorities.Delete"));

        var issueTypesPermission = myGroup.AddPermission(DaemonNexusPermissions.IssueTypes.Default, L("Permission:IssueTypes"));
        issueTypesPermission.AddChild(DaemonNexusPermissions.IssueTypes.Create, L("Permission:IssueTypes.Create"));
        issueTypesPermission.AddChild(DaemonNexusPermissions.IssueTypes.Edit, L("Permission:IssueTypes.Edit"));
        issueTypesPermission.AddChild(DaemonNexusPermissions.IssueTypes.Delete, L("Permission:IssueTypes.Delete"));

        var supportSettingsPermission = myGroup.AddPermission(DaemonNexusPermissions.SupportSettings.Default, L("Permission:SupportSettings"));
        supportSettingsPermission.AddChild(DaemonNexusPermissions.SupportSettings.Edit, L("Permission:SupportSettings.Edit"));

        var settingsPermission = myGroup.AddPermission(DaemonNexusPermissions.Settings.Default, L("Permission:Settings"));
        settingsPermission.AddChild(DaemonNexusPermissions.Settings.Edit, L("Permission:Settings.Edit"));

        var taxTemplatesPermission = myGroup.AddPermission(DaemonNexusPermissions.TaxTemplates.Default, L("Permission:TaxTemplates"));
        taxTemplatesPermission.AddChild(DaemonNexusPermissions.TaxTemplates.Create, L("Permission:TaxTemplates.Create"));
        taxTemplatesPermission.AddChild(DaemonNexusPermissions.TaxTemplates.Edit, L("Permission:TaxTemplates.Edit"));
        taxTemplatesPermission.AddChild(DaemonNexusPermissions.TaxTemplates.Delete, L("Permission:TaxTemplates.Delete"));

        var budgetsPermission = myGroup.AddPermission(DaemonNexusPermissions.Budgets.Default, L("Permission:Budgets"));
        budgetsPermission.AddChild(DaemonNexusPermissions.Budgets.Create, L("Permission:Budgets.Create"));
        budgetsPermission.AddChild(DaemonNexusPermissions.Budgets.Edit, L("Permission:Budgets.Edit"));
        budgetsPermission.AddChild(DaemonNexusPermissions.Budgets.Delete, L("Permission:Budgets.Delete"));
        budgetsPermission.AddChild(DaemonNexusPermissions.Budgets.Submit, L("Permission:Budgets.Submit"));
        budgetsPermission.AddChild(DaemonNexusPermissions.Budgets.Cancel, L("Permission:Budgets.Cancel"));

        var qiPermission = myGroup.AddPermission(DaemonNexusPermissions.QualityInspections.Default, L("Permission:QualityInspections"));
        qiPermission.AddChild(DaemonNexusPermissions.QualityInspections.Create, L("Permission:QualityInspections.Create"));
        qiPermission.AddChild(DaemonNexusPermissions.QualityInspections.Edit, L("Permission:QualityInspections.Edit"));
        qiPermission.AddChild(DaemonNexusPermissions.QualityInspections.Delete, L("Permission:QualityInspections.Delete"));
        qiPermission.AddChild(DaemonNexusPermissions.QualityInspections.Submit, L("Permission:QualityInspections.Submit"));

        var srPermission = myGroup.AddPermission(DaemonNexusPermissions.StockReconciliations.Default, L("Permission:StockReconciliations"));
        srPermission.AddChild(DaemonNexusPermissions.StockReconciliations.Create, L("Permission:StockReconciliations.Create"));
        srPermission.AddChild(DaemonNexusPermissions.StockReconciliations.Edit, L("Permission:StockReconciliations.Edit"));
        srPermission.AddChild(DaemonNexusPermissions.StockReconciliations.Delete, L("Permission:StockReconciliations.Delete"));
        srPermission.AddChild(DaemonNexusPermissions.StockReconciliations.Submit, L("Permission:StockReconciliations.Submit"));
        srPermission.AddChild(DaemonNexusPermissions.StockReconciliations.Cancel, L("Permission:StockReconciliations.Cancel"));

        var lcvPermission = myGroup.AddPermission(DaemonNexusPermissions.LandedCostVouchers.Default, L("Permission:LandedCostVouchers"));
        lcvPermission.AddChild(DaemonNexusPermissions.LandedCostVouchers.Create, L("Permission:LandedCostVouchers.Create"));
        lcvPermission.AddChild(DaemonNexusPermissions.LandedCostVouchers.Edit, L("Permission:LandedCostVouchers.Edit"));
        lcvPermission.AddChild(DaemonNexusPermissions.LandedCostVouchers.Delete, L("Permission:LandedCostVouchers.Delete"));
        lcvPermission.AddChild(DaemonNexusPermissions.LandedCostVouchers.Submit, L("Permission:LandedCostVouchers.Submit"));
        lcvPermission.AddChild(DaemonNexusPermissions.LandedCostVouchers.Cancel, L("Permission:LandedCostVouchers.Cancel"));

        var shareManagementPermission = myGroup.AddPermission(DaemonNexusPermissions.ShareManagement.Default, L("Permission:ShareManagement"));
        shareManagementPermission.AddChild(DaemonNexusPermissions.ShareManagement.Create, L("Permission:ShareManagement.Create"));
        shareManagementPermission.AddChild(DaemonNexusPermissions.ShareManagement.Edit, L("Permission:ShareManagement.Edit"));
        shareManagementPermission.AddChild(DaemonNexusPermissions.ShareManagement.Delete, L("Permission:ShareManagement.Delete"));
        shareManagementPermission.AddChild(DaemonNexusPermissions.ShareManagement.Submit, L("Permission:ShareManagement.Submit"));
        shareManagementPermission.AddChild(DaemonNexusPermissions.ShareManagement.Cancel, L("Permission:ShareManagement.Cancel"));

        var promoSchemePermission = myGroup.AddPermission(DaemonNexusPermissions.PromotionalSchemes.Default, L("Permission:PromotionalSchemes"));
        promoSchemePermission.AddChild(DaemonNexusPermissions.PromotionalSchemes.Create, L("Permission:PromotionalSchemes.Create"));
        promoSchemePermission.AddChild(DaemonNexusPermissions.PromotionalSchemes.Edit, L("Permission:PromotionalSchemes.Edit"));
        promoSchemePermission.AddChild(DaemonNexusPermissions.PromotionalSchemes.Delete, L("Permission:PromotionalSchemes.Delete"));

        var loyaltyPermission = myGroup.AddPermission(DaemonNexusPermissions.LoyaltyPrograms.Default, L("Permission:LoyaltyPrograms"));
        loyaltyPermission.AddChild(DaemonNexusPermissions.LoyaltyPrograms.Create, L("Permission:LoyaltyPrograms.Create"));
        loyaltyPermission.AddChild(DaemonNexusPermissions.LoyaltyPrograms.Edit, L("Permission:LoyaltyPrograms.Edit"));
        loyaltyPermission.AddChild(DaemonNexusPermissions.LoyaltyPrograms.Delete, L("Permission:LoyaltyPrograms.Delete"));

        var scorecardPermission = myGroup.AddPermission(DaemonNexusPermissions.SupplierScorecards.Default, L("Permission:SupplierScorecards"));
        scorecardPermission.AddChild(DaemonNexusPermissions.SupplierScorecards.Create, L("Permission:SupplierScorecards.Create"));
        scorecardPermission.AddChild(DaemonNexusPermissions.SupplierScorecards.Edit, L("Permission:SupplierScorecards.Edit"));
        scorecardPermission.AddChild(DaemonNexusPermissions.SupplierScorecards.Delete, L("Permission:SupplierScorecards.Delete"));

        var shippingPermission = myGroup.AddPermission(DaemonNexusPermissions.ShippingRules.Default, L("Permission:ShippingRules"));
        shippingPermission.AddChild(DaemonNexusPermissions.ShippingRules.Create, L("Permission:ShippingRules.Create"));
        shippingPermission.AddChild(DaemonNexusPermissions.ShippingRules.Edit, L("Permission:ShippingRules.Edit"));
        shippingPermission.AddChild(DaemonNexusPermissions.ShippingRules.Delete, L("Permission:ShippingRules.Delete"));

        var spPermission = myGroup.AddPermission(DaemonNexusPermissions.SalesPersons.Default, L("Permission:SalesPersons"));
        spPermission.AddChild(DaemonNexusPermissions.SalesPersons.Create, L("Permission:SalesPersons.Create"));
        spPermission.AddChild(DaemonNexusPermissions.SalesPersons.Edit, L("Permission:SalesPersons.Edit"));
        spPermission.AddChild(DaemonNexusPermissions.SalesPersons.Delete, L("Permission:SalesPersons.Delete"));

        // Company Restrictions — manager-level only (per ERPNext PR #57383: permlevel 1)
        var crPermission = myGroup.AddPermission(DaemonNexusPermissions.CompanyRestrictions.Default, L("Permission:CompanyRestrictions"));
        crPermission.AddChild(DaemonNexusPermissions.CompanyRestrictions.Manage, L("Permission:CompanyRestrictions.Manage"));

        // Sales Partners
        var salesPartnerPermission = myGroup.AddPermission(DaemonNexusPermissions.SalesPartners.Default, L("Permission:SalesPartners"));
        salesPartnerPermission.AddChild(DaemonNexusPermissions.SalesPartners.Create, L("Permission:SalesPartners.Create"));
        salesPartnerPermission.AddChild(DaemonNexusPermissions.SalesPartners.Edit, L("Permission:SalesPartners.Edit"));
        salesPartnerPermission.AddChild(DaemonNexusPermissions.SalesPartners.Delete, L("Permission:SalesPartners.Delete"));

        // Warranty Claims
        var warrantyPermission = myGroup.AddPermission(DaemonNexusPermissions.WarrantyClaims.Default, L("Permission:WarrantyClaims"));
        warrantyPermission.AddChild(DaemonNexusPermissions.WarrantyClaims.Create, L("Permission:WarrantyClaims.Create"));
        warrantyPermission.AddChild(DaemonNexusPermissions.WarrantyClaims.Edit, L("Permission:WarrantyClaims.Edit"));
        warrantyPermission.AddChild(DaemonNexusPermissions.WarrantyClaims.Delete, L("Permission:WarrantyClaims.Delete"));
        warrantyPermission.AddChild(DaemonNexusPermissions.WarrantyClaims.StartWork, L("Permission:WarrantyClaims.StartWork"));
        warrantyPermission.AddChild(DaemonNexusPermissions.WarrantyClaims.Close, L("Permission:WarrantyClaims.Close"));
        warrantyPermission.AddChild(DaemonNexusPermissions.WarrantyClaims.Reopen, L("Permission:WarrantyClaims.Reopen"));
        warrantyPermission.AddChild(DaemonNexusPermissions.WarrantyClaims.Cancel, L("Permission:WarrantyClaims.Cancel"));

        // Maintenance Schedules
        var schedulePermission = myGroup.AddPermission(DaemonNexusPermissions.MaintenanceSchedules.Default, L("Permission:MaintenanceSchedules"));
        schedulePermission.AddChild(DaemonNexusPermissions.MaintenanceSchedules.Create, L("Permission:MaintenanceSchedules.Create"));
        schedulePermission.AddChild(DaemonNexusPermissions.MaintenanceSchedules.Edit, L("Permission:MaintenanceSchedules.Edit"));
        schedulePermission.AddChild(DaemonNexusPermissions.MaintenanceSchedules.Delete, L("Permission:MaintenanceSchedules.Delete"));
        schedulePermission.AddChild(DaemonNexusPermissions.MaintenanceSchedules.Submit, L("Permission:MaintenanceSchedules.Submit"));

        // Maintenance Visits
        var visitPermission = myGroup.AddPermission(DaemonNexusPermissions.MaintenanceVisits.Default, L("Permission:MaintenanceVisits"));
        visitPermission.AddChild(DaemonNexusPermissions.MaintenanceVisits.Create, L("Permission:MaintenanceVisits.Create"));
        visitPermission.AddChild(DaemonNexusPermissions.MaintenanceVisits.Edit, L("Permission:MaintenanceVisits.Edit"));
        visitPermission.AddChild(DaemonNexusPermissions.MaintenanceVisits.Delete, L("Permission:MaintenanceVisits.Delete"));
        visitPermission.AddChild(DaemonNexusPermissions.MaintenanceVisits.Submit, L("Permission:MaintenanceVisits.Submit"));

        // Warehouse Accounts
        var warehouseAccountPermission = myGroup.AddPermission(DaemonNexusPermissions.WarehouseAccounts.Default, L("Permission:WarehouseAccounts"));
        warehouseAccountPermission.AddChild(DaemonNexusPermissions.WarehouseAccounts.Create, L("Permission:WarehouseAccounts.Create"));
        warehouseAccountPermission.AddChild(DaemonNexusPermissions.WarehouseAccounts.Edit, L("Permission:WarehouseAccounts.Edit"));
        warehouseAccountPermission.AddChild(DaemonNexusPermissions.WarehouseAccounts.Delete, L("Permission:WarehouseAccounts.Delete"));

        // Bank Guarantees
        var bgPermission = myGroup.AddPermission(DaemonNexusPermissions.BankGuarantees.Default, L("Permission:BankGuarantees"));
        bgPermission.AddChild(DaemonNexusPermissions.BankGuarantees.Create, L("Permission:BankGuarantees.Create"));
        bgPermission.AddChild(DaemonNexusPermissions.BankGuarantees.Edit, L("Permission:BankGuarantees.Edit"));
        bgPermission.AddChild(DaemonNexusPermissions.BankGuarantees.Delete, L("Permission:BankGuarantees.Delete"));
        bgPermission.AddChild(DaemonNexusPermissions.BankGuarantees.Submit, L("Permission:BankGuarantees.Submit"));
        bgPermission.AddChild(DaemonNexusPermissions.BankGuarantees.Cancel, L("Permission:BankGuarantees.Cancel"));

        // Customs Tariff Numbers
        var ctnPermission = myGroup.AddPermission(DaemonNexusPermissions.CustomsTariffNumbers.Default, L("Permission:CustomsTariffNumbers"));
        ctnPermission.AddChild(DaemonNexusPermissions.CustomsTariffNumbers.Create, L("Permission:CustomsTariffNumbers.Create"));
        ctnPermission.AddChild(DaemonNexusPermissions.CustomsTariffNumbers.Edit, L("Permission:CustomsTariffNumbers.Edit"));
        ctnPermission.AddChild(DaemonNexusPermissions.CustomsTariffNumbers.Delete, L("Permission:CustomsTariffNumbers.Delete"));

        // Manufacturers
        var mfrPermission = myGroup.AddPermission(DaemonNexusPermissions.Manufacturers.Default, L("Permission:Manufacturers"));
        mfrPermission.AddChild(DaemonNexusPermissions.Manufacturers.Create, L("Permission:Manufacturers.Create"));
        mfrPermission.AddChild(DaemonNexusPermissions.Manufacturers.Edit, L("Permission:Manufacturers.Edit"));
        mfrPermission.AddChild(DaemonNexusPermissions.Manufacturers.Delete, L("Permission:Manufacturers.Delete"));

        // Item Manufacturers
        var imPermission = myGroup.AddPermission(DaemonNexusPermissions.ItemManufacturers.Default, L("Permission:ItemManufacturers"));
        imPermission.AddChild(DaemonNexusPermissions.ItemManufacturers.Create, L("Permission:ItemManufacturers.Create"));
        imPermission.AddChild(DaemonNexusPermissions.ItemManufacturers.Edit, L("Permission:ItemManufacturers.Edit"));
        imPermission.AddChild(DaemonNexusPermissions.ItemManufacturers.Delete, L("Permission:ItemManufacturers.Delete"));

        // Item Alternatives
        var iaPermission = myGroup.AddPermission(DaemonNexusPermissions.ItemAlternatives.Default, L("Permission:ItemAlternatives"));
        iaPermission.AddChild(DaemonNexusPermissions.ItemAlternatives.Create, L("Permission:ItemAlternatives.Create"));
        iaPermission.AddChild(DaemonNexusPermissions.ItemAlternatives.Edit, L("Permission:ItemAlternatives.Edit"));
        iaPermission.AddChild(DaemonNexusPermissions.ItemAlternatives.Delete, L("Permission:ItemAlternatives.Delete"));

        // Party Specific Items
        var psiPermission = myGroup.AddPermission(DaemonNexusPermissions.PartySpecificItems.Default, L("Permission:PartySpecificItems"));
        psiPermission.AddChild(DaemonNexusPermissions.PartySpecificItems.Create, L("Permission:PartySpecificItems.Create"));
        psiPermission.AddChild(DaemonNexusPermissions.PartySpecificItems.Edit, L("Permission:PartySpecificItems.Edit"));
        psiPermission.AddChild(DaemonNexusPermissions.PartySpecificItems.Delete, L("Permission:PartySpecificItems.Delete"));

        // Delivery Trips
        var dtPermission = myGroup.AddPermission(DaemonNexusPermissions.DeliveryTrips.Default, L("Permission:DeliveryTrips"));
        dtPermission.AddChild(DaemonNexusPermissions.DeliveryTrips.Create, L("Permission:DeliveryTrips.Create"));
        dtPermission.AddChild(DaemonNexusPermissions.DeliveryTrips.Edit, L("Permission:DeliveryTrips.Edit"));
        dtPermission.AddChild(DaemonNexusPermissions.DeliveryTrips.Delete, L("Permission:DeliveryTrips.Delete"));
        dtPermission.AddChild(DaemonNexusPermissions.DeliveryTrips.Schedule, L("Permission:DeliveryTrips.Schedule"));
        dtPermission.AddChild(DaemonNexusPermissions.DeliveryTrips.Transit, L("Permission:DeliveryTrips.Transit"));
        dtPermission.AddChild(DaemonNexusPermissions.DeliveryTrips.Complete, L("Permission:DeliveryTrips.Complete"));
        dtPermission.AddChild(DaemonNexusPermissions.DeliveryTrips.Cancel, L("Permission:DeliveryTrips.Cancel"));


        var amPermission = myGroup.AddPermission(DaemonNexusPermissions.AssetMaintenances.Default, L("Permission:AssetMaintenances"));
        amPermission.AddChild(DaemonNexusPermissions.AssetMaintenances.Create, L("Permission:AssetMaintenances.Create"));
        amPermission.AddChild(DaemonNexusPermissions.AssetMaintenances.Edit, L("Permission:AssetMaintenances.Edit"));
        amPermission.AddChild(DaemonNexusPermissions.AssetMaintenances.Delete, L("Permission:AssetMaintenances.Delete"));

        var amlPermission = myGroup.AddPermission(DaemonNexusPermissions.AssetMaintenanceLogs.Default, L("Permission:AssetMaintenanceLogs"));
        amlPermission.AddChild(DaemonNexusPermissions.AssetMaintenanceLogs.Create, L("Permission:AssetMaintenanceLogs.Create"));
        amlPermission.AddChild(DaemonNexusPermissions.AssetMaintenanceLogs.Edit, L("Permission:AssetMaintenanceLogs.Edit"));
        amlPermission.AddChild(DaemonNexusPermissions.AssetMaintenanceLogs.Delete, L("Permission:AssetMaintenanceLogs.Delete"));
        amlPermission.AddChild(DaemonNexusPermissions.AssetMaintenanceLogs.Complete, L("Permission:AssetMaintenanceLogs.Complete"));
        amlPermission.AddChild(DaemonNexusPermissions.AssetMaintenanceLogs.Cancel, L("Permission:AssetMaintenanceLogs.Cancel"));

        var qgPermission = myGroup.AddPermission(DaemonNexusPermissions.QualityGoals.Default, L("Permission:QualityGoals"));
        qgPermission.AddChild(DaemonNexusPermissions.QualityGoals.Create, L("Permission:QualityGoals.Create"));
        qgPermission.AddChild(DaemonNexusPermissions.QualityGoals.Edit, L("Permission:QualityGoals.Edit"));
        qgPermission.AddChild(DaemonNexusPermissions.QualityGoals.Delete, L("Permission:QualityGoals.Delete"));

        var qrPermission = myGroup.AddPermission(DaemonNexusPermissions.QualityReviews.Default, L("Permission:QualityReviews"));
        qrPermission.AddChild(DaemonNexusPermissions.QualityReviews.Create, L("Permission:QualityReviews.Create"));
        qrPermission.AddChild(DaemonNexusPermissions.QualityReviews.Edit, L("Permission:QualityReviews.Edit"));
        qrPermission.AddChild(DaemonNexusPermissions.QualityReviews.Delete, L("Permission:QualityReviews.Delete"));

        var qpPermission = myGroup.AddPermission(DaemonNexusPermissions.QualityProcedures.Default, L("Permission:QualityProcedures"));
        qpPermission.AddChild(DaemonNexusPermissions.QualityProcedures.Create, L("Permission:QualityProcedures.Create"));
        qpPermission.AddChild(DaemonNexusPermissions.QualityProcedures.Edit, L("Permission:QualityProcedures.Edit"));
        qpPermission.AddChild(DaemonNexusPermissions.QualityProcedures.Delete, L("Permission:QualityProcedures.Delete"));

        var qaPermission = myGroup.AddPermission(DaemonNexusPermissions.QualityActions.Default, L("Permission:QualityActions"));
        qaPermission.AddChild(DaemonNexusPermissions.QualityActions.Create, L("Permission:QualityActions.Create"));
        qaPermission.AddChild(DaemonNexusPermissions.QualityActions.Edit, L("Permission:QualityActions.Edit"));
        qaPermission.AddChild(DaemonNexusPermissions.QualityActions.Delete, L("Permission:QualityActions.Delete"));

        var ncPermission = myGroup.AddPermission(DaemonNexusPermissions.NonConformances.Default, L("Permission:NonConformances"));
        ncPermission.AddChild(DaemonNexusPermissions.NonConformances.Create, L("Permission:NonConformances.Create"));
        ncPermission.AddChild(DaemonNexusPermissions.NonConformances.Edit, L("Permission:NonConformances.Edit"));
        ncPermission.AddChild(DaemonNexusPermissions.NonConformances.Delete, L("Permission:NonConformances.Delete"));

        var qmPermission = myGroup.AddPermission(DaemonNexusPermissions.QualityMeetings.Default, L("Permission:QualityMeetings"));
        qmPermission.AddChild(DaemonNexusPermissions.QualityMeetings.Create, L("Permission:QualityMeetings.Create"));
        qmPermission.AddChild(DaemonNexusPermissions.QualityMeetings.Edit, L("Permission:QualityMeetings.Edit"));
        qmPermission.AddChild(DaemonNexusPermissions.QualityMeetings.Delete, L("Permission:QualityMeetings.Delete"));

        var qfPermission = myGroup.AddPermission(DaemonNexusPermissions.QualityFeedbacks.Default, L("Permission:QualityFeedbacks"));
        qfPermission.AddChild(DaemonNexusPermissions.QualityFeedbacks.Create, L("Permission:QualityFeedbacks.Create"));
        qfPermission.AddChild(DaemonNexusPermissions.QualityFeedbacks.Edit, L("Permission:QualityFeedbacks.Edit"));
        qfPermission.AddChild(DaemonNexusPermissions.QualityFeedbacks.Delete, L("Permission:QualityFeedbacks.Delete"));

        var acPermission = myGroup.AddPermission(DaemonNexusPermissions.AssetCategories.Default, L("Permission:AssetCategories"));
        acPermission.AddChild(DaemonNexusPermissions.AssetCategories.Create, L("Permission:AssetCategories.Create"));
        acPermission.AddChild(DaemonNexusPermissions.AssetCategories.Edit, L("Permission:AssetCategories.Edit"));
        acPermission.AddChild(DaemonNexusPermissions.AssetCategories.Delete, L("Permission:AssetCategories.Delete"));

        var locPermission = myGroup.AddPermission(DaemonNexusPermissions.Locations.Default, L("Permission:Locations"));
        locPermission.AddChild(DaemonNexusPermissions.Locations.Create, L("Permission:Locations.Create"));
        locPermission.AddChild(DaemonNexusPermissions.Locations.Edit, L("Permission:Locations.Edit"));
        locPermission.AddChild(DaemonNexusPermissions.Locations.Delete, L("Permission:Locations.Delete"));

        var vehiclePermission = myGroup.AddPermission(DaemonNexusPermissions.Vehicles.Default, L("Permission:Vehicles"));
        vehiclePermission.AddChild(DaemonNexusPermissions.Vehicles.Create, L("Permission:Vehicles.Create"));
        vehiclePermission.AddChild(DaemonNexusPermissions.Vehicles.Edit, L("Permission:Vehicles.Edit"));
        vehiclePermission.AddChild(DaemonNexusPermissions.Vehicles.Delete, L("Permission:Vehicles.Delete"));

        var driverPermission = myGroup.AddPermission(DaemonNexusPermissions.Drivers.Default, L("Permission:Drivers"));
        driverPermission.AddChild(DaemonNexusPermissions.Drivers.Create, L("Permission:Drivers.Create"));
        driverPermission.AddChild(DaemonNexusPermissions.Drivers.Edit, L("Permission:Drivers.Edit"));
        driverPermission.AddChild(DaemonNexusPermissions.Drivers.Delete, L("Permission:Drivers.Delete"));

        var licenseCategoryPermission = myGroup.AddPermission(DaemonNexusPermissions.DrivingLicenseCategories.Default, L("Permission:DrivingLicenseCategories"));
        licenseCategoryPermission.AddChild(DaemonNexusPermissions.DrivingLicenseCategories.Create, L("Permission:DrivingLicenseCategories.Create"));
        licenseCategoryPermission.AddChild(DaemonNexusPermissions.DrivingLicenseCategories.Edit, L("Permission:DrivingLicenseCategories.Edit"));
        licenseCategoryPermission.AddChild(DaemonNexusPermissions.DrivingLicenseCategories.Delete, L("Permission:DrivingLicenseCategories.Delete"));

        var movPermission = myGroup.AddPermission(DaemonNexusPermissions.AssetMovements.Default, L("Permission:AssetMovements"));
        movPermission.AddChild(DaemonNexusPermissions.AssetMovements.Create, L("Permission:AssetMovements.Create"));
        movPermission.AddChild(DaemonNexusPermissions.AssetMovements.Edit, L("Permission:AssetMovements.Edit"));
        movPermission.AddChild(DaemonNexusPermissions.AssetMovements.Delete, L("Permission:AssetMovements.Delete"));

        var arPermission = myGroup.AddPermission(DaemonNexusPermissions.AssetRepairs.Default, L("Permission:AssetRepairs"));
        arPermission.AddChild(DaemonNexusPermissions.AssetRepairs.Create, L("Permission:AssetRepairs.Create"));
        arPermission.AddChild(DaemonNexusPermissions.AssetRepairs.Edit, L("Permission:AssetRepairs.Edit"));
        arPermission.AddChild(DaemonNexusPermissions.AssetRepairs.Delete, L("Permission:AssetRepairs.Delete"));

        var capPermission = myGroup.AddPermission(DaemonNexusPermissions.AssetCapitalizations.Default, L("Permission:AssetCapitalizations"));
        capPermission.AddChild(DaemonNexusPermissions.AssetCapitalizations.Create, L("Permission:AssetCapitalizations.Create"));
        capPermission.AddChild(DaemonNexusPermissions.AssetCapitalizations.Edit, L("Permission:AssetCapitalizations.Edit"));
        capPermission.AddChild(DaemonNexusPermissions.AssetCapitalizations.Delete, L("Permission:AssetCapitalizations.Delete"));

        var avaPermission = myGroup.AddPermission(DaemonNexusPermissions.AssetValueAdjustments.Default, L("Permission:AssetValueAdjustments"));
        avaPermission.AddChild(DaemonNexusPermissions.AssetValueAdjustments.Create, L("Permission:AssetValueAdjustments.Create"));
        avaPermission.AddChild(DaemonNexusPermissions.AssetValueAdjustments.Edit, L("Permission:AssetValueAdjustments.Edit"));
        avaPermission.AddChild(DaemonNexusPermissions.AssetValueAdjustments.Delete, L("Permission:AssetValueAdjustments.Delete"));

        var termsPermission = myGroup.AddPermission(DaemonNexusPermissions.TermsAndConditions.Default, L("Permission:TermsAndConditions"));
        termsPermission.AddChild(DaemonNexusPermissions.TermsAndConditions.Create, L("Permission:TermsAndConditions.Create"));
        termsPermission.AddChild(DaemonNexusPermissions.TermsAndConditions.Edit, L("Permission:TermsAndConditions.Edit"));
        termsPermission.AddChild(DaemonNexusPermissions.TermsAndConditions.Delete, L("Permission:TermsAndConditions.Delete"));

        var oppLostReasonPermission = myGroup.AddPermission(DaemonNexusPermissions.OpportunityLostReasons.Default, L("Permission:OpportunityLostReasons"));
        oppLostReasonPermission.AddChild(DaemonNexusPermissions.OpportunityLostReasons.Create, L("Permission:OpportunityLostReasons.Create"));
        oppLostReasonPermission.AddChild(DaemonNexusPermissions.OpportunityLostReasons.Edit, L("Permission:OpportunityLostReasons.Edit"));
        oppLostReasonPermission.AddChild(DaemonNexusPermissions.OpportunityLostReasons.Delete, L("Permission:OpportunityLostReasons.Delete"));

        var employeeGroupPermission = myGroup.AddPermission(DaemonNexusPermissions.EmployeeGroups.Default, L("Permission:EmployeeGroups"));
        employeeGroupPermission.AddChild(DaemonNexusPermissions.EmployeeGroups.Create, L("Permission:EmployeeGroups.Create"));
        employeeGroupPermission.AddChild(DaemonNexusPermissions.EmployeeGroups.Edit, L("Permission:EmployeeGroups.Edit"));
        employeeGroupPermission.AddChild(DaemonNexusPermissions.EmployeeGroups.Delete, L("Permission:EmployeeGroups.Delete"));

        var customerGroupPermission = myGroup.AddPermission(DaemonNexusPermissions.CustomerGroups.Default, L("Permission:CustomerGroups"));
        customerGroupPermission.AddChild(DaemonNexusPermissions.CustomerGroups.Create, L("Permission:CustomerGroups.Create"));
        customerGroupPermission.AddChild(DaemonNexusPermissions.CustomerGroups.Edit, L("Permission:CustomerGroups.Edit"));
        customerGroupPermission.AddChild(DaemonNexusPermissions.CustomerGroups.Delete, L("Permission:CustomerGroups.Delete"));

        var supplierGroupPermission = myGroup.AddPermission(DaemonNexusPermissions.SupplierGroups.Default, L("Permission:SupplierGroups"));
        supplierGroupPermission.AddChild(DaemonNexusPermissions.SupplierGroups.Create, L("Permission:SupplierGroups.Create"));
        supplierGroupPermission.AddChild(DaemonNexusPermissions.SupplierGroups.Edit, L("Permission:SupplierGroups.Edit"));
        supplierGroupPermission.AddChild(DaemonNexusPermissions.SupplierGroups.Delete, L("Permission:SupplierGroups.Delete"));

        var territoryPermission = myGroup.AddPermission(DaemonNexusPermissions.Territories.Default, L("Permission:Territories"));
        territoryPermission.AddChild(DaemonNexusPermissions.Territories.Create, L("Permission:Territories.Create"));
        territoryPermission.AddChild(DaemonNexusPermissions.Territories.Edit, L("Permission:Territories.Edit"));
        territoryPermission.AddChild(DaemonNexusPermissions.Territories.Delete, L("Permission:Territories.Delete"));

        var activityCostPermission = myGroup.AddPermission(DaemonNexusPermissions.ActivityCosts.Default, L("Permission:ActivityCosts"));
        activityCostPermission.AddChild(DaemonNexusPermissions.ActivityCosts.Create, L("Permission:ActivityCosts.Create"));
        activityCostPermission.AddChild(DaemonNexusPermissions.ActivityCosts.Edit, L("Permission:ActivityCosts.Edit"));
        activityCostPermission.AddChild(DaemonNexusPermissions.ActivityCosts.Delete, L("Permission:ActivityCosts.Delete"));

        var taskTypePermission = myGroup.AddPermission(DaemonNexusPermissions.TaskTypes.Default, L("Permission:TaskTypes"));
        taskTypePermission.AddChild(DaemonNexusPermissions.TaskTypes.Create, L("Permission:TaskTypes.Create"));
        taskTypePermission.AddChild(DaemonNexusPermissions.TaskTypes.Edit, L("Permission:TaskTypes.Edit"));
        taskTypePermission.AddChild(DaemonNexusPermissions.TaskTypes.Delete, L("Permission:TaskTypes.Delete"));

        var plantFloorPermission = myGroup.AddPermission(DaemonNexusPermissions.PlantFloors.Default, L("Permission:PlantFloors"));
        plantFloorPermission.AddChild(DaemonNexusPermissions.PlantFloors.Create, L("Permission:PlantFloors.Create"));
        plantFloorPermission.AddChild(DaemonNexusPermissions.PlantFloors.Edit, L("Permission:PlantFloors.Edit"));
        plantFloorPermission.AddChild(DaemonNexusPermissions.PlantFloors.Delete, L("Permission:PlantFloors.Delete"));

        var quotationLostReasonPermission = myGroup.AddPermission(DaemonNexusPermissions.QuotationLostReasons.Default, L("Permission:QuotationLostReasons"));
        quotationLostReasonPermission.AddChild(DaemonNexusPermissions.QuotationLostReasons.Create, L("Permission:QuotationLostReasons.Create"));
        quotationLostReasonPermission.AddChild(DaemonNexusPermissions.QuotationLostReasons.Edit, L("Permission:QuotationLostReasons.Edit"));
        quotationLostReasonPermission.AddChild(DaemonNexusPermissions.QuotationLostReasons.Delete, L("Permission:QuotationLostReasons.Delete"));

        var qualityInspectionParameterGroupPermission = myGroup.AddPermission(DaemonNexusPermissions.QualityInspectionParameterGroups.Default, L("Permission:QualityInspectionParameterGroups"));
        qualityInspectionParameterGroupPermission.AddChild(DaemonNexusPermissions.QualityInspectionParameterGroups.Create, L("Permission:QualityInspectionParameterGroups.Create"));
        qualityInspectionParameterGroupPermission.AddChild(DaemonNexusPermissions.QualityInspectionParameterGroups.Edit, L("Permission:QualityInspectionParameterGroups.Edit"));
        qualityInspectionParameterGroupPermission.AddChild(DaemonNexusPermissions.QualityInspectionParameterGroups.Delete, L("Permission:QualityInspectionParameterGroups.Delete"));

        var shipmentParcelTemplatePermission = myGroup.AddPermission(DaemonNexusPermissions.ShipmentParcelTemplates.Default, L("Permission:ShipmentParcelTemplates"));
        shipmentParcelTemplatePermission.AddChild(DaemonNexusPermissions.ShipmentParcelTemplates.Create, L("Permission:ShipmentParcelTemplates.Create"));
        shipmentParcelTemplatePermission.AddChild(DaemonNexusPermissions.ShipmentParcelTemplates.Edit, L("Permission:ShipmentParcelTemplates.Edit"));
        shipmentParcelTemplatePermission.AddChild(DaemonNexusPermissions.ShipmentParcelTemplates.Delete, L("Permission:ShipmentParcelTemplates.Delete"));

        var itemLeadTimePermission = myGroup.AddPermission(DaemonNexusPermissions.ItemLeadTimes.Default, L("Permission:ItemLeadTimes"));
        itemLeadTimePermission.AddChild(DaemonNexusPermissions.ItemLeadTimes.Create, L("Permission:ItemLeadTimes.Create"));
        itemLeadTimePermission.AddChild(DaemonNexusPermissions.ItemLeadTimes.Edit, L("Permission:ItemLeadTimes.Edit"));
        itemLeadTimePermission.AddChild(DaemonNexusPermissions.ItemLeadTimes.Delete, L("Permission:ItemLeadTimes.Delete"));

        var projectUpdatePermission = myGroup.AddPermission(DaemonNexusPermissions.ProjectUpdates.Default, L("Permission:ProjectUpdates"));
        projectUpdatePermission.AddChild(DaemonNexusPermissions.ProjectUpdates.Create, L("Permission:ProjectUpdates.Create"));
        projectUpdatePermission.AddChild(DaemonNexusPermissions.ProjectUpdates.Edit, L("Permission:ProjectUpdates.Edit"));
        projectUpdatePermission.AddChild(DaemonNexusPermissions.ProjectUpdates.Delete, L("Permission:ProjectUpdates.Delete"));

        var bankAccountTypePermission = myGroup.AddPermission(DaemonNexusPermissions.BankAccountTypes.Default, L("Permission:BankAccountTypes"));
        bankAccountTypePermission.AddChild(DaemonNexusPermissions.BankAccountTypes.Create, L("Permission:BankAccountTypes.Create"));
        bankAccountTypePermission.AddChild(DaemonNexusPermissions.BankAccountTypes.Edit, L("Permission:BankAccountTypes.Edit"));
        bankAccountTypePermission.AddChild(DaemonNexusPermissions.BankAccountTypes.Delete, L("Permission:BankAccountTypes.Delete"));

        var bankAccountSubtypePermission = myGroup.AddPermission(DaemonNexusPermissions.BankAccountSubtypes.Default, L("Permission:BankAccountSubtypes"));
        bankAccountSubtypePermission.AddChild(DaemonNexusPermissions.BankAccountSubtypes.Create, L("Permission:BankAccountSubtypes.Create"));
        bankAccountSubtypePermission.AddChild(DaemonNexusPermissions.BankAccountSubtypes.Edit, L("Permission:BankAccountSubtypes.Edit"));
        bankAccountSubtypePermission.AddChild(DaemonNexusPermissions.BankAccountSubtypes.Delete, L("Permission:BankAccountSubtypes.Delete"));

        var salesPartnerTypePermission = myGroup.AddPermission(DaemonNexusPermissions.SalesPartnerTypes.Default, L("Permission:SalesPartnerTypes"));
        salesPartnerTypePermission.AddChild(DaemonNexusPermissions.SalesPartnerTypes.Create, L("Permission:SalesPartnerTypes.Create"));
        salesPartnerTypePermission.AddChild(DaemonNexusPermissions.SalesPartnerTypes.Edit, L("Permission:SalesPartnerTypes.Edit"));
        salesPartnerTypePermission.AddChild(DaemonNexusPermissions.SalesPartnerTypes.Delete, L("Permission:SalesPartnerTypes.Delete"));

        var bankAccountBalancePermission = myGroup.AddPermission(DaemonNexusPermissions.BankAccountBalances.Default, L("Permission:BankAccountBalances"));
        bankAccountBalancePermission.AddChild(DaemonNexusPermissions.BankAccountBalances.Create, L("Permission:BankAccountBalances.Create"));
        bankAccountBalancePermission.AddChild(DaemonNexusPermissions.BankAccountBalances.Edit, L("Permission:BankAccountBalances.Edit"));
        bankAccountBalancePermission.AddChild(DaemonNexusPermissions.BankAccountBalances.Delete, L("Permission:BankAccountBalances.Delete"));

        var supplierScorecardVariablePermission = myGroup.AddPermission(DaemonNexusPermissions.SupplierScorecardVariables.Default, L("Permission:SupplierScorecardVariables"));
        supplierScorecardVariablePermission.AddChild(DaemonNexusPermissions.SupplierScorecardVariables.Create, L("Permission:SupplierScorecardVariables.Create"));
        supplierScorecardVariablePermission.AddChild(DaemonNexusPermissions.SupplierScorecardVariables.Edit, L("Permission:SupplierScorecardVariables.Edit"));
        supplierScorecardVariablePermission.AddChild(DaemonNexusPermissions.SupplierScorecardVariables.Delete, L("Permission:SupplierScorecardVariables.Delete"));

        var partyTypePermission = myGroup.AddPermission(DaemonNexusPermissions.PartyTypes.Default, L("Permission:PartyTypes"));
        partyTypePermission.AddChild(DaemonNexusPermissions.PartyTypes.Create, L("Permission:PartyTypes.Create"));
        partyTypePermission.AddChild(DaemonNexusPermissions.PartyTypes.Edit, L("Permission:PartyTypes.Edit"));
        partyTypePermission.AddChild(DaemonNexusPermissions.PartyTypes.Delete, L("Permission:PartyTypes.Delete"));

        var bankPermission = myGroup.AddPermission(DaemonNexusPermissions.Banks.Default, L("Permission:Banks"));
        bankPermission.AddChild(DaemonNexusPermissions.Banks.Create, L("Permission:Banks.Create"));
        bankPermission.AddChild(DaemonNexusPermissions.Banks.Edit, L("Permission:Banks.Edit"));
        bankPermission.AddChild(DaemonNexusPermissions.Banks.Delete, L("Permission:Banks.Delete"));

        var chequePrintTemplatePermission = myGroup.AddPermission(DaemonNexusPermissions.ChequePrintTemplates.Default, L("Permission:ChequePrintTemplates"));
        chequePrintTemplatePermission.AddChild(DaemonNexusPermissions.ChequePrintTemplates.Create, L("Permission:ChequePrintTemplates.Create"));
        chequePrintTemplatePermission.AddChild(DaemonNexusPermissions.ChequePrintTemplates.Edit, L("Permission:ChequePrintTemplates.Edit"));
        chequePrintTemplatePermission.AddChild(DaemonNexusPermissions.ChequePrintTemplates.Delete, L("Permission:ChequePrintTemplates.Delete"));

        var taxWithholdingGroupPermission = myGroup.AddPermission(DaemonNexusPermissions.TaxWithholdingGroups.Default, L("Permission:TaxWithholdingGroups"));
        taxWithholdingGroupPermission.AddChild(DaemonNexusPermissions.TaxWithholdingGroups.Create, L("Permission:TaxWithholdingGroups.Create"));
        taxWithholdingGroupPermission.AddChild(DaemonNexusPermissions.TaxWithholdingGroups.Edit, L("Permission:TaxWithholdingGroups.Edit"));
        taxWithholdingGroupPermission.AddChild(DaemonNexusPermissions.TaxWithholdingGroups.Delete, L("Permission:TaxWithholdingGroups.Delete"));

        var opportunityTypePermission = myGroup.AddPermission(DaemonNexusPermissions.OpportunityTypes.Default, L("Permission:OpportunityTypes"));
        opportunityTypePermission.AddChild(DaemonNexusPermissions.OpportunityTypes.Create, L("Permission:OpportunityTypes.Create"));
        opportunityTypePermission.AddChild(DaemonNexusPermissions.OpportunityTypes.Edit, L("Permission:OpportunityTypes.Edit"));
        opportunityTypePermission.AddChild(DaemonNexusPermissions.OpportunityTypes.Delete, L("Permission:OpportunityTypes.Delete"));

        var communicationMediaPermission = myGroup.AddPermission(DaemonNexusPermissions.CommunicationMedia.Default, L("Permission:CommunicationMedia"));
        communicationMediaPermission.AddChild(DaemonNexusPermissions.CommunicationMedia.Create, L("Permission:CommunicationMedia.Create"));
        communicationMediaPermission.AddChild(DaemonNexusPermissions.CommunicationMedia.Edit, L("Permission:CommunicationMedia.Edit"));
        communicationMediaPermission.AddChild(DaemonNexusPermissions.CommunicationMedia.Delete, L("Permission:CommunicationMedia.Delete"));

        var telephonyCallTypesPermission = myGroup.AddPermission(DaemonNexusPermissions.TelephonyCallTypes.Default, L("Permission:TelephonyCallTypes"));
        telephonyCallTypesPermission.AddChild(DaemonNexusPermissions.TelephonyCallTypes.Create, L("Permission:TelephonyCallTypes.Create"));
        telephonyCallTypesPermission.AddChild(DaemonNexusPermissions.TelephonyCallTypes.Edit, L("Permission:TelephonyCallTypes.Edit"));
        telephonyCallTypesPermission.AddChild(DaemonNexusPermissions.TelephonyCallTypes.Delete, L("Permission:TelephonyCallTypes.Delete"));

        var callLogsPermission = myGroup.AddPermission(DaemonNexusPermissions.CallLogs.Default, L("Permission:CallLogs"));
        callLogsPermission.AddChild(DaemonNexusPermissions.CallLogs.Create, L("Permission:CallLogs.Create"));
        callLogsPermission.AddChild(DaemonNexusPermissions.CallLogs.Edit, L("Permission:CallLogs.Edit"));
        callLogsPermission.AddChild(DaemonNexusPermissions.CallLogs.Delete, L("Permission:CallLogs.Delete"));

        var incomingCallSettingsPermission = myGroup.AddPermission(DaemonNexusPermissions.IncomingCallSettings.Default, L("Permission:IncomingCallSettings"));
        incomingCallSettingsPermission.AddChild(DaemonNexusPermissions.IncomingCallSettings.Edit, L("Permission:IncomingCallSettings.Edit"));

        var codeListsPermission = myGroup.AddPermission(DaemonNexusPermissions.CodeLists.Default, L("Permission:CodeLists"));
        codeListsPermission.AddChild(DaemonNexusPermissions.CodeLists.Create, L("Permission:CodeLists.Create"));
        codeListsPermission.AddChild(DaemonNexusPermissions.CodeLists.Edit, L("Permission:CodeLists.Edit"));
        codeListsPermission.AddChild(DaemonNexusPermissions.CodeLists.Delete, L("Permission:CodeLists.Delete"));

        var commonCodesPermission = myGroup.AddPermission(DaemonNexusPermissions.CommonCodes.Default, L("Permission:CommonCodes"));
        commonCodesPermission.AddChild(DaemonNexusPermissions.CommonCodes.Create, L("Permission:CommonCodes.Create"));
        commonCodesPermission.AddChild(DaemonNexusPermissions.CommonCodes.Edit, L("Permission:CommonCodes.Edit"));
        commonCodesPermission.AddChild(DaemonNexusPermissions.CommonCodes.Delete, L("Permission:CommonCodes.Delete"));

        var bulkTransactionLogsPermission = myGroup.AddPermission(DaemonNexusPermissions.BulkTransactionLogs.Default, L("Permission:BulkTransactionLogs"));
        bulkTransactionLogsPermission.AddChild(DaemonNexusPermissions.BulkTransactionLogs.Create, L("Permission:BulkTransactionLogs.Create"));
        bulkTransactionLogsPermission.AddChild(DaemonNexusPermissions.BulkTransactionLogs.Edit, L("Permission:BulkTransactionLogs.Edit"));
        bulkTransactionLogsPermission.AddChild(DaemonNexusPermissions.BulkTransactionLogs.Delete, L("Permission:BulkTransactionLogs.Delete"));

        var videosPermission = myGroup.AddPermission(DaemonNexusPermissions.Videos.Default, L("Permission:Videos"));
        videosPermission.AddChild(DaemonNexusPermissions.Videos.Create, L("Permission:Videos.Create"));
        videosPermission.AddChild(DaemonNexusPermissions.Videos.Edit, L("Permission:Videos.Edit"));
        videosPermission.AddChild(DaemonNexusPermissions.Videos.Delete, L("Permission:Videos.Delete"));

        var videoSettingsPermission = myGroup.AddPermission(DaemonNexusPermissions.VideoSettings.Default, L("Permission:VideoSettings"));
        videoSettingsPermission.AddChild(DaemonNexusPermissions.VideoSettings.Edit, L("Permission:VideoSettings.Edit"));

        var crmSettingsPermission = myGroup.AddPermission(DaemonNexusPermissions.CrmSettings.Default, L("Permission:CrmSettings"));
        crmSettingsPermission.AddChild(DaemonNexusPermissions.CrmSettings.Edit, L("Permission:CrmSettings.Edit"));

        var subscriptionsPermission = myGroup.AddPermission(DaemonNexusPermissions.Subscriptions.Default, L("Permission:Subscriptions"));
        subscriptionsPermission.AddChild(DaemonNexusPermissions.Subscriptions.Create, L("Permission:Subscriptions.Create"));
        subscriptionsPermission.AddChild(DaemonNexusPermissions.Subscriptions.Edit, L("Permission:Subscriptions.Edit"));
        subscriptionsPermission.AddChild(DaemonNexusPermissions.Subscriptions.Delete, L("Permission:Subscriptions.Delete"));
        subscriptionsPermission.AddChild(DaemonNexusPermissions.Subscriptions.Cancel, L("Permission:Subscriptions.Cancel"));

        var subscriptionSettingsPermission = myGroup.AddPermission(DaemonNexusPermissions.SubscriptionSettings.Default, L("Permission:SubscriptionSettings"));
        subscriptionSettingsPermission.AddChild(DaemonNexusPermissions.SubscriptionSettings.Edit, L("Permission:SubscriptionSettings.Edit"));

        var accountsSettingsPermission = myGroup.AddPermission(DaemonNexusPermissions.AccountsSettings.Default, L("Permission:AccountsSettings"));
        accountsSettingsPermission.AddChild(DaemonNexusPermissions.AccountsSettings.Edit, L("Permission:AccountsSettings.Edit"));

        var currencyExchangeSettingsPermission = myGroup.AddPermission(DaemonNexusPermissions.CurrencyExchangeSettings.Default, L("Permission:CurrencyExchangeSettings"));
        currencyExchangeSettingsPermission.AddChild(DaemonNexusPermissions.CurrencyExchangeSettings.Edit, L("Permission:CurrencyExchangeSettings.Edit"));

        var cashierClosingsPermission = myGroup.AddPermission(DaemonNexusPermissions.CashierClosings.Default, L("Permission:CashierClosings"));
        cashierClosingsPermission.AddChild(DaemonNexusPermissions.CashierClosings.Create, L("Permission:CashierClosings.Create"));
        cashierClosingsPermission.AddChild(DaemonNexusPermissions.CashierClosings.Edit, L("Permission:CashierClosings.Edit"));
        cashierClosingsPermission.AddChild(DaemonNexusPermissions.CashierClosings.Delete, L("Permission:CashierClosings.Delete"));
        cashierClosingsPermission.AddChild(DaemonNexusPermissions.CashierClosings.Submit, L("Permission:CashierClosings.Submit"));

        var processDeferredAccountingsPermission = myGroup.AddPermission(DaemonNexusPermissions.ProcessDeferredAccountings.Default, L("Permission:ProcessDeferredAccountings"));
        processDeferredAccountingsPermission.AddChild(DaemonNexusPermissions.ProcessDeferredAccountings.Create, L("Permission:ProcessDeferredAccountings.Create"));
        processDeferredAccountingsPermission.AddChild(DaemonNexusPermissions.ProcessDeferredAccountings.Edit, L("Permission:ProcessDeferredAccountings.Edit"));
        processDeferredAccountingsPermission.AddChild(DaemonNexusPermissions.ProcessDeferredAccountings.Delete, L("Permission:ProcessDeferredAccountings.Delete"));
        processDeferredAccountingsPermission.AddChild(DaemonNexusPermissions.ProcessDeferredAccountings.Submit, L("Permission:ProcessDeferredAccountings.Submit"));
        processDeferredAccountingsPermission.AddChild(DaemonNexusPermissions.ProcessDeferredAccountings.Cancel, L("Permission:ProcessDeferredAccountings.Cancel"));

        var bisectPermission = myGroup.AddPermission(DaemonNexusPermissions.BisectAccountingStatements.Default, L("Permission:BisectAccountingStatements"));
        bisectPermission.AddChild(DaemonNexusPermissions.BisectAccountingStatements.Create, L("Permission:BisectAccountingStatements.Create"));
        bisectPermission.AddChild(DaemonNexusPermissions.BisectAccountingStatements.Delete, L("Permission:BisectAccountingStatements.Delete"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<DaemonNexusResource>(name);
    }
}
