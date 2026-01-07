using ManagementSystem.Samples;
using Xunit;

namespace ManagementSystem.EntityFrameworkCore.Applications;

[Collection(ManagementSystemTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<ManagementSystemEntityFrameworkCoreTestModule>
{

}
