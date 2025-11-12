namespace WinFormsApp1
{
    partial class Form1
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
            this.button2 = new Button();
            this.propertyGrid1 = new PropertyGrid();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new Point(283, 73);
            this.button1.Name = "button1";
            this.button1.Size = new Size(43, 36);
            this.button1.TabIndex = 0;
            this.button1.Text = "OK";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += this.button1_Click;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = BorderStyle.FixedSingle;
            this.label1.Font = new Font("Segoe UI", 15F);
            this.label1.Location = new Point(116, 9);
            this.label1.Name = "label1";
            this.label1.Size = new Size(210, 30);
            this.label1.TabIndex = 1;
            this.label1.Text = "Welcome to my Show!";
            // 
            // button2
            // 
            this.button2.Location = new Point(103, 70);
            this.button2.Name = "button2";
            this.button2.Size = new Size(75, 23);
            this.button2.TabIndex = 2;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // propertyGrid1
            // 
            this.propertyGrid1.BackColor = Color.MistyRose;
            this.propertyGrid1.Location = new Point(424, 27);
            this.propertyGrid1.Name = "propertyGrid1";
            this.propertyGrid1.SelectedObject = this.button2;
            this.propertyGrid1.Size = new Size(369, 574);
            this.propertyGrid1.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.MistyRose;
            this.ClientSize = new Size(1017, 628);
            this.Controls.Add(this.propertyGrid1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Button button2;
        private PropertyGrid propertyGrid1;
    }
}
