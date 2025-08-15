using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.Windows.Forms;

namespace DocumentationProjectTemplate
{
    public partial class DocumentationOptionsControl : UserControl
    {
        public DocumentationOptionsControl()
        {
            InitializeComponent();
        }

        private void AddFolderToList(ListBox listBox)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    listBox.Items.Add(dialog.SelectedPath);
                }
            }
        }

        private void RemoveSelectedFromList(ListBox listBox)
        {
            if (listBox.SelectedItem != null)
            {
                listBox.Items.Remove(listBox.SelectedItem);
            }
        }

        private void AddDoxygen_Click(object sender, RoutedEventArgs e) => AddFolderToList(DoxygenListBox);
        private void RemoveDoxygen_Click(object sender, RoutedEventArgs e) => RemoveSelectedFromList(DoxygenListBox);

        private void AddSphinx_Click(object sender, RoutedEventArgs e) => AddFolderToList(SphinxListBox);
        private void RemoveSphinx_Click(object sender, RoutedEventArgs e) => RemoveSelectedFromList(SphinxListBox);

        private void AddGraphviz_Click(object sender, RoutedEventArgs e) => AddFolderToList(GraphvizListBox);
        private void RemoveGraphviz_Click(object sender, RoutedEventArgs e) => RemoveSelectedFromList(GraphvizListBox);

        private void AddPlantUML_Click(object sender, RoutedEventArgs e) => AddFolderToList(PlantUMLListBox);
        private void RemovePlantUML_Click(object sender, RoutedEventArgs e) => RemoveSelectedFromList(PlantUMLListBox);

        private void AddMarkdown_Click(object sender, RoutedEventArgs e) => AddFolderToList(MarkdownListBox);
        private void RemoveMarkdown_Click(object sender, RoutedEventArgs e) => RemoveSelectedFromList(MarkdownListBox);
    }
}
