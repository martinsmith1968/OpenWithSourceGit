using OpenWithSourceGit.Tests.Setup;

namespace OpenWithSourceGit.Tests.Fixtures
{
    public class RepositoriesFixture
    {
        public RepositoriesFixture()
        {
            TestRepositoriesSetup.EnsureRepositoriesTestSetup();
        }
    }
}
