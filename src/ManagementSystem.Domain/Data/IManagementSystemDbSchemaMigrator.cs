using System.Threading.Tasks;

namespace ManagementSystem.Data;

public interface IManagementSystemDbSchemaMigrator
{
    Task MigrateAsync();
}
