
namespace ArcadeMaker.IDE
{
    partial class RoomInstanceCreationCodeEditor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RoomInstanceCreationCodeEditor));
            codeBox = new GSScriptBox();
            okBtn = new Button();
            toolStrip1 = new ToolStrip();
            resetCodeBtn = new ToolStripButton();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // codeBox
            // 
            codeBox.Location = new Point(13, 37);
            codeBox.Margin = new Padding(4, 3, 4, 3);
            codeBox.Name = "codeBox";
            codeBox.Size = new Size(775, 345);
            codeBox.TabIndex = 0;
            codeBox.Load += codeBox_Load;
            // 
            // okBtn
            // 
            okBtn.Location = new Point(13, 415);
            okBtn.Name = "okBtn";
            okBtn.Size = new Size(75, 23);
            okBtn.TabIndex = 1;
            okBtn.Text = "OK";
            okBtn.UseVisualStyleBackColor = true;
            okBtn.Click += okBtn_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { resetCodeBtn });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 25);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // resetCodeBtn
            // 
            resetCodeBtn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            resetCodeBtn.Image = (Image)resources.GetObject("resetCodeBtn.Image");
            resetCodeBtn.ImageTransparentColor = Color.Magenta;
            resetCodeBtn.Name = "resetCodeBtn";
            resetCodeBtn.Size = new Size(23, 22);
            resetCodeBtn.Text = "↶";
            resetCodeBtn.Click += resetCodeBtn_Click;
            // 
            // RoomInstanceCreationCodeEditor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(toolStrip1);
            Controls.Add(okBtn);
            Controls.Add(codeBox);
            Name = "RoomInstanceCreationCodeEditor";
            Text = "Edit creation code for instance of object";
            FormClosing += RoomInstanceCreationCodeEditor_FormClosing;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private GSScriptBox codeBox;
        private System.Windows.Forms.Button okBtn;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton resetCodeBtn;
    }
}