using DaemonNexus.Projects;
using Xunit;

namespace DaemonNexus.EntityFrameworkCore.Applications;

[Collection(DaemonNexusTestConsts.CollectionDefinitionName)]
public class EfCoreProjectTaskProgressValidationTests : ProjectTaskProgressValidationTests<DaemonNexusEntityFrameworkCoreTestModule>
{
}
