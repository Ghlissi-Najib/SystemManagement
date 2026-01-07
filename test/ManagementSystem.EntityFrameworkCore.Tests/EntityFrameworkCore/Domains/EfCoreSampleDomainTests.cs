using ManagementSystem.Samples;
using Xunit;

namespace ManagementSystem.EntityFrameworkCore.Domains;

[Collection(ManagementSystemTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<ManagementSystemEntityFrameworkCoreTestModule>
{

}
