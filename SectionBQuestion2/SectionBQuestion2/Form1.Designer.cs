namespace SectionBQuestion2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            title = new Label();
            NameLabel = new Label();
            IdLabel = new Label();
            CitizenLabel = new Label();
            NameTextBox = new TextBox();
            IdTextBox = new TextBox();
            CitizenComboBox = new ComboBox();
            validateButton = new Button();
            ValidationText = new Label();
            SummaryBox = new TextBox();
            ProfileButton = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-58, 75);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(425, 383);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // title
            // 
            title.AutoSize = true;
            title.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title.Location = new Point(391, 26);
            title.Name = "title";
            title.Size = new Size(397, 30);
            title.TabIndex = 1;
            title.Text = "Home Affairs Digital Identity Processor";
            // 
            // NameLabel
            // 
            NameLabel.AutoSize = true;
            NameLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            NameLabel.Location = new Point(373, 89);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(116, 17);
            NameLabel.TabIndex = 2;
            NameLabel.Text = "Enter Your Name:";
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            IdLabel.Location = new Point(373, 127);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(94, 17);
            IdLabel.TabIndex = 3;
            IdLabel.Text = "Enter Your ID:";
            // 
            // CitizenLabel
            // 
            CitizenLabel.AutoSize = true;
            CitizenLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CitizenLabel.Location = new Point(373, 164);
            CitizenLabel.Name = "CitizenLabel";
            CitizenLabel.Size = new Size(161, 17);
            CitizenLabel.TabIndex = 4;
            CitizenLabel.Text = "Choose Your Citizenship:";
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(553, 88);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.PlaceholderText = "Enter Full Name";
            NameTextBox.Size = new Size(224, 23);
            NameTextBox.TabIndex = 5;
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(553, 126);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.PlaceholderText = "Enter ID Number";
            IdTextBox.Size = new Size(224, 23);
            IdTextBox.TabIndex = 6;
            // 
            // CitizenComboBox
            // 
            CitizenComboBox.FormattingEnabled = true;
            CitizenComboBox.Location = new Point(553, 163);
            CitizenComboBox.Name = "CitizenComboBox";
            CitizenComboBox.Size = new Size(224, 23);
            CitizenComboBox.TabIndex = 7;
            // 
            // validateButton
            // 
            validateButton.BackColor = Color.DarkSlateGray;
            validateButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            validateButton.ForeColor = SystemColors.Control;
            validateButton.Location = new Point(603, 204);
            validateButton.Name = "validateButton";
            validateButton.Size = new Size(116, 32);
            validateButton.TabIndex = 8;
            validateButton.Text = "Validate ID";
            validateButton.UseVisualStyleBackColor = false;
            validateButton.Click += validateButton_Click;
            // 
            // ValidationText
            // 
            ValidationText.AutoSize = true;
            ValidationText.Location = new Point(553, 255);
            ValidationText.Name = "ValidationText";
            ValidationText.Size = new Size(0, 15);
            ValidationText.TabIndex = 9;
            // 
            // SummaryBox
            // 
            SummaryBox.Location = new Point(553, 283);
            SummaryBox.Multiline = true;
            SummaryBox.Name = "SummaryBox";
            SummaryBox.ReadOnly = true;
            SummaryBox.Size = new Size(224, 114);
            SummaryBox.TabIndex = 10;
            // 
            // ProfileButton
            // 
            ProfileButton.BackColor = Color.DarkSlateGray;
            ProfileButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ProfileButton.ForeColor = SystemColors.Control;
            ProfileButton.Location = new Point(603, 406);
            ProfileButton.Name = "ProfileButton";
            ProfileButton.Size = new Size(116, 32);
            ProfileButton.TabIndex = 11;
            ProfileButton.Text = "Generate Profile";
            ProfileButton.UseVisualStyleBackColor = false;
            ProfileButton.Click += ProfileButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SkyBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(ProfileButton);
            Controls.Add(SummaryBox);
            Controls.Add(ValidationText);
            Controls.Add(validateButton);
            Controls.Add(CitizenComboBox);
            Controls.Add(IdTextBox);
            Controls.Add(NameTextBox);
            Controls.Add(CitizenLabel);
            Controls.Add(IdLabel);
            Controls.Add(NameLabel);
            Controls.Add(title);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "HomeAffairsDigitalIdentityProcessor";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label title;
        private Label NameLabel;
        private Label IdLabel;
        private Label CitizenLabel;
        private TextBox NameTextBox;
        private TextBox IdTextBox;
        private ComboBox CitizenComboBox;
        private Button validateButton;
        private Label ValidationText;
        private TextBox SummaryBox;
        private Button ProfileButton;
    }
}
