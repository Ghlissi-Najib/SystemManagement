using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace ManagementSystem.Data;

/* This is used if database provider does't define
 * IManagementSystemDbSchemaMigrator implementation.
 */
public class NullManagementSystemDbSchemaMigrator : IManagementSystemDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
