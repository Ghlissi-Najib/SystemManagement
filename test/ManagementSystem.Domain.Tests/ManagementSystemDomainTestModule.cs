using Volo.Abp.Modularity;

namespace ManagementSystem;

[DependsOn(
    typeof(ManagementSystemDomainModule),
    typeof(ManagementSystemTestBaseModule)
)]
public class ManagementSystemDomainTestModule : AbpModule
{

}
