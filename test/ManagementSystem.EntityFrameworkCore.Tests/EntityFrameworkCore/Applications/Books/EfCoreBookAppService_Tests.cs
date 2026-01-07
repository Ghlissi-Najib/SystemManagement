using ManagementSystem.Books;
using Xunit;

namespace ManagementSystem.EntityFrameworkCore.Applications.Books;

[Collection(ManagementSystemTestConsts.CollectionDefinitionName)]
public class EfCoreBookAppService_Tests : BookAppService_Tests<ManagementSystemEntityFrameworkCoreTestModule>
{

}