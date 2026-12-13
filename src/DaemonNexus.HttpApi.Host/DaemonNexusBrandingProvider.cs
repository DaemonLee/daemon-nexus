using Microsoft.Extensions.Localization;
using DaemonNexus.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace DaemonNexus;

[Dependency(ReplaceServices = true)]
public class DaemonNexusBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<DaemonNexusResource> _localizer;

    public DaemonNexusBrandingProvider(IStringLocalizer<DaemonNexusResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
