using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DaemonNexus.Permissions;
using DaemonNexus.Settings;
using Volo.Abp;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;

namespace DaemonNexus.Settings;

/// <summary>
/// Exposes ERP settings (Stock, Selling, Buying, Manufacturing, Accounts)
/// via API for the Angular settings UI. Uses ABP's ISettingProvider for
/// Global → Tenant → User layering.
/// </summary>
[Authorize(DaemonNexusPermissions.Settings.Default)]
public class ErpSettingsAppService : ApplicationService, IErpSettingsAppService
{
    private readonly ISettingProvider _settingProvider;
    private readonly ISettingManager _settingManager;

    public ErpSettingsAppService(ISettingProvider settingProvider, ISettingManager settingManager)
    {
        _settingProvider = settingProvider;
        _settingManager = settingManager;
    }

    /// <summary>Get all settings for a given group (Stock, Selling, Buying, Manufacturing, Accounts, Global).</summary>
    public async Task<Dictionary<string, string>> GetGroupAsync(string group)
    {
        var keys = GetKeysForGroup(group);
        var result = new Dictionary<string, string>();
        foreach (var key in keys)
        {
            var value = await _settingProvider.GetOrNullAsync(key);
            result[key] = value ?? "";
        }
        return result;
    }

    /// <summary>Update multiple settings at once. Stores at Global level (tenant-scoped via ABP).</summary>
    [Authorize(DaemonNexusPermissions.Settings.Edit)]
    public async Task UpdateAsync(Dictionary<string, string> settings)
    {
        foreach (var (key, value) in settings)
        {
            await SetAsync(key, value);
        }
    }

    /// <summary>Get a single setting value.</summary>
    public async Task<string> GetAsync(string name)
    {
        return await _settingProvider.GetOrNullAsync(name) ?? "";
    }

    /// <summary>Set a single setting value.</summary>
    [Authorize(DaemonNexusPermissions.Settings.Edit)]
    public async Task SetAsync(string name, string value)
    {
        // Per ERPNext PR #59573 / commit f4cb14c720: cannot disable serial / batch tracking if items exist with serial/batch enabled
        if (name == DaemonNexusSettings.Stock.EnableSerialAndBatchNoForItem &&
            (string.Equals(value, "false", StringComparison.OrdinalIgnoreCase) || value == "0"))
        {
            var itemRepo = LazyServiceProvider.LazyGetRequiredService<IRepository<Inventory.Entities.Item, Guid>>();
            var itemQ = await itemRepo.GetQueryableAsync();
            var hasTrackedItems = itemQ.Any(i => i.HasSerialNo || i.HasBatchNo);
            if (hasTrackedItems)
            {
                throw new BusinessException(DaemonNexusDomainErrorCodes.ValidationFailed)
                    .WithData("detail", "Cannot disable Serial and Batch No for Item, as there are items with serial / batch enabled.");
            }
        }

        // Per ERPNext PR #59915 / commit 3d94050ade: Default Quotation Validity Days must be a whole number of days, 0 or more.
        if (name == DaemonNexusSettings.CRM.DefaultValidTill &&
            !string.IsNullOrWhiteSpace(value) &&
            (!int.TryParse(value, out var days) || days < 0))
        {
            throw new BusinessException(DaemonNexusDomainErrorCodes.ValidationFailed)
                .WithData("detail", "Default Quotation Validity Days must be a whole number of days, 0 or more.");
        }

        // Per ERPNext PR #62101 / commit c52fd92533: Cannot change default valuation method if active stock transactions exist for items without explicit valuation method
        if (name == DaemonNexusSettings.Stock.DefaultValuationMethod && !string.IsNullOrWhiteSpace(value))
        {
            var prev = await _settingProvider.GetOrNullAsync(name);
            if (!string.Equals(prev, value, StringComparison.OrdinalIgnoreCase))
            {
                var sleRepo = LazyServiceProvider.LazyGetRequiredService<IRepository<Inventory.Entities.StockLedgerEntry, Guid>>();
                var sleQ = await sleRepo.GetQueryableAsync();
                // Cancelled ledger entries are ignored (ERPNext PR #62101 / commit c52fd92533)
                var hasActiveSle = sleQ.Any(sle => !sle.IsCancelled);
                if (hasActiveSle)
                {
                    throw new BusinessException(DaemonNexusDomainErrorCodes.ValidationFailed)
                        .WithData("detail", "Default Valuation Method cannot be changed, as there are existing stock ledger entries for items with no valuation method set.");
                }
            }
        }

        var activityLogRepo = LazyServiceProvider.LazyGetRequiredService<IRepository<Core.Entities.DocumentActivityLog, Guid>>();
        var prevValue = await _settingProvider.GetOrNullAsync(name);
        await _settingManager.SetGlobalAsync(name, value);
        await activityLogRepo.InsertAsync(new Core.Entities.DocumentActivityLog(
            GuidGenerator.Create(), "Setting", Guid.Empty,
            "Updated", Guid.Empty,
            name, prevValue ?? "", value, CurrentUser.Id,
            $"Setting {name} updated to '{value}'", CurrentTenant.Id));
    }

