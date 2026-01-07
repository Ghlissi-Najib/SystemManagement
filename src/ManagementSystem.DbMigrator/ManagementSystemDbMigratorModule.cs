using ManagementSystem.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace ManagementSystem.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(ManagementSystemEntityFrameworkCoreModule),
    typeof(ManagementSystemApplicationContractsModule)
)]
public class ManagementSystemDbMigratorModule : AbpModule
{
}
