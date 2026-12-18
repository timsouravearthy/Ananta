namespace Ananta
{
    partial class frmHome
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHome));
            statusStrip1 = new StatusStrip();
            label1 = new Label();
            btnSubmit = new Button();
            groupBox1 = new GroupBox();
            btnExistingPatient = new Button();
            panel1 = new Panel();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 529);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1097, 22);
            statusStrip1.TabIndex = 5;
            statusStrip1.Text = "statusStrip1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(22, 17);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 1;
            label1.Text = "Add New Patient";
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.White;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnSubmit.ForeColor = SystemColors.ActiveCaptionText;
            btnSubmit.Location = new Point(101, 116);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(168, 32);
            btnSubmit.TabIndex = 10;
            btnSubmit.Text = "Add New Patient";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnExistingPatient);
            groupBox1.Controls.Add(btnSubmit);
            groupBox1.Location = new Point(18, 34);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(620, 261);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // btnExistingPatient
            // 
            btnExistingPatient.BackColor = Color.White;
            btnExistingPatient.FlatStyle = FlatStyle.Flat;
            btnExistingPatient.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnExistingPatient.ForeColor = SystemColors.ActiveCaptionText;
            btnExistingPatient.Location = new Point(326, 116);
            btnExistingPatient.Name = "btnExistingPatient";
            btnExistingPatient.Size = new Size(168, 32);
            btnExistingPatient.TabIndex = 11;
            btnExistingPatient.Text = "Select existing Patient";
            btnExistingPatient.UseVisualStyleBackColor = false;
            btnExistingPatient.Click += btnExistingPatient_Click;
            // 
            // panel1
            // 
            panel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel1.BackColor = SystemColors.Window;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(24, 19);
            panel1.Name = "panel1";
            panel1.Size = new Size(1061, 507);
            panel1.TabIndex = 4;
            // 
            // frmHome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(1097, 551);
            Controls.Add(statusStrip1);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmHome";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Home";
            Load += frmHome_Load;
            groupBox1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private Label label1;
        private Button btnSubmit;
        private GroupBox groupBox1;
        private Panel panel1;
        private Button btnExistingPatient;
    }
}