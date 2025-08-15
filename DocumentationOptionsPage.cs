using System;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.Shell;
using System.Windows.Forms;
using System.Windows.Forms.Integration;

namespace DocumentationProjectTemplate
{
    [ComVisible(true)]
    public class DocumentationOptionsPage : DialogPage
    {
        // Override the Window property to use a custom WPF control
        protected override IWin32Window Window
        {
            get
            {
                var control = new DocumentationOptionsControl();
                var host = new ElementHost
                {
                    Child = control,
                    Dock = DockStyle.Fill
                };
                return host;
            }
        }

        // You can add backing properties here if you want to persist settings
        // For example:
        // public List<string> DoxygenSourceDirectories { get; set; } = new List<string>();
        // These would need to be wired to the control manually
    }
}
