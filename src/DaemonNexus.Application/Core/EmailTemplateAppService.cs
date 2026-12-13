using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using DaemonNexus.Core.Entities;
using DaemonNexus.Permissions;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace DaemonNexus.Core;

/// <summary>
/// Manages Email Templates — reusable templates for automated notifications.
/// Used by: dunning, auto-repeat, delivery dispatch, RFQ, payment reminders, PSOA.
/// Supports variable substitution via {{variable_name}} placeholders.
/// </summary>
[Authorize(DaemonNexusPermissions.AutomationRules.Default)]
public class EmailTemplateAppService : ApplicationService, IEmailTemplateAppService
{
    private readonly IRepository<EmailTemplate, Guid> _repository;

    public EmailTemplateAppService(IRepository<EmailTemplate, Guid> repository)
    {
        _repository = repository;
    }

    public async Task<EmailTemplateDto> GetAsync(Guid id)
    {
        var t = await _repository.GetAsync(id);
        return ObjectMapper.Map<EmailTemplate, EmailTemplateDto>(t);
    }

    public async Task<List<EmailTemplateDto>> GetListAsync(string? documentType = null)
    {
        var query = await _repository.GetQueryableAsync();
        if (!string.IsNullOrEmpty(documentType))
            query = query.Where(t => t.DocumentType == documentType);
        return query.OrderBy(t => t.Name).ToList().Select(ObjectMapper.Map<EmailTemplate, EmailTemplateDto>).ToList();
    }

    [Authorize(DaemonNexusPermissions.AutomationRules.Create)]
    public async Task<EmailTemplateDto> CreateAsync(CreateEmailTemplateDto input)
    {
        var template = new EmailTemplate(
            GuidGenerator.Create(),
            input.Name,
            input.Subject,
            input.Body,
            CurrentTenant.Id);

        template.DocumentType = input.DocumentType;
        await _repository.InsertAsync(template);
        return ObjectMapper.Map<EmailTemplate, EmailTemplateDto>(template);
    }

    [Authorize(DaemonNexusPermissions.AutomationRules.Edit)]
    public async Task<EmailTemplateDto> UpdateAsync(Guid id, UpdateEmailTemplateDto input)
    {
        var template = await _repository.GetAsync(id);
        template.Subject = input.Subject;
        template.Body = input.Body;
        template.DocumentType = input.DocumentType;
        await _repository.UpdateAsync(template);
        return ObjectMapper.Map<EmailTemplate, EmailTemplateDto>(template);
    }

    [Authorize(DaemonNexusPermissions.AutomationRules.Delete)]
    public async Task DeleteAsync(Guid id) => await _repository.DeleteAsync(id);

    /// <summary>
    /// Preview a rendered template with sample variables.
    /// Sanitizes rendered HTML body per ERPNext PR #62747/#69154 before client [innerHTML] display.
    /// </summary>
    public async Task<RenderedTemplateDto> PreviewAsync(Guid id, Dictionary<string, string> variables)
    {
        var template = await _repository.GetAsync(id);
        return new RenderedTemplateDto
        {
            Subject = template.RenderSubject(variables),
            Body = DomainServices.TransactionValidationService.SanitizeRichTextInput(template.RenderBody(variables))
        };
    }
}
