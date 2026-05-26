using Xunit;

namespace OpenWithSourceGit.Tests.Fixtures
{
    [CollectionDefinition(CollectionName.SetupTestRepositories)]
    public class RepositoriesCollection : ICollectionFixture<RepositoriesFixture>
    {
    }
}
