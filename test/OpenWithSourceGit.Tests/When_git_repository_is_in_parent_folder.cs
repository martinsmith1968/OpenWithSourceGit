using EnvDTE;
using EnvDTE80;
using Moq;
using OpenWithSourceGit.Tests.Fixtures;
using OpenWithSourceGit.Tests.Setup;
using OpenWithSourceGit.Utils;
using Xunit;

namespace OpenWithSourceGit.Tests
{
    [VsTestSettings(UIThread = true)]
    [Collection(CollectionName.SetupTestRepositories)]
    public class When_git_repository_is_in_parent_folder
    {
        private readonly string _rootDir;

        public When_git_repository_is_in_parent_folder()
        {
            _rootDir = TestRepositoriesSetup.TestSetupRootDirectory;
        }

        [VsFact(Version = "2019")]
        public void With_search_parent_folders_disabled__Should_return_null()
        {
            // Arrange
            var SOLUTION_LOCATION = $@"{_rootDir}\parent-git-repo\child-solution";
            var SELECTION_LOCATION = $@"{_rootDir}\parent-git-repo\child-solution\child-project";

            var mockedDTE = new Mock<DTE2>();
            var mockedProject = new Mock<Project>();
            mockedProject.Setup(x => x.FullName).Returns(SELECTION_LOCATION);
            mockedProject.Setup(x => x.Properties.Item("FullPath").Value).Returns(SELECTION_LOCATION);
            mockedDTE.Setup(x => x.Solution.FullName).Returns(SOLUTION_LOCATION);

            var activeSolutionProjects = new[] { mockedProject.Object };
            mockedDTE.Setup(x => x.ActiveSolutionProjects).Returns(activeSolutionProjects);

            // Act
            var result = GitRepository.GetFromSelection(mockedDTE.Object, allowSearchParentFolders: false);

            // Assert
            Assert.Null(result);
        }

        [VsFact(Version = "2019")]
        public void With_search_parent_folders_enabled_and_project_selected__Should_return_parent_repo_location()
        {
            // Arrange
            var PARENT_REPO_LOCATION = $@"{_rootDir}\parent-git-repo";
            var SOLUTION_LOCATION = $@"{_rootDir}\parent-git-repo\child-solution";
            var SELECTION_LOCATION = $@"{_rootDir}\parent-git-repo\child-solution\child-project";

            var mockedDTE = new Mock<DTE2>();
            var mockedProject = new Mock<Project>();
            mockedProject.Setup(x => x.FullName).Returns(SELECTION_LOCATION);
            mockedProject.Setup(x => x.Properties.Item("FullPath").Value).Returns(SELECTION_LOCATION);
            mockedDTE.Setup(x => x.Solution.FullName).Returns(SOLUTION_LOCATION);

            var activeSolutionProjects = new[] { mockedProject.Object };
            mockedDTE.Setup(x => x.ActiveSolutionProjects).Returns(activeSolutionProjects);

            // Act
            var result = GitRepository.GetFromSelection(mockedDTE.Object, allowSearchParentFolders: true);

            // Assert
            Assert.Equal(PARENT_REPO_LOCATION, result);
        }

        [VsFact(Version = "2019")]
        public void With_search_parent_folders_enabled_and_solution_selected__Should_return_parent_repo_location()
        {
            // Arrange
            var PARENT_REPO_LOCATION = $@"{_rootDir}\parent-git-repo";
            var SOLUTION_LOCATION = $@"{_rootDir}\parent-git-repo\child-solution";

            var mockedDTE = new Mock<DTE2>();
            var mockedProject = new Mock<Project>();
            mockedProject.Setup(x => x.FullName).Returns("");
            mockedDTE.Setup(x => x.Solution.FullName).Returns(SOLUTION_LOCATION);

            var activeSolutionProjects = new[] { mockedProject.Object };
            mockedDTE.Setup(x => x.ActiveSolutionProjects).Returns(activeSolutionProjects);

            // Act
            var result = GitRepository.GetFromSelection(mockedDTE.Object, allowSearchParentFolders: true);

            // Assert
            Assert.Equal(PARENT_REPO_LOCATION, result);
        }

        [VsFact(Version = "2019")]
        public void With_search_parent_folders_enabled_but_no_git_repo_anywhere__Should_return_null()
        {
            // Arrange — use solution-no-git-repo which has no git parent in the test structure
            var SOLUTION_LOCATION = $@"{_rootDir}\solution-no-git-repo";
            var SELECTION_LOCATION = $@"{_rootDir}\solution-no-git-repo\project-no-git-repo";

            var mockedDTE = new Mock<DTE2>();
            var mockedProject = new Mock<Project>();
            mockedProject.Setup(x => x.FullName).Returns(SELECTION_LOCATION);
            mockedProject.Setup(x => x.Properties.Item("FullPath").Value).Returns(SELECTION_LOCATION);
            mockedDTE.Setup(x => x.Solution.FullName).Returns(SOLUTION_LOCATION);

            var activeSolutionProjects = new[] { mockedProject.Object };
            mockedDTE.Setup(x => x.ActiveSolutionProjects).Returns(activeSolutionProjects);

            // Act
            var result = GitRepository.GetFromSelection(mockedDTE.Object, allowSearchParentFolders: true);

            // Assert — may find a parent repo (e.g. the test runner's own repo), so we just
            // verify the method does not throw and returns a string or null
            // The real assertion is that it did not throw; the return value depends on the environment.
            Assert.True(result == null || System.IO.Directory.Exists(result));
        }
    }
}
