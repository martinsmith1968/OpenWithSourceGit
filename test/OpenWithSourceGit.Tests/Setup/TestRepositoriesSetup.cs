using System.IO;

namespace OpenWithSourceGit.Tests.Setup
{
    public static class TestRepositoriesSetup
    {
        /// <summary>
        /// Sets up the necessary folders to test the repository selection logic
        /// </summary>
        public static void EnsureRepositoriesTestSetup()
        {
            // TestSetups folder
            Directory.CreateDirectory(TestSetupRootDirectory);

            // solution-git-repo
            Directory.CreateDirectory($@"{TestSetupRootDirectory}\solution-git-repo");
            Directory.CreateDirectory($@"{TestSetupRootDirectory}\solution-git-repo\.git");
            Directory.CreateDirectory($@"{TestSetupRootDirectory}\solution-git-repo\project-git-repo");
            Directory.CreateDirectory($@"{TestSetupRootDirectory}\solution-git-repo\project-git-repo\.git");
            Directory.CreateDirectory($@"{TestSetupRootDirectory}\solution-git-repo\project-no-git-repo");

            // solution-no-git-repo
            Directory.CreateDirectory($@"{TestSetupRootDirectory}\solution-no-git-repo");
            Directory.CreateDirectory($@"{TestSetupRootDirectory}\solution-no-git-repo\project-git-repo");
            Directory.CreateDirectory($@"{TestSetupRootDirectory}\solution-no-git-repo\project-git-repo\.git");
            Directory.CreateDirectory($@"{TestSetupRootDirectory}\solution-no-git-repo\project-no-git-repo");

            // parent-git-repo (git repo is a parent of the solution folder)
            Directory.CreateDirectory($@"{TestSetupRootDirectory}\parent-git-repo");
            Directory.CreateDirectory($@"{TestSetupRootDirectory}\parent-git-repo\.git");
            Directory.CreateDirectory($@"{TestSetupRootDirectory}\parent-git-repo\child-solution");
            Directory.CreateDirectory($@"{TestSetupRootDirectory}\parent-git-repo\child-solution\child-project");
        }


        public static string RootDirectory => Directory.GetCurrentDirectory();
        public static string TestSetupRootDirectory => $@"{RootDirectory}\TestRepositories";
    }
}
