using System;
using System.Threading.Tasks;
using DaemonNexus.Shared;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace DaemonNexus.Sales;

public interface IQuotationAppService : IApplicationService
{
    Task<QuotationDto> GetAsync(Guid id);
    Task<PagedResultDto<QuotationDto>> GetListAsync(CompanyFilteredPagedRequestDto input);
    Task<QuotationDto> CreateAsync(CreateQuotationDto input);
    Task<QuotationDto> UpdateAsync(Guid id, CreateQuotationDto input);
    Task<QuotationDto> SubmitAsync(Guid id);
    Task<QuotationDto> CancelAsync(Guid id);
    Task<QuotationDto> MarkLostAsync(Guid id, MarkQuotationLostDto? input = null);
    Task<QuotationDto> AmendAsync(Guid id);
    Task<QuotationDto> CreateRevisionAsync(Guid id);
    Task<DaemonNexus.CRM.CompetitorDetailDto> CreateCompetitorAsync(DaemonNexus.CRM.AddCompetitorDetailDto input);
    Task DeleteCompetitorAsync(Guid competitorDetailId);
    Task<QuotationLostReasonDetailDto> CreateLostReasonAsync(AddQuotationLostReasonDetailDto input);
    Task DeleteLostReasonAsync(Guid quotationLostReasonDetailId);
}
