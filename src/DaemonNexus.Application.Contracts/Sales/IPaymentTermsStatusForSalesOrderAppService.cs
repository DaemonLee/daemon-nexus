using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface IPaymentTermsStatusForSalesOrderAppService : IApplicationService
{
    Task<PaymentTermsStatusForSalesOrderReportDto> GetReportAsync(PaymentTermsStatusForSalesOrderRequestDto input);
}
