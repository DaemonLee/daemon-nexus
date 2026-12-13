using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DaemonNexus.Core;
using DaemonNexus.Core.DomainServices;
using DaemonNexus.Inventory.Entities;
using DaemonNexus.Manufacturing.Entities;
using DaemonNexus.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace DaemonNexus.Manufacturing;

[Authorize(DaemonNexusPermissions.SalesForecasts.Default)]
public class SalesForecastAppService : ApplicationService, ISalesForecastAppService
{
    private readonly IRepository<SalesForecast, Guid> _repository;
    private readonly IRepository<Item, Guid> _itemRepository;
    private readonly IRepository<Warehouse, Guid> _warehouseRepository;
    private readonly IRepository<MasterProductionSchedule, Guid> _mpsRepository;
    private readonly IDocumentNumberGenerator _numberGenerator;

    public SalesForecastAppService(
        IRepository<SalesForecast, Guid> repository,
        IRepository<Item, Guid> itemRepository,
        IRepository<Warehouse, Guid> warehouseRepository,
        IRepository<MasterProductionSchedule, Guid> mpsRepository,
        IDocumentNumberGenerator numberGenerator)
    {
        _repository = repository;
        _itemRepository = itemRepository;
        _warehouseRepository = warehouseRepository;
        _mpsRepository = mpsRepository;
        _numberGenerator = numberGenerator;
    }

    public async Task<SalesForecastDto> GetAsync(Guid id)
    {
        var forecast = await _repository.GetAsync(id, includeDetails: true);
        return ToDto(forecast);
    }

    public async Task<PagedResultDto<SalesForecastDto>> GetListAsync(DaemonNexus.Shared.CompanyFilteredPagedRequestDto input)
    {
        var query = await _repository.GetQueryableAsync();
        if (input.CompanyId.HasValue)
            query = query.Where(f => f.CompanyId == input.CompanyId.Value);

        var totalCount = query.Count();
        var items = query.OrderByDescending(f => f.CreationTime).Skip(input.SkipCount).Take(input.MaxResultCount).ToList();
        return new PagedResultDto<SalesForecastDto>(totalCount, items.Select(ToDto).ToList());
    }

    [Authorize(DaemonNexusPermissions.SalesForecasts.Create)]
    public async Task<SalesForecastDto> CreateAsync(CreateSalesForecastDto input)
    {
        if (input.DemandNumber <= 0)
        {
            throw new BusinessException(DaemonNexusDomainErrorCodes.SalesForecastDemandNumberMustBeGreaterThanZero);
        }

        if (input.SelectedItemIds == null || input.SelectedItemIds.Count == 0)
        {
            throw new BusinessException(DaemonNexusDomainErrorCodes.DocumentMustHaveItems);
        }

        await ValidateParentWarehouseAsync(input.ParentWarehouseId, input.CompanyId);
        await ValidateStockItemsAsync(input.SelectedItemIds);

        var number = await _numberGenerator.GenerateAsync("SF", input.CompanyId);
        var forecast = new SalesForecast(GuidGenerator.Create(), input.CompanyId, number, input.FromDate, input.ParentWarehouseId, CurrentTenant.Id)
        {
            Frequency = input.Frequency,
            DemandNumber = input.DemandNumber,
        };
        forecast.SetSelectedItems(input.SelectedItemIds);
        await _repository.InsertAsync(forecast);

        var activityLogRepo = LazyServiceProvider.LazyGetRequiredService<IRepository<Core.Entities.DocumentActivityLog, Guid>>();
        await activityLogRepo.InsertAsync(new Core.Entities.DocumentActivityLog(
            GuidGenerator.Create(), "SalesForecast", forecast.Id,
            "Created", forecast.CompanyId,
            forecast.ForecastNumber, "Draft", "Draft", CurrentUser.Id,
            $"Sales forecast {forecast.ForecastNumber} created with {forecast.SelectedItems.Count} items", CurrentTenant.Id));

        return ToDto(forecast);
    }

