namespace ArcadeMaker.IDE.Documentation.Explorers
{
    partial class MainDocExplorer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            docViewBox = new RichTextBox();
            label1 = new Label();
            searchBox = new ComboBox();
            SuspendLayout();
            // 
            // docViewBox
            // 
            docViewBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            docViewBox.Location = new Point(12, 36);
            docViewBox.Name = "docViewBox";
            docViewBox.ReadOnly = true;
            docViewBox.Size = new Size(776, 402);
            docViewBox.TabIndex = 0;
            docViewBox.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 10);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 2;
            label1.Text = "Search:";
            // 
            // searchBox
            // 
            searchBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            searchBox.FormattingEnabled = true;
            searchBox.Location = new Point(63, 7);
            searchBox.Name = "searchBox";
            searchBox.Size = new Size(725, 23);
            searchBox.TabIndex = 3;
            searchBox.SelectedIndexChanged += searchBox_SelectedIndexChanged;
            searchBox.TextUpdate += searchBox_TextUpdate;
            searchBox.SelectedValueChanged += searchBox_SelectedValueChanged;
            searchBox.TextChanged += searchBox_TextChanged;
            // 
            // MainDocExplorer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(searchBox);
            Controls.Add(label1);
            Controls.Add(docViewBox);
            Name = "MainDocExplorer";
            Text = "ArcadeMaker - Documentation";
            Load += MainDocExplorer_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox docViewBox;
        private Label label1;
        private ComboBox searchBox;
    }
}