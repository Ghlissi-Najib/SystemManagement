using ManagementSystem.Localization;
using Volo.Abp.Application.Services;

namespace ManagementSystem;

/* Inherit your application services from this class.
 */
public abstract class ManagementSystemAppService : ApplicationService
{
    protected ManagementSystemAppService()
    {
        LocalizationResource = typeof(ManagementSystemResource);
    }
}
