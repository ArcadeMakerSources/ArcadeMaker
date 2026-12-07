using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace ArcadeMaker.IDE.Documentation.Explorers
{
    public partial class MainDocExplorer : Form
    {
        private readonly string _docDir;
        private readonly List<string> _allDocs = [];

        public MainDocExplorer()
        {
            InitializeComponent();

            _docDir = Path.Combine(
                Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)!.Parent!.Parent!.Parent!.Parent!.Parent!.ToString(),
                "doc");
        }

        private void searchBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void LoadDoc(string filename)
        {
            if (filename.EndsWith(".md"))
            {
                try
                {
                    var md2rtf = new DocSharp.Markdown.MarkdownConverter();
                    var mdSrc = DocSharp.Markdown.MarkdownSource.FromFile(filename);
                    string row = md2rtf.ToRtfString(mdSrc);
                    docViewBox.Rtf = row;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to convert .md file to .rtf:\n\n" + ex.Message);
                    return;
                }
            }
            else
            {
                string row;
                try
                {
                    row = File.ReadAllText(filename);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not open file " + filename + ":\n\n" + ex.Message);
                    return;
                }
                docViewBox.Text = row;
            }
        }

        private bool _skipTextChanged = false;
        private async void searchBox_TextChanged(object sender, EventArgs e)
        {
            if (_skipTextChanged)
            {
                _skipTextChanged = false;
                return;
            }

            var filtered = _allDocs.Where(d => d.Contains(searchBox.Text, StringComparison.OrdinalIgnoreCase)).ToArray();

            int cursor = searchBox.SelectionStart;
            searchBox.DroppedDown = false;
            searchBox.Items.Clear();
            searchBox.Items.AddRange(filtered.ToArray());
            searchBox.SelectionStart = cursor;
            searchBox.DroppedDown = true;
            Cursor.Current = Cursors.Default;
        }

        private void LoadAllDocsLocs()
        {
            ScanDir(_docDir);

            void ScanDir(string dir)
            {
                _allDocs.AddRange(Directory.GetFiles(dir)
                    .Where(f => f.EndsWith(".md") || f.EndsWith(".txt"))
                    .Select(fullPath => fullPath.Substring(_docDir.Length + 1)));

                foreach (string subdir in Directory.GetDirectories(dir))
                    ScanDir(subdir);
            }
        }

        private void searchBox_SelectedValueChanged(object sender, EventArgs e)
        {
            _skipTextChanged = true;
            string file = Path.Combine(_docDir, searchBox.SelectedItem!.ToString()!);
            LoadDoc(file);
        }

        private void MainDocExplorer_Load(object sender, EventArgs e)
        {
            LoadAllDocsLocs();
            //AutoCompleteStringCollection src = new();
            //src.AddRange(allDocs);
            //searchBox.MaxDropDownItems = 20;
            //searchBox.AutoCompleteCustomSource = src;
            //searchBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //searchBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        }

        private void searchBox_TextUpdate(object sender, EventArgs e)
        {
            //string query = searchBox.Text;
            //int cursorPosition = searchBox.SelectionStart;

            //var filtered = _allDocs.Where(d => d.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();

            //searchBox.DroppedDown = false;
            //searchBox.BeginUpdate();
            //searchBox.Items.Clear();
            //searchBox.Items.AddRange(filtered);
            //searchBox.EndUpdate();

            //// open the dropdown if matches exist, and restore text & cursor position
            //searchBox.DroppedDown = filtered.Length > 0;
            //searchBox.SelectionStart = cursorPosition;
            //searchBox.SelectionLength = 0;

            //// prevent Windows from hiding the mouse cursor when DroppedDown opens
            //Cursor.Current = Cursors.Default;
        }
    }
}
