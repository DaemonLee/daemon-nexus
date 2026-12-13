using DaemonNexus.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace DaemonNexus.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class DaemonNexusController : AbpControllerBase
{
    protected DaemonNexusController()
    {
        LocalizationResource = typeof(DaemonNexusResource);
    }
}
