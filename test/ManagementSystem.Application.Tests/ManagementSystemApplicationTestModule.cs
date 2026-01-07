using Volo.Abp.Modularity;

namespace ManagementSystem;

[DependsOn(
    typeof(ManagementSystemApplicationModule),
    typeof(ManagementSystemDomainTestModule)
)]
public class ManagementSystemApplicationTestModule : AbpModule
{

}
