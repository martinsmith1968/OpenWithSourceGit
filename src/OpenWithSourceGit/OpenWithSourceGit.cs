using Microsoft.VisualStudio.Shell;
using System;
using System.ComponentModel.Design;
using System.Diagnostics;
using EnvDTE;
using EnvDTE80;
using OpenWithSourceGit.Utils;
using Process = System.Diagnostics.Process;
using Task = System.Threading.Tasks.Task;

namespace OpenWithSourceGit
{
    /// <summary>
    /// Command handler
    /// </summary>
    internal sealed class OpenWithSourceGit
    {
        /// <summary>
        /// Command ID.
        /// </summary>
        public const int CommandId = 0x0100;

        /// <summary>
        /// Command menu group (command set GUID).
        /// </summary>
        public static readonly Guid CommandSet = new Guid("07eba17a-57a2-465e-b9b9-6aa91293a3f8");

        /// <summary>
        /// VS Package that provides this command, not null.
        /// </summary>
        private readonly AsyncPackage package;

        /// <summary>
        /// Reference to the the top-level object in the Visual Studio automation object model
        /// </summary>
        private readonly DTE2 _dte;

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenWithSourceGit"/> class.
        /// </summary>
        private OpenWithSourceGit(AsyncPackage package, OleMenuCommandService commandService)
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            _dte = Package.GetGlobalService(typeof(DTE)) as DTE2;

            this.package = package ?? throw new ArgumentNullException(nameof(package));
            commandService = commandService ?? throw new ArgumentNullException(nameof(commandService));

            var menuCommandID = new CommandID(CommandSet, CommandId);
            var menuItem = new MenuCommand(this.Execute, menuCommandID);
            commandService.AddCommand(menuItem);
        }

        /// <summary>
        /// Gets the instance of the command.
        /// </summary>
        public static OpenWithSourceGit Instance
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets the service provider from the owner package.
        /// </summary>
        private IAsyncServiceProvider ServiceProvider
        {
            get
            {
                return this.package;
            }
        }

        /// <summary>
        /// Initializes the singleton instance of the command.
        /// </summary>
        public static async Task InitializeAsync(AsyncPackage package)
        {
            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync(package.DisposalToken);

            OleMenuCommandService commandService = await package.GetServiceAsync(typeof(IMenuCommandService)) as OleMenuCommandService;
            Instance = new OpenWithSourceGit(package, commandService);
        }

        /// <summary>
        /// This function is the callback used to execute the command when the menu item is clicked.
        /// </summary>
        private void Execute(object sender, EventArgs e)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            try
            {
                var options = (package as OpenWithSourceGitPackage)?.Options;
                var allowSearchParentFolders = options?.AllowSearchParentFolders ?? false;

                var executablePath = options?.ExecutablePath;
                var command = string.IsNullOrWhiteSpace(executablePath)
                    ? Options.OptionsPage.DefaultExecutablePath
                    : executablePath;

                var gitFolder = GitRepository.GetFromSelection(_dte, allowSearchParentFolders);

                var start = new ProcessStartInfo(command, $"\"{gitFolder}\"")
                {
                    UseShellExecute = false
                };

                using (Process.Start(start)) { }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }
    }
}
