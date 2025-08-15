using System.ComponentModel;
using Microsoft.VisualStudio.Shell;

namespace DocumentationProjectTemplate
{
    public class DocumentationOptionsPage : DialogPage
    {
        [Category("Source Files")]
        [DisplayName("Doxygen Source Directories")]
        [Description("Semicolon-separated list of directories containing Doxygen source files.")]
        public string DoxygenSourceDirectories { get; set; } = "";

        [Category("Source Files")]
        [DisplayName("Sphinx Source Directories")]
        [Description("Semicolon-separated list of directories containing Sphinx source files.")]
        public string SphinxSourceDirectories { get; set; } = "";

        [Category("Source Files")]
        [DisplayName("Graphviz Source Directories")]
        [Description("Semicolon-separated list of directories containing Graphviz .dot files.")]
        public string GraphvizSourceDirectories { get; set; } = "";

        [Category("Source Files")]
        [DisplayName("PlantUML Source Directories")]
        [Description("Semicolon-separated list of directories containing PlantUML .puml files.")]
        public string PlantUMLSourceDirectories { get; set; } = "";

        [Category("Source Files")]
        [DisplayName("Markdown Source Directories")]
        [Description("Semicolon-separated list of directories containing Markdown files.")]
        public string MarkdownSourceDirectories { get; set; } = "";
    }
}
