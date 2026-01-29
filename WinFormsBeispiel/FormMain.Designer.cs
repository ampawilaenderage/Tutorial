
namespace WinFormsBeispiel
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new Button();
            this.label1 = new Label();
            this.textBoxName = new TextBox();
            this.textBoxConsole = new TextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.button1.BackColor = Color.IndianRed;
            this.button1.Cursor = Cursors.Hand;
            this.button1.Font = new Font("Segoe UI", 15F);
            this.button1.ForeColor = Color.White;
            this.button1.Location = new Point(784, 665);
            this.button1.Name = "button1";
            this.button1.Size = new Size(99, 39);
            this.button1.TabIndex = 0;
            this.button1.Text = "&Ok";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += this.button1_Click;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new Point(43, 146);
            this.label1.Name = "label1";
            this.label1.Size = new Size(42, 15);
            this.label1.TabIndex = 1;
            this.label1.Tag = "";
            this.label1.Text = "Name:";
            // 
            // textBoxName
            // 
            this.textBoxName.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxName.Location = new Point(87, 143);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new Size(418, 23);
            this.textBoxName.TabIndex = 2;
            this.textBoxName.KeyUp += this.textBoxName_KeyUp;
            this.textBoxName.Leave += this.textBoxName_Leave;
            // 
            // textBoxConsole
            // 
            this.textBoxConsole.BackColor = Color.Black;
            this.textBoxConsole.BorderStyle = BorderStyle.FixedSingle;
            this.textBoxConsole.Font = new Font("Courier New", 12F);
            this.textBoxConsole.ForeColor = Color.Lime;
            this.textBoxConsole.Location = new Point(87, 172);
            this.textBoxConsole.Multiline = true;
            this.textBoxConsole.Name = "textBoxConsole";
            this.textBoxConsole.Size = new Size(418, 312);
            this.textBoxConsole.TabIndex = 3;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.BlanchedAlmond;
            this.ClientSize = new Size(895, 716);
            this.Controls.Add(this.textBoxConsole);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.MinimumSize = new Size(287, 278);
            this.Name = "FormMain";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "NAME";
            this.Shown += this.FormMain_Shown;
            this.Click += this.FormMain_Click;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private TextBox textBoxName;
        private TextBox textBoxConsole;
    }
}
