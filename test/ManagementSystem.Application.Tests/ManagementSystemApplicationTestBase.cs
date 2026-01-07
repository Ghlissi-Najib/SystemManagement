using Volo.Abp.Modularity;

namespace ManagementSystem;

public abstract class ManagementSystemApplicationTestBase<TStartupModule> : ManagementSystemTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
