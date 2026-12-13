using System;
using System.Linq;
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using DaemonNexus.Accounting;
using DaemonNexus.Inventory;
using DaemonNexus.Permissions;
using DaemonNexus.Sales;
using DaemonNexus.Tax;
using Shouldly;
using Xunit;

namespace DaemonNexus;

/// <summary>
/// Parity tests for Batch 48 authorization hardening across financial, tax, inventory reporting,
/// and statement email endpoints (replacing bare [Authorize] with granular DaemonNexusPermissions policies).
/// </summary>
public class UpstreamBatch48ParityTests
{
    [Fact]
    public void AuthHardening_FinancialAndTaxReportServicesRequireAccountsPermission()
    {
        AssertClassPolicy(typeof(StatementOfAccountsAppService), DaemonNexusPermissions.Accounts.Default);
        AssertClassPolicy(typeof(ProfitLossByCostCenterAppService), DaemonNexusPermissions.Accounts.Default);
        AssertClassPolicy(typeof(TaxSummaryReportAppService), DaemonNexusPermissions.Accounts.Default);
        AssertMethodPolicy(typeof(DocumentEmailAppService), nameof(DocumentEmailAppService.SendStatementEmailAsync), DaemonNexusPermissions.Accounts.Default);
    }

    [Fact]
    public void AuthHardening_PartyDashboardAndStockReportServicesRequireGranularPolicies()
    {
        AssertMethodPolicy(typeof(PartyDashboardAppService), nameof(PartyDashboardAppService.GetCustomerDashboardAsync), DaemonNexusPermissions.Customers.Default);
        AssertMethodPolicy(typeof(PartyDashboardAppService), nameof(PartyDashboardAppService.GetSupplierDashboardAsync), DaemonNexusPermissions.Suppliers.Default);

        AssertMethodPolicy(typeof(StockGlComparisonAppService), nameof(StockGlComparisonAppService.GetComparisonAsync), DaemonNexusPermissions.StockEntries.Default);
        AssertMethodPolicy(typeof(StockGlComparisonAppService), nameof(StockGlComparisonAppService.CreateGlRepostingEntriesAsync), DaemonNexusPermissions.StockEntries.Create);
        AssertClassPolicy(typeof(StockValuationSummaryAppService), DaemonNexusPermissions.StockEntries.Default);
    }

    private static void AssertClassPolicy(Type serviceType, string expectedPolicy)
    {
        var policies = serviceType
            .GetCustomAttributes<AuthorizeAttribute>(inherit: true)
            .Select(a => a.Policy)
            .ToList();
        policies.ShouldContain(expectedPolicy, $"{serviceType.Name} must require {expectedPolicy}");
    }

    private static void AssertMethodPolicy(Type serviceType, string methodName, string expectedPolicy)
    {
        var method = serviceType.GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance);
        method.ShouldNotBeNull($"Expected method {serviceType.Name}.{methodName}");

        var policies = method!.GetCustomAttributes<AuthorizeAttribute>(inherit: true)
            .Select(a => a.Policy)
            .ToList();
        policies.ShouldContain(expectedPolicy, $"{serviceType.Name}.{methodName} must require {expectedPolicy}");
    }
}
