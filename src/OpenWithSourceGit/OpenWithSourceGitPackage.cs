using Microsoft.VisualStudio.Shell;
using OpenWithSourceGit.Options;
using System;
using System.Runtime.InteropServices;
using System.Threading;
using Task = System.Threading.Tasks.Task;

namespace OpenWithSourceGit
{
    /// <summary>
    /// This is the class that implements the package exposed by this assembly.
    /// </summary>
    [PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
    [Guid(OpenWithSourceGitPackage.PackageGuidString)]
    [ProvideMenuResource("Menus.ctmenu", 1)]
    [ProvideOptionPage(typeof(OptionsPage), "Open With SourceGit", "General", 0, 0, true)]
    public sealed class OpenWithSourceGitPackage : AsyncPackage
    {
        /// <summary>
        /// OpenWithSourceGitPackage GUID string.
        /// </summary>
        public const string PackageGuidString = "bdc0ff4d-06dc-48c1-b8c1-5674a6fc19d0";

        #region Package Members

        public OptionsPage Options => (OptionsPage)GetDialogPage(typeof(OptionsPage));

        /// <summary>
        /// Initialization of the package
        /// </summary>
        protected override async Task InitializeAsync(CancellationToken cancellationToken, IProgress<ServiceProgressData> progress)
        {
            await this.JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);
            await OpenWithSourceGit.InitializeAsync(this);
        }

        #endregion
    }
}
