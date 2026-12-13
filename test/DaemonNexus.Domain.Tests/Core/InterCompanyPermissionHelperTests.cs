using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using DaemonNexus.Core;
using NSubstitute;
using Shouldly;
using Xunit;

namespace DaemonNexus.Domain.Tests.Core;

public class InterCompanyPermissionHelperTests
{
    [Fact]
    public async Task GetCounterpartPermissionsAsync_NullAuthService_DefaultsToAllowed()
    {
        var (canView, canCreate) = await InterCompanyPermissionHelper.GetCounterpartPermissionsAsync(
            null, "DaemonNexus.SalesInvoices", "DaemonNexus.SalesInvoices.Create");

        canView.ShouldBeTrue();
        canCreate.ShouldBeTrue();
    }

    [Fact]
    public async Task GetCounterpartPermissionsAsync_HonorsCounterpartViewAndCreateGrants()
    {
        var authService = Substitute.For<IAuthorizationService>();
        authService.AuthorizeAsync(Arg.Any<ClaimsPrincipal>(), Arg.Any<object?>(), "DaemonNexus.SalesInvoices")
            .Returns(AuthorizationResult.Failed());
        authService.AuthorizeAsync(Arg.Any<ClaimsPrincipal>(), Arg.Any<object?>(), "DaemonNexus.SalesInvoices.Create")
            .Returns(AuthorizationResult.Success());

        var (canView, canCreate) = await InterCompanyPermissionHelper.GetCounterpartPermissionsAsync(
            authService, "DaemonNexus.SalesInvoices", "DaemonNexus.SalesInvoices.Create");

        canView.ShouldBeFalse();
        canCreate.ShouldBeTrue();
    }
}