    [Authorize(DaemonNexusPermissions.SalesForecasts.Edit)]
    public async Task<SalesForecastDto> UpdateAsync(Guid id, UpdateSalesForecastDto input)
    {
        var forecast = await _repository.GetAsync(id, includeDetails: true);
        if (forecast.Status != DocumentStatus.Draft)
        {
            throw new BusinessException(DaemonNexusDomainErrorCodes.InvalidStatusTransition);
        }

        if (input.DemandNumber <= 0)
        {
            throw new BusinessException(DaemonNexusDomainErrorCodes.SalesForecastDemandNumberMustBeGreaterThanZero);
        }

        if (input.SelectedItemIds == null || input.SelectedItemIds.Count == 0)
        {
            throw new BusinessException(DaemonNexusDomainErrorCodes.DocumentMustHaveItems);
        }

        var allStockItemIds = input.SelectedItemIds
            .Concat((input.Items ?? Enumerable.Empty<SalesForecastItemDto>()).Select(i => i.ItemId))
            .Distinct()
            .ToList();
        await ValidateParentWarehouseAsync(input.ParentWarehouseId, forecast.CompanyId);
        await ValidateStockItemsAsync(allStockItemIds);

        forecast.FromDate = input.FromDate;
        forecast.ParentWarehouseId = input.ParentWarehouseId;
        forecast.Frequency = input.Frequency;
        forecast.DemandNumber = input.DemandNumber;
        forecast.SetSelectedItems(input.SelectedItemIds);

        if (input.Items != null)
        {
            var updatedItems = new List<SalesForecastItem>(input.Items.Count);
            foreach (var row in input.Items)
            {
                if (row.DeliveryDate.Date < input.FromDate.Date)
                {
                    throw new BusinessException(DaemonNexusDomainErrorCodes.SalesForecastDeliveryDateBeforeFromDate);
                }
                if (row.DemandQty <= 0m)
                {
                    throw new BusinessException(DaemonNexusDomainErrorCodes.SalesForecastDemandQtyRequired);
                }

                updatedItems.Add(new SalesForecastItem(
                    row.Id != Guid.Empty ? row.Id : GuidGenerator.Create(),
                    forecast.Id,
                    row.ItemId,
                    string.IsNullOrWhiteSpace(row.ItemName) ? "Item" : row.ItemName,
                    string.IsNullOrWhiteSpace(row.Uom) ? "Unit" : row.Uom,
                    row.DeliveryDate,
                    row.DemandQty)
                {
                    WarehouseId = row.WarehouseId
                });
            }
            forecast.SetItems(updatedItems);
        }

        await _repository.UpdateAsync(forecast);

        var activityLogRepo = LazyServiceProvider.LazyGetRequiredService<IRepository<Core.Entities.DocumentActivityLog, Guid>>();
        await activityLogRepo.InsertAsync(new Core.Entities.DocumentActivityLog(
            GuidGenerator.Create(), "SalesForecast", forecast.Id,
            "Updated", forecast.CompanyId,
            forecast.ForecastNumber, "Draft", "Draft", CurrentUser.Id,
            $"Sales forecast {forecast.ForecastNumber} updated", CurrentTenant.Id));

        return ToDto(forecast);
    }

