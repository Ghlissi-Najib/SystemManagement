using Xunit;

namespace ManagementSystem.EntityFrameworkCore;

[CollectionDefinition(ManagementSystemTestConsts.CollectionDefinitionName)]
public class ManagementSystemEntityFrameworkCoreCollection : ICollectionFixture<ManagementSystemEntityFrameworkCoreFixture>
{

}
