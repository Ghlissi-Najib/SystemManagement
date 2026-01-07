using Volo.Abp.Modularity;

namespace ManagementSystem;

/* Inherit from this class for your domain layer tests. */
public abstract class ManagementSystemDomainTestBase<TStartupModule> : ManagementSystemTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
