using Microsoft.Extensions.Localization;
using ManagementSystem.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace ManagementSystem;

[Dependency(ReplaceServices = true)]
public class ManagementSystemBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<ManagementSystemResource> _localizer;

    public ManagementSystemBrandingProvider(IStringLocalizer<ManagementSystemResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
