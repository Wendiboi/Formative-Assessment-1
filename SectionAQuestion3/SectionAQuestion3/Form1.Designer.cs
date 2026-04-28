namespace SectionAQuestion3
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
            title = new Label();
            textBox = new TextBox();
            addLanguage = new Button();
            removeLanguage = new Button();
            listBox = new ListBox();
            SuspendLayout();
            // 
            // title
            // 
            title.AutoSize = true;
            title.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            title.Location = new Point(205, 41);
            title.Name = "title";
            title.Size = new Size(359, 25);
            title.TabIndex = 0;
            title.Text = "My Favourite Programming Languages";
            title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBox
            // 
            textBox.BackColor = SystemColors.Window;
            textBox.Location = new Point(205, 301);
            textBox.Name = "textBox";
            textBox.PlaceholderText = "Enter Programming Language";
            textBox.Size = new Size(359, 23);
            textBox.TabIndex = 2;
            // 
            // addLanguage
            // 
            addLanguage.BackColor = Color.DeepSkyBlue;
            addLanguage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            addLanguage.ForeColor = SystemColors.Control;
            addLanguage.Location = new Point(254, 330);
            addLanguage.Name = "addLanguage";
            addLanguage.Size = new Size(117, 37);
            addLanguage.TabIndex = 3;
            addLanguage.Text = "Add Language";
            addLanguage.UseVisualStyleBackColor = false;
            addLanguage.Click += addLanguage_Click;
            // 
            // removeLanguage
            // 
            removeLanguage.BackColor = Color.Red;
            removeLanguage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            removeLanguage.ForeColor = SystemColors.Control;
            removeLanguage.Location = new Point(377, 330);
            removeLanguage.Name = "removeLanguage";
            removeLanguage.Size = new Size(117, 37);
            removeLanguage.TabIndex = 4;
            removeLanguage.Text = "Remove";
            removeLanguage.UseVisualStyleBackColor = false;
            removeLanguage.Click += removeLanguage_Click;
            // 
            // listBox
            // 
            listBox.FormattingEnabled = true;
            listBox.Location = new Point(205, 81);
            listBox.Name = "listBox";
            listBox.Size = new Size(359, 214);
            listBox.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listBox);
            Controls.Add(removeLanguage);
            Controls.Add(addLanguage);
            Controls.Add(textBox);
            Controls.Add(title);
            Name = "Form1";
            Text = "Favourite Programming Languages";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label title;
        private TextBox textBox;
        private Button addLanguage;
        private Button removeLanguage;
        private ListBox listBox;
    }
}
