using Volo.Abp.Settings;

namespace DaemonNexus.Settings;

public class DaemonNexusSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        // ═══════════ Stock Settings ═══════════
        context.Add(
            new SettingDefinition(DaemonNexusSettings.Stock.DefaultValuationMethod, "FIFO"),
            new SettingDefinition(DaemonNexusSettings.Stock.AllowNegativeStock, "false"),
            new SettingDefinition(DaemonNexusSettings.Stock.AutoInsertPriceListRate, "false"),
            new SettingDefinition(DaemonNexusSettings.Stock.UpdateExistingPriceListRate, "false"),
            new SettingDefinition(DaemonNexusSettings.Stock.UpdatePriceListBasedOn, "Rate"),
            new SettingDefinition(DaemonNexusSettings.Stock.EnableStockReservation, "false"),
            new SettingDefinition(DaemonNexusSettings.Stock.AutoReserveOnPurchase, "false"),
            new SettingDefinition(DaemonNexusSettings.Stock.OverDeliveryReceiptAllowance, "0"),
            new SettingDefinition(DaemonNexusSettings.Stock.StockFrozenUpToDays, "0"),
            new SettingDefinition(DaemonNexusSettings.Stock.ActionIfQualityInspectionNotSubmitted, "Stop"),
            new SettingDefinition(DaemonNexusSettings.Stock.ActionIfQualityInspectionRejected, "Stop"),
            new SettingDefinition(DaemonNexusSettings.Stock.AllowToMakeQualityInspectionAfterPurchaseOrDelivery, "false"),
            new SettingDefinition(DaemonNexusSettings.Stock.PickSerialAndBatchBasedOn, "FIFO"),
            new SettingDefinition(DaemonNexusSettings.Stock.ItemNamingBy, "Item Code"),
            new SettingDefinition(DaemonNexusSettings.Stock.EnableSerialAndBatchNoForItem, "true"),
            new SettingDefinition(DaemonNexusSettings.Stock.AutoMapRawMaterialsToFinishedGoods, "false"),
            new SettingDefinition(DaemonNexusSettings.Stock.AllowUomWithConversionRateDefinedInItem, "false"),
            new SettingDefinition(DaemonNexusSettings.Stock.AutoCreateSerialAndBatchBundleForOutward, "false"),
            new SettingDefinition(DaemonNexusSettings.Stock.DisableSerialNoAndBatchSelector, "false", isVisibleToClients: true),
            new SettingDefinition(DaemonNexusSettings.Stock.AutoRepostIncorrectValuationEntries, "false")
        );

        // ═══════════ Selling Settings ═══════════
        context.Add(
            new SettingDefinition(DaemonNexusSettings.Selling.SoRequired, "false"),
            new SettingDefinition(DaemonNexusSettings.Selling.DnRequired, "false"),
            new SettingDefinition(DaemonNexusSettings.Selling.AllowMultipleItems, "true"),
            new SettingDefinition(DaemonNexusSettings.Selling.MaintainSameRate, "false"),
            new SettingDefinition(DaemonNexusSettings.Selling.MaintainSameRateAction, "Stop"),
            new SettingDefinition(DaemonNexusSettings.Selling.RoleToOverrideStopAction, ""),
            new SettingDefinition(DaemonNexusSettings.Selling.EditablePriceListRate, "true"),
            new SettingDefinition(DaemonNexusSettings.Selling.ValidateSellingPrice, "false"),
            new SettingDefinition(DaemonNexusSettings.Selling.BlanketOrderAllowance, "0"),
            new SettingDefinition(DaemonNexusSettings.Selling.EnableDiscountAccounting, "false"),
            new SettingDefinition(DaemonNexusSettings.Selling.AllowZeroQtyInQuotation, "false"),
            new SettingDefinition(DaemonNexusSettings.Selling.FallbackToDefaultPriceList, "false"),
            new SettingDefinition(DaemonNexusSettings.Selling.CustomerNamingBy, "Customer Name"),
            new SettingDefinition(DaemonNexusSettings.Selling.CreditControllerRole, ""),
            new SettingDefinition(DaemonNexusSettings.Selling.AllowAgainstMultiplePurchaseOrders, "false"),
            new SettingDefinition(DaemonNexusSettings.Selling.EnableProformaInvoice, "false"),
            new SettingDefinition(DaemonNexusSettings.Selling.DefaultProformaPrintFormat, ""),
            new SettingDefinition(DaemonNexusSettings.Selling.ProformaEmailTemplate, ""),
            new SettingDefinition(DaemonNexusSettings.Selling.UseLegacyJsReactivity, "false"),
            new SettingDefinition(DaemonNexusSettings.Selling.AllowDeliveryOfOverproducedQty, "false"),
            new SettingDefinition(DaemonNexusSettings.Selling.AllowSalesOrderCreationForExpiredQuotation, "false"),
            new SettingDefinition(DaemonNexusSettings.Selling.SkipDeliveryNoteForServiceItems, "false"),
            new SettingDefinition(DaemonNexusSettings.Selling.HideTaxId, "false"),
            new SettingDefinition(DaemonNexusSettings.Selling.LoadCustomerOverview, "true")
        );

        // ═══════════ Buying Settings ═══════════
        context.Add(
            new SettingDefinition(DaemonNexusSettings.Buying.PoRequired, "false"),
            new SettingDefinition(DaemonNexusSettings.Buying.PrRequired, "false"),
            new SettingDefinition(DaemonNexusSettings.Buying.AllowMultipleItems, "true"),
            new SettingDefinition(DaemonNexusSettings.Buying.MaintainSameRate, "false"),
            new SettingDefinition(DaemonNexusSettings.Buying.MaintainSameRateAction, "Stop"),
            new SettingDefinition(DaemonNexusSettings.Buying.RoleToOverrideStopAction, ""),
            new SettingDefinition(DaemonNexusSettings.Buying.OverOrderAllowance, "0"),
            new SettingDefinition(DaemonNexusSettings.Buying.BackflushSubcontractBasedOn, "BOM"),
            new SettingDefinition(DaemonNexusSettings.Buying.BillForRejectedQty, "false"),
            new SettingDefinition(DaemonNexusSettings.Buying.SetValuationRateForRejectedMaterials, "false"),
            new SettingDefinition(DaemonNexusSettings.Buying.SupplierNamingBy, "Supplier Name"),
            new SettingDefinition(DaemonNexusSettings.Buying.OverTransferAllowance, "0"),
            new SettingDefinition(DaemonNexusSettings.Buying.BlanketOrderAllowance, "0"),
            new SettingDefinition(DaemonNexusSettings.Buying.AllowZeroQtyInSupplierQuotation, "false"),
            new SettingDefinition(DaemonNexusSettings.Buying.AllowZeroQtyInRequestForQuotation, "false"),
            new SettingDefinition(DaemonNexusSettings.Buying.UseTransactionDateExchangeRate, "false"),
            new SettingDefinition(DaemonNexusSettings.Buying.LoadSupplierOverview, "true")
        );

        // ═══════════ Manufacturing Settings ═══════════
        context.Add(
            new SettingDefinition(DaemonNexusSettings.Manufacturing.OverproductionPercentage, "5"),
            new SettingDefinition(DaemonNexusSettings.Manufacturing.BackflushRawMaterialsBasedOn, "BOM"),
            new SettingDefinition(DaemonNexusSettings.Manufacturing.MaterialConsumption, "false"),
            new SettingDefinition(DaemonNexusSettings.Manufacturing.TransferExtraMaterialsPercentage, "0"),
            new SettingDefinition(DaemonNexusSettings.Manufacturing.MinsBetweenOperations, "10"),
            new SettingDefinition(DaemonNexusSettings.Manufacturing.CapacityPlanningForDays, "30"),
            new SettingDefinition(DaemonNexusSettings.Manufacturing.MakeSerialBatchFromWorkOrder, "false"),
            new SettingDefinition(DaemonNexusSettings.Manufacturing.UpdateBomCostsAutomatically, "false"),
            new SettingDefinition(DaemonNexusSettings.Manufacturing.AllowOvertime, "false"),
            new SettingDefinition(DaemonNexusSettings.Manufacturing.AllowProductionOnHolidays, "false"),
            new SettingDefinition(DaemonNexusSettings.Manufacturing.DisableCapacityPlanning, "false"),
            new SettingDefinition(DaemonNexusSettings.Manufacturing.JobCardExcessTransfer, "false"),
            new SettingDefinition(DaemonNexusSettings.Manufacturing.EnforceTimeLogs, "false"),
            new SettingDefinition(DaemonNexusSettings.Manufacturing.AddCorrectiveOpCostInFGValuation, "false"),
            new SettingDefinition(DaemonNexusSettings.Manufacturing.AllowAlternativeFinishedGoods, "false")
        );

        // ═══════════ Accounts Settings ═══════════
        context.Add(
            new SettingDefinition(DaemonNexusSettings.Accounts.OverBillingAllowance, "0"),
            new SettingDefinition(DaemonNexusSettings.Accounts.EnableDiscountsAndMargin, "true"),
            new SettingDefinition(DaemonNexusSettings.Accounts.RoundRowWiseTax, "false"),
            new SettingDefinition(DaemonNexusSettings.Accounts.AutoCreateReversalEntry, "false"),
            new SettingDefinition(DaemonNexusSettings.Accounts.BookDeferredEntriesBasedOn, "Days"),
            new SettingDefinition(DaemonNexusSettings.Accounts.BookStockExpenseGlEntries, "false"),
            new SettingDefinition(DaemonNexusSettings.Accounts.RepostLimit, "100"),
            new SettingDefinition(DaemonNexusSettings.Accounts.EnableOverdueBillingThreshold, "false"),
            new SettingDefinition(DaemonNexusSettings.Accounts.OverdueBillingBypassRole, ""),
            new SettingDefinition(DaemonNexusSettings.Accounts.EnableCommonPartyAccounting, "false")
        );

        // ═══════════ Global Defaults ═══════════
        context.Add(
            new SettingDefinition(DaemonNexusSettings.Global.DefaultCurrency, "MYR"),
            new SettingDefinition(DaemonNexusSettings.Global.Country, "Malaysia"),
            new SettingDefinition(DaemonNexusSettings.Global.DisableRoundedTotal, "false"),
            new SettingDefinition(DaemonNexusSettings.Global.DisableInWords, "false"),
            new SettingDefinition(DaemonNexusSettings.Global.HideCurrencySymbol, "false"),
            new SettingDefinition(DaemonNexusSettings.Global.UsePostingDateTimeForNamingDocuments, "false")
        );

        // ═══════════ CRM Settings ═══════════
        context.Add(
            new SettingDefinition(DaemonNexusSettings.CRM.CloseOpportunityAfterDays, "15"),
            new SettingDefinition(DaemonNexusSettings.CRM.AutoCreationOfContact, "false"),
            new SettingDefinition(DaemonNexusSettings.CRM.CarryForwardCommunicationAndComments, "false"),
            new SettingDefinition(DaemonNexusSettings.CRM.DefaultValidTill, "0")
        );
    }
}