    [Authorize(DaemonNexusPermissions.SalesForecasts.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var forecast = await _repository.GetAsync(id);
        if (forecast.Status != DocumentStatus.Draft)
        {
            throw new BusinessException(DaemonNexusDomainErrorCodes.InvalidStatusTransition)
                .WithData("documentType", "SalesForecast")
                .WithData("status", forecast.Status.ToString());
        }
        await _repository.DeleteAsync(forecast);
    }

    /// <summary>Projects one demand row per selected item per period. Per ERPNext generate_demand().</summary>
    [Authorize(DaemonNexusPermissions.SalesForecasts.Edit)]
    public async Task<SalesForecastDto> GenerateDemandAsync(Guid id)
    {
        var forecast = await _repository.GetAsync(id, includeDetails: true);

        var itemIds = forecast.SelectedItems.Select(s => s.ItemId).ToList();
        var itemQuery = await _itemRepository.GetQueryableAsync();
        var itemDetails = itemQuery.Where(i => itemIds.Contains(i.Id))
            .ToDictionary(i => i.Id, i => (i.ItemName, i.Uom));

        forecast.GenerateDemand(itemDetails);
        await _repository.UpdateAsync(forecast);

        var activityLogRepo = LazyServiceProvider.LazyGetRequiredService<IRepository<Core.Entities.DocumentActivityLog, Guid>>();
        await activityLogRepo.InsertAsync(new Core.Entities.DocumentActivityLog(
            GuidGenerator.Create(), "SalesForecast", forecast.Id,
            "DemandGenerated", forecast.CompanyId,
            forecast.ForecastNumber, "Draft", "Draft", CurrentUser.Id,
            $"Demand generated for sales forecast {forecast.ForecastNumber} ({forecast.Items.Count} projected entries)", CurrentTenant.Id));

        return ToDto(forecast);
    }

    [Authorize(DaemonNexusPermissions.SalesForecasts.Submit)]
    public async Task<SalesForecastDto> SubmitAsync(Guid id)
    {
        var forecast = await _repository.GetAsync(id, includeDetails: true);
        forecast.Submit();
        await _repository.UpdateAsync(forecast);

        var activityLogRepo = LazyServiceProvider.LazyGetRequiredService<IRepository<Core.Entities.DocumentActivityLog, Guid>>();
        await activityLogRepo.InsertAsync(new Core.Entities.DocumentActivityLog(
            GuidGenerator.Create(), "SalesForecast", forecast.Id,
            "Submitted", forecast.CompanyId,
            forecast.ForecastNumber, "Draft", "Submitted", CurrentUser.Id,
            $"Sales forecast {forecast.ForecastNumber} submitted", CurrentTenant.Id));

        return ToDto(forecast);
    }

    [Authorize(DaemonNexusPermissions.SalesForecasts.Cancel)]
    public async Task<SalesForecastDto> CancelAsync(Guid id)
    {
        var forecast = await _repository.GetAsync(id, includeDetails: true);
        forecast.Cancel();
        await _repository.UpdateAsync(forecast);

        var activityLogRepo = LazyServiceProvider.LazyGetRequiredService<IRepository<Core.Entities.DocumentActivityLog, Guid>>();
        await activityLogRepo.InsertAsync(new Core.Entities.DocumentActivityLog(
            GuidGenerator.Create(), "SalesForecast", forecast.Id,
            "Cancelled", forecast.CompanyId,
            forecast.ForecastNumber, "Submitted", "Cancelled", CurrentUser.Id,
            $"Sales forecast {forecast.ForecastNumber} cancelled", CurrentTenant.Id));

        return ToDto(forecast);
    }

    /// <summary>Creates a Master Production Schedule from this forecast. Per ERPNext create_mps (get_mapped_doc).</summary>
    [Authorize(DaemonNexusPermissions.MasterProductionSchedules.Create)]
    public async Task<Guid> CreateMpsAsync(Guid id)
    {
        var forecast = await _repository.GetAsync(id, includeDetails: true);
        if (forecast.Status != DocumentStatus.Submitted)
            throw new BusinessException(DaemonNexusDomainErrorCodes.DocumentMustBeSubmittedForConversion);

        if (forecast.ForecastStatus != SalesForecastStatus.Planned)
            throw new BusinessException(DaemonNexusDomainErrorCodes.SalesForecastAlreadyUsedForMps);

        var mpsQuery = await _mpsRepository.GetQueryableAsync();
        if (mpsQuery.Any(m => m.SalesForecastId == forecast.Id))
            throw new BusinessException(DaemonNexusDomainErrorCodes.SalesForecastAlreadyUsedForMps);

        var number = await _numberGenerator.GenerateAsync("MPS", forecast.CompanyId);
        var mps = new MasterProductionSchedule(GuidGenerator.Create(), forecast.CompanyId, number,
            Clock.Now, forecast.FromDate, CurrentTenant.Id)
        {
            ParentWarehouseId = forecast.ParentWarehouseId,
            SalesForecastId = forecast.Id,
        };
        await _mpsRepository.InsertAsync(mps);

        forecast.MarkMpsGenerated();
        await _repository.UpdateAsync(forecast);

        return mps.Id;
    }

    private async Task ValidateParentWarehouseAsync(Guid warehouseId, Guid companyId)
    {
        var warehouse = await _warehouseRepository.FindAsync(warehouseId);
        if (warehouse == null || warehouse.CompanyId != companyId || !warehouse.IsGroup)
        {
            throw new BusinessException(DaemonNexusDomainErrorCodes.SalesForecastParentWarehouseInvalid)
                .WithData("warehouse", warehouse?.Name ?? warehouseId.ToString())
                .WithData("company", companyId);
        }
    }

    private async Task ValidateStockItemsAsync(IEnumerable<Guid> itemIds)
    {
        var ids = itemIds.Distinct().ToList();
        if (ids.Count == 0) return;

        var itemQuery = await _itemRepository.GetQueryableAsync();
        var nonStockItems = itemQuery
            .Where(i => ids.Contains(i.Id) && !i.MaintainStock)
            .Select(i => i.ItemName)
            .ToList();

        if (nonStockItems.Count > 0)
        {
            throw new BusinessException(DaemonNexusDomainErrorCodes.SalesForecastOnlyStockItemsAllowed)
                .WithData("items", string.Join(", ", nonStockItems));
        }
    }

    private SalesForecastDto ToDto(SalesForecast forecast)
    {
        var dto = ObjectMapper.Map<SalesForecast, SalesForecastDto>(forecast);
        dto.SelectedItemIds = forecast.SelectedItems.Select(s => s.ItemId).ToList();
        return dto;
    }
}