    private static string[] GetKeysForGroup(string group) => group switch
    {
        "Stock" => [
            DaemonNexusSettings.Stock.DefaultValuationMethod,
            DaemonNexusSettings.Stock.AllowNegativeStock,
            DaemonNexusSettings.Stock.AutoInsertPriceListRate,
            DaemonNexusSettings.Stock.EnableStockReservation,
            DaemonNexusSettings.Stock.AutoReserveOnPurchase,
            DaemonNexusSettings.Stock.OverDeliveryReceiptAllowance,
            DaemonNexusSettings.Stock.StockFrozenUpToDays,
            DaemonNexusSettings.Stock.ActionIfQualityInspectionNotSubmitted,
            DaemonNexusSettings.Stock.ActionIfQualityInspectionRejected,
            DaemonNexusSettings.Stock.PickSerialAndBatchBasedOn,
            DaemonNexusSettings.Stock.ItemNamingBy,
            DaemonNexusSettings.Stock.EnableSerialAndBatchNoForItem,
            DaemonNexusSettings.Stock.AutoMapRawMaterialsToFinishedGoods,
            DaemonNexusSettings.Stock.AllowUomWithConversionRateDefinedInItem,
            DaemonNexusSettings.Stock.AutoCreateSerialAndBatchBundleForOutward,
            DaemonNexusSettings.Stock.AutoRepostIncorrectValuationEntries,
        ],
        "Selling" => [
            DaemonNexusSettings.Selling.DefaultPriceList,
            DaemonNexusSettings.Selling.SoRequired,
            DaemonNexusSettings.Selling.DnRequired,
            DaemonNexusSettings.Selling.AllowMultipleItems,
            DaemonNexusSettings.Selling.MaintainSameRate,
            DaemonNexusSettings.Selling.MaintainSameRateAction,
            DaemonNexusSettings.Selling.RoleToOverrideStopAction,
            DaemonNexusSettings.Selling.EditablePriceListRate,
            DaemonNexusSettings.Selling.ValidateSellingPrice,
            DaemonNexusSettings.Selling.BlanketOrderAllowance,
            DaemonNexusSettings.Selling.EnableDiscountAccounting,
            DaemonNexusSettings.Selling.AllowZeroQtyInQuotation,
            DaemonNexusSettings.Selling.FallbackToDefaultPriceList,
            DaemonNexusSettings.Selling.CustomerNamingBy,
            DaemonNexusSettings.Selling.CreditControllerRole,
            DaemonNexusSettings.Selling.AllowAgainstMultiplePurchaseOrders,
            DaemonNexusSettings.Selling.EnableProformaInvoice,
            DaemonNexusSettings.Selling.DefaultProformaPrintFormat,
            DaemonNexusSettings.Selling.ProformaEmailTemplate,
            DaemonNexusSettings.Selling.UseLegacyJsReactivity,
            DaemonNexusSettings.Selling.AllowDeliveryOfOverproducedQty,
            DaemonNexusSettings.Selling.HideTaxId,
            DaemonNexusSettings.Selling.LoadCustomerOverview,
        ],
        "Buying" => [
            DaemonNexusSettings.Buying.DefaultPriceList,
            DaemonNexusSettings.Buying.PoRequired,
            DaemonNexusSettings.Buying.PrRequired,
            DaemonNexusSettings.Buying.MaintainSameRate,
            DaemonNexusSettings.Buying.MaintainSameRateAction,
            DaemonNexusSettings.Buying.RoleToOverrideStopAction,
            DaemonNexusSettings.Buying.OverOrderAllowance,
            DaemonNexusSettings.Buying.BackflushSubcontractBasedOn,
            DaemonNexusSettings.Buying.BillForRejectedQty,
            DaemonNexusSettings.Buying.SetValuationRateForRejectedMaterials,
            DaemonNexusSettings.Buying.SupplierNamingBy,
            DaemonNexusSettings.Buying.OverTransferAllowance,
            DaemonNexusSettings.Buying.BlanketOrderAllowance,
            DaemonNexusSettings.Buying.AllowZeroQtyInSupplierQuotation,
            DaemonNexusSettings.Buying.AllowZeroQtyInRequestForQuotation,
            DaemonNexusSettings.Buying.UseTransactionDateExchangeRate,
            DaemonNexusSettings.Buying.LoadSupplierOverview,
        ],
        "Manufacturing" => [
            DaemonNexusSettings.Manufacturing.OverproductionPercentage,
            DaemonNexusSettings.Manufacturing.BackflushRawMaterialsBasedOn,
            DaemonNexusSettings.Manufacturing.MaterialConsumption,
            DaemonNexusSettings.Manufacturing.TransferExtraMaterialsPercentage,
            DaemonNexusSettings.Manufacturing.MinsBetweenOperations,
            DaemonNexusSettings.Manufacturing.CapacityPlanningForDays,
            DaemonNexusSettings.Manufacturing.MakeSerialBatchFromWorkOrder,
            DaemonNexusSettings.Manufacturing.UpdateBomCostsAutomatically,
            DaemonNexusSettings.Manufacturing.AllowOvertime,
            DaemonNexusSettings.Manufacturing.AllowProductionOnHolidays,
            DaemonNexusSettings.Manufacturing.DisableCapacityPlanning,
            DaemonNexusSettings.Manufacturing.JobCardExcessTransfer,
            DaemonNexusSettings.Manufacturing.EnforceTimeLogs,
            DaemonNexusSettings.Manufacturing.AddCorrectiveOpCostInFGValuation,
        ],
        "Accounts" => [
            DaemonNexusSettings.Accounts.OverBillingAllowance,
            DaemonNexusSettings.Accounts.EnableDiscountsAndMargin,
            DaemonNexusSettings.Accounts.RoundRowWiseTax,
            DaemonNexusSettings.Accounts.AutoCreateReversalEntry,
            DaemonNexusSettings.Accounts.BookDeferredEntriesBasedOn,
            DaemonNexusSettings.Accounts.BookStockExpenseGlEntries,
            DaemonNexusSettings.Accounts.RepostLimit,
            DaemonNexusSettings.Accounts.EnableOverdueBillingThreshold,
            DaemonNexusSettings.Accounts.OverdueBillingBypassRole,
            DaemonNexusSettings.Accounts.EnableCommonPartyAccounting,
        ],
        "Global" => [
            DaemonNexusSettings.Global.DefaultCurrency,
            DaemonNexusSettings.Global.DefaultCompany,
            DaemonNexusSettings.Global.Country,
            DaemonNexusSettings.Global.DisableRoundedTotal,
            DaemonNexusSettings.Global.DisableInWords,
            DaemonNexusSettings.Global.HideCurrencySymbol,
            DaemonNexusSettings.Global.UsePostingDateTimeForNamingDocuments,
        ],
        "CRM" => [
            DaemonNexusSettings.CRM.CloseOpportunityAfterDays,
            DaemonNexusSettings.CRM.AutoCreationOfContact,
            DaemonNexusSettings.CRM.CarryForwardCommunicationAndComments,
            DaemonNexusSettings.CRM.DefaultValidTill,
        ],
        _ => []
    };
}
