using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DaemonNexus.Core;
using DaemonNexus.Core.DomainServices;
using DaemonNexus.CRM;
using DaemonNexus.CRM.Entities;
using DaemonNexus.Inventory.Entities;
using DaemonNexus.Manufacturing;
using DaemonNexus.Manufacturing.DomainServices;
using DaemonNexus.Manufacturing.Entities;
using DaemonNexus.Purchasing.Entities;
using DaemonNexus.Sales.Entities;
using NSubstitute;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Xunit;

namespace DaemonNexus;

/// <summary>
/// Workflow guard parity tests ensuring non-Draft Master Production Schedules cannot be edited or deleted
/// and converted Prospects cannot be deleted.
/// </summary>
public class UpstreamBatch46ParityTests
{
    [Fact]
    public async Task MasterProductionSchedule_RejectsUpdateAndDeleteWhenNotDraft()
    {
        var companyId = Guid.NewGuid();
        var mpsId = Guid.NewGuid();
        var schedule = new MasterProductionSchedule(mpsId, companyId, "MPS-0001", DateTime.UtcNow.Date, DateTime.UtcNow.Date);
        schedule.SetItems(new[]
        {
            new MasterProductionScheduleItem(Guid.NewGuid(), mpsId, Guid.NewGuid(), "Widget", DateTime.UtcNow.Date.AddDays(5), 10m, 2)
        });
        schedule.Submit();
        schedule.Status.ShouldBe(DocumentStatus.Submitted);

        var repo = Substitute.For<IRepository<MasterProductionSchedule, Guid>>();
        repo.GetAsync(mpsId, includeDetails: true).Returns(Task.FromResult(schedule));
        repo.FindAsync(mpsId).Returns(Task.FromResult<MasterProductionSchedule?>(schedule));

        var bomRepo = Substitute.For<IRepository<BillOfMaterials, Guid>>();
        var appService = new MasterProductionScheduleAppService(
            repo,
            Substitute.For<IRepository<SalesOrder, Guid>>(),
            Substitute.For<IRepository<MaterialRequest, Guid>>(),
            Substitute.For<IRepository<ProductionPlan, Guid>>(),
            bomRepo,
            Substitute.For<IDocumentNumberGenerator>(),
            new MasterProductionScheduleService(Substitute.For<IRepository<Item, Guid>>(), bomRepo));

        var editEx = await Should.ThrowAsync<BusinessException>(() =>
            appService.UpdateAsync(mpsId, new UpdateMasterProductionScheduleDto
            {
                PostingDate = DateTime.UtcNow.Date,
                FromDate = DateTime.UtcNow.Date,
                Items = new List<MasterProductionScheduleItemDto>(),
            }));
        editEx.Code.ShouldBe(DaemonNexusDomainErrorCodes.InvalidStatusTransition);

        var deleteEx = await Should.ThrowAsync<BusinessException>(() => appService.DeleteAsync(mpsId));
        deleteEx.Code.ShouldBe(DaemonNexusDomainErrorCodes.InvalidStatusTransition);
        await repo.DidNotReceive().DeleteAsync(mpsId);
    }

    [Fact]
    public async Task Prospect_RejectsDeleteWhenAlreadyConvertedToCustomer()
    {
        var companyId = Guid.NewGuid();
        var prospectId = Guid.NewGuid();
        var prospect = new Prospect(prospectId, companyId, "Acme Prospect");
        prospect.ConvertToCustomer(Guid.NewGuid());
        prospect.IsConverted.ShouldBeTrue();

        var repo = Substitute.For<IRepository<Prospect, Guid>>();
        repo.FindAsync(prospectId).Returns(Task.FromResult<Prospect?>(prospect));

        var appService = new ProspectAppService(repo);

        var ex = await Should.ThrowAsync<BusinessException>(() => appService.DeleteAsync(prospectId));
        ex.Code.ShouldBe(DaemonNexusDomainErrorCodes.InvalidStatusTransition);
        await repo.DidNotReceive().DeleteAsync(Arg.Any<Prospect>());
    }
}
