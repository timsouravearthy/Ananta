namespace Ananta
{
    partial class frmAddPatient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddPatient));
            panel1 = new Panel();
            label1 = new Label();
            groupBox1 = new GroupBox();
            label11 = new Label();
            txtUHID = new TextBox();
            label10 = new Label();
            txtDistrict = new ComboBox();
            label9 = new Label();
            txtState = new ComboBox();
            label8 = new Label();
            txtCountry = new ComboBox();
            txtAddress = new TextBox();
            txtMobileNo = new TextBox();
            label7 = new Label();
            btnSubmit = new Button();
            label4 = new Label();
            label5 = new Label();
            label3 = new Label();
            txtName = new TextBox();
            txtPatientID = new TextBox();
            statusStrip1 = new StatusStrip();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Window;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(11, 11);
            panel1.Name = "panel1";
            panel1.Size = new Size(575, 463);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(22, 17);
            label1.Name = "label1";
            label1.Size = new Size(114, 15);
            label1.TabIndex = 1;
            label1.Text = "Add New Payment -";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(txtUHID);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(txtDistrict);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(txtState);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtCountry);
            groupBox1.Controls.Add(txtAddress);
            groupBox1.Controls.Add(txtMobileNo);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(btnSubmit);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(txtPatientID);
            groupBox1.Location = new Point(18, 34);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(541, 421);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Enter += groupBox1_Enter;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label11.Location = new Point(14, 60);
            label11.Name = "label11";
            label11.Size = new Size(38, 17);
            label11.TabIndex = 21;
            label11.Text = "UHID";
            // 
            // txtUHID
            // 
            txtUHID.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            txtUHID.Location = new Point(116, 52);
            txtUHID.Name = "txtUHID";
            txtUHID.Size = new Size(409, 25);
            txtUHID.TabIndex = 1;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label10.Location = new Point(14, 221);
            label10.Name = "label10";
            label10.Size = new Size(48, 17);
            label10.TabIndex = 20;
            label10.Text = "District";
            // 
            // txtDistrict
            // 
            txtDistrict.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            txtDistrict.FormattingEnabled = true;
            txtDistrict.Location = new Point(116, 219);
            txtDistrict.Name = "txtDistrict";
            txtDistrict.Size = new Size(276, 25);
            txtDistrict.TabIndex = 8;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(14, 190);
            label9.Name = "label9";
            label9.Size = new Size(37, 17);
            label9.TabIndex = 18;
            label9.Text = "State";
            // 
            // txtState
            // 
            txtState.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            txtState.FormattingEnabled = true;
            txtState.Location = new Point(116, 188);
            txtState.Name = "txtState";
            txtState.Size = new Size(276, 25);
            txtState.TabIndex = 7;
            txtState.SelectedValueChanged += txtState_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(14, 159);
            label8.Name = "label8";
            label8.Size = new Size(53, 17);
            label8.TabIndex = 16;
            label8.Text = "Country\r\n";
            // 
            // txtCountry
            // 
            txtCountry.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            txtCountry.FormattingEnabled = true;
            txtCountry.Location = new Point(116, 157);
            txtCountry.Name = "txtCountry";
            txtCountry.Size = new Size(276, 25);
            txtCountry.TabIndex = 6;
            txtCountry.SelectedValueChanged += txtCountry_SelectedIndexChanged;
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            txtAddress.Location = new Point(116, 252);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(409, 68);
            txtAddress.TabIndex = 9;
            // 
            // txtMobileNo
            // 
            txtMobileNo.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            txtMobileNo.Location = new Point(116, 121);
            txtMobileNo.Name = "txtMobileNo";
            txtMobileNo.Size = new Size(276, 25);
            txtMobileNo.TabIndex = 3;
            txtMobileNo.KeyPress += txtMobileNo_KeyPress;
            txtMobileNo.Leave += txtMobileNo_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(14, 262);
            label7.Name = "label7";
            label7.Size = new Size(56, 17);
            label7.TabIndex = 11;
            label7.Text = "Address";
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.White;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnSubmit.ForeColor = SystemColors.ActiveCaptionText;
            btnSubmit.Location = new Point(116, 336);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(82, 32);
            btnSubmit.TabIndex = 15;
            btnSubmit.Text = "Next";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(14, 122);
            label4.Name = "label4";
            label4.Size = new Size(71, 17);
            label4.TabIndex = 7;
            label4.Text = "Mobile No";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(14, 90);
            label5.Name = "label5";
            label5.Size = new Size(43, 17);
            label5.TabIndex = 6;
            label5.Text = "Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(14, 27);
            label3.Name = "label3";
            label3.Size = new Size(63, 17);
            label3.TabIndex = 5;
            label3.Text = "Patient ID";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            txtName.Location = new Point(116, 85);
            txtName.Name = "txtName";
            txtName.Size = new Size(409, 25);
            txtName.TabIndex = 2;
            // 
            // txtPatientID
            // 
            txtPatientID.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            txtPatientID.Location = new Point(116, 19);
            txtPatientID.Multiline = true;
            txtPatientID.Name = "txtPatientID";
            txtPatientID.ReadOnly = true;
            txtPatientID.Size = new Size(409, 27);
            txtPatientID.TabIndex = 11;
            txtPatientID.TabStop = false;
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 481);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(599, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // frmAddPatient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(599, 503);
            Controls.Add(statusStrip1);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAddPatient";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add New Payment";
            Load += frmAddPatient_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private GroupBox groupBox1;
        private Label label4;
        private Label label5;
        private Label label3;
        private TextBox txtName;
        private TextBox txtPatientID;
        private StatusStrip statusStrip1;
        private Button btnSubmit;
        private TextBox txtAddress;
        private TextBox txtMobileNo;
        private Label label7;
        private Label label10;
        private ComboBox txtDistrict;
        private Label label9;
        private ComboBox txtState;
        private Label label8;
        private ComboBox txtCountry;
        private Label label11;
        private TextBox txtUHID;
        private ComboBox comboBox1;
    }
}