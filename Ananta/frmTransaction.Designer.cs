namespace Ananta
{
    partial class frmTransaction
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTransaction));
            panel1 = new Panel();
            groupBox2 = new GroupBox();
            pictureBox1 = new PictureBox();
            groupBox1 = new GroupBox();
            txtName = new TextBox();
            label17 = new Label();
            label16 = new Label();
            btnSubmit = new Button();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Window;
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(10, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(690, 504);
            panel1.TabIndex = 3;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(pictureBox1);
            groupBox2.Location = new Point(12, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(667, 427);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(667, 400);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(label17);
            groupBox1.Controls.Add(label16);
            groupBox1.Controls.Add(btnSubmit);
            groupBox1.Location = new Point(12, 423);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(667, 75);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            txtName.Location = new Point(129, 25);
            txtName.Name = "txtName";
            txtName.Size = new Size(372, 25);
            txtName.TabIndex = 36;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label17.Location = new Point(99, 28);
            label17.Name = "label17";
            label17.Size = new Size(11, 17);
            label17.TabIndex = 35;
            label17.Text = ":";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label16.Location = new Point(13, 28);
            label16.Name = "label16";
            label16.Size = new Size(91, 17);
            label16.TabIndex = 34;
            label16.Text = "Transaction ID";
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.White;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnSubmit.ForeColor = SystemColors.ActiveCaptionText;
            btnSubmit.Location = new Point(521, 23);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(128, 32);
            btnSubmit.TabIndex = 10;
            btnSubmit.Text = "Submit Now";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // frmTransaction
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(710, 521);
            Controls.Add(panel1);
            MaximizeBox = false;
            MaximumSize = new Size(726, 560);
            MinimizeBox = false;
            MinimumSize = new Size(726, 560);
            Name = "frmTransaction";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Transaction";
            Load += frmTransaction_Load;
            panel1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox1;
        private Label label17;
        private Label label16;
        private Button btnSubmit;
        private GroupBox groupBox2;
        private PictureBox pictureBox1;
        private TextBox txtName;
    }
}