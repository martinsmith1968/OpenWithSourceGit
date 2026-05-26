using System.ComponentModel;
using Microsoft.VisualStudio.Shell;

namespace OpenWithSourceGit.Options
{
    public class OptionsPage : DialogPage
    {
        private const string CategoryGeneral = "General";

        [Category(CategoryGeneral)]
        [DisplayName("Search parent folders")]
        [Description("When enabled, the extension will search parent folders above the solution file to find the git repository root.")]
        [DefaultValue(false)]
        public bool AllowSearchParentFolders { get; set; } = false;
    }
}
