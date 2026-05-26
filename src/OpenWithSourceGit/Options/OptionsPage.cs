using System;
using System.ComponentModel;
using Microsoft.VisualStudio.Shell;

namespace OpenWithSourceGit.Options
{
    public class OptionsPage : DialogPage
    {
        private const string CategoryGeneral = "General";

        public static readonly string DefaultExecutablePath =
            $@"{Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)}\SourceGit\sourcegit.exe";

        [Category(CategoryGeneral)]
        [DisplayName("SourceGit executable path")]
        [Description("Full path to the SourceGit executable. Leave empty to use the default location (Program Files\\SourceGit\\sourcegit.exe).")]
        [DefaultValue("")]
        public string ExecutablePath { get; set; } = string.Empty;

        [Category(CategoryGeneral)]
        [DisplayName("Search parent folders")]
        [Description("When enabled, the extension will search parent folders above the solution file to find the git repository root.")]
        [DefaultValue(false)]
        public bool AllowSearchParentFolders { get; set; } = false;
    }
}
