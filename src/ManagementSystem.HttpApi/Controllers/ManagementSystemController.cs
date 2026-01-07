using ManagementSystem.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace ManagementSystem.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class ManagementSystemController : AbpControllerBase
{
    protected ManagementSystemController()
    {
        LocalizationResource = typeof(ManagementSystemResource);
    }
}
