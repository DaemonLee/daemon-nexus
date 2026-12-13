using DaemonNexus.Localization;
using Volo.Abp.Application.Services;

namespace DaemonNexus;

/* Inherit your application services from this class.
 */
public abstract class DaemonNexusAppService : ApplicationService
{
    protected DaemonNexusAppService()
    {
        LocalizationResource = typeof(DaemonNexusResource);
    }
}
