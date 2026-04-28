namespace CitizenProfile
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
            txtName = new TextBox();
            txtID = new TextBox();
            cmbCitizenship = new ComboBox();
            btnValidate = new Button();
            btnGenerate = new Button();
            txtResults = new TextBox();
            lblStatus = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(36, 35);
            txtName.Name = "txtName";
            txtName.Size = new Size(204, 27);
            txtName.TabIndex = 0;
            txtName.Text = "Enter Name";
            txtName.TextChanged += txtName_TextChanged;
            // 
            // txtID
            // 
            txtID.Location = new Point(272, 35);
            txtID.Name = "txtID";
            txtID.Size = new Size(204, 27);
            txtID.TabIndex = 1;
            txtID.Text = "Enter ID number";
            txtID.TextChanged += txtID_TextChanged;
            // 
            // cmbCitizenship
            // 
            cmbCitizenship.FormattingEnabled = true;
            cmbCitizenship.Location = new Point(36, 102);
            cmbCitizenship.Name = "cmbCitizenship";
            cmbCitizenship.Size = new Size(204, 28);
            cmbCitizenship.TabIndex = 2;
            cmbCitizenship.SelectedIndexChanged += cmbCitizenship_SelectedIndexChanged;
            // 
            // btnValidate
            // 
            btnValidate.Location = new Point(36, 166);
            btnValidate.Name = "btnValidate";
            btnValidate.Size = new Size(204, 41);
            btnValidate.TabIndex = 3;
            btnValidate.Text = "Validate ID";
            btnValidate.UseVisualStyleBackColor = true;
            btnValidate.Click += btnValidate_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(272, 166);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(204, 41);
            btnGenerate.TabIndex = 4;
            btnGenerate.Text = "Generate Profile";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // txtResults
            // 
            txtResults.Location = new Point(36, 243);
            txtResults.Multiline = true;
            txtResults.Name = "txtResults";
            txtResults.ReadOnly = true;
            txtResults.Size = new Size(333, 151);
            txtResults.TabIndex = 5;
            txtResults.TextChanged += txtResults_TextChanged;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Ivory;
            lblStatus.Location = new Point(36, 408);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(50, 20);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "label1";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(498, 35);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(277, 336);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Green;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(lblStatus);
            Controls.Add(txtResults);
            Controls.Add(btnGenerate);
            Controls.Add(btnValidate);
            Controls.Add(cmbCitizenship);
            Controls.Add(txtID);
            Controls.Add(txtName);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private TextBox txtID;
        private ComboBox cmbCitizenship;
        private Button btnValidate;
        private Button btnGenerate;
        private TextBox txtResults;
        private Label lblStatus;
        private PictureBox pictureBox1;
    }
}
