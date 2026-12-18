namespace Ananta
{
    partial class frmReLogin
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
            statusStrip1 = new StatusStrip();
            label1 = new Label();
            groupBox1 = new GroupBox();
            btnSubmit = new Button();
            label5 = new Label();
            label3 = new Label();
            txtPassword = new TextBox();
            txtUserName = new TextBox();
            panel1 = new Panel();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 275);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(674, 22);
            statusStrip1.TabIndex = 10;
            statusStrip1.Text = "statusStrip1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(22, 17);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 1;
            label1.Text = "Login Now";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSubmit);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtPassword);
            groupBox1.Controls.Add(txtUserName);
            groupBox1.Location = new Point(18, 34);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(620, 211);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.White;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnSubmit.ForeColor = SystemColors.ActiveCaptionText;
            btnSubmit.Location = new Point(173, 135);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(82, 32);
            btnSubmit.TabIndex = 9;
            btnSubmit.Text = "Login";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(71, 85);
            label5.Name = "label5";
            label5.Size = new Size(64, 17);
            label5.TabIndex = 11;
            label5.Text = "Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(71, 54);
            label3.Name = "label3";
            label3.Size = new Size(74, 17);
            label3.TabIndex = 10;
            label3.Text = "User Name";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            txtPassword.Location = new Point(173, 80);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(333, 25);
            txtPassword.TabIndex = 8;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtUserName
            // 
            txtUserName.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            txtUserName.Location = new Point(173, 46);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(333, 25);
            txtUserName.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Window;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(7, 8);
            panel1.Name = "panel1";
            panel1.Size = new Size(658, 261);
            panel1.TabIndex = 9;
            // 
            // frmReLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(674, 297);
            Controls.Add(statusStrip1);
            Controls.Add(panel1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmReLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Check User";
            Load += frmReLogin_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private Label label1;
        private GroupBox groupBox1;
        private Button btnSubmit;
        private Label label5;
        private Label label3;
        private TextBox txtPassword;
        private TextBox txtUserName;
        private Panel panel1;
    }
}