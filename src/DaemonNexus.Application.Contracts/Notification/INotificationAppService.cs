using System;
using System.Threading.Tasks;
using DaemonNexus.Notification.DTOs;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Notification;

public interface INotificationAppService : IApplicationService
{
    Task<NotificationSummaryDto> GetSummaryAsync();
    Task<PagedResultDto<AppNotificationDto>> GetListAsync(PagedAndSortedResultRequestDto input);
    Task MarkAsReadAsync(Guid id);
    Task MarkAllAsReadAsync();
}
