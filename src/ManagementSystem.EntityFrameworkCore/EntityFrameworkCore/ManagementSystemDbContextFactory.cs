using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ManagementSystem.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class ManagementSystemDbContextFactory : IDesignTimeDbContextFactory<ManagementSystemDbContext>
{
    public ManagementSystemDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        ManagementSystemEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<ManagementSystemDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new ManagementSystemDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../ManagementSystem.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}
