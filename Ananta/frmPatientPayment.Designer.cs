namespace Ananta
{
    partial class frmPatientPayment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPatientPayment));
            panel1 = new Panel();
            label1 = new Label();
            groupBox1 = new GroupBox();
            label17 = new Label();
            label16 = new Label();
            txtPayType = new ComboBox();
            label10 = new Label();
            label15 = new Label();
            cmbTestType = new ComboBox();
            lblUHID = new Label();
            label13 = new Label();
            label14 = new Label();
            txtAmount = new TextBox();
            label7 = new Label();
            label4 = new Label();
            lblCopy = new Label();
            lblAddress = new Label();
            label11 = new Label();
            label12 = new Label();
            lblMobileNo = new Label();
            lblName = new Label();
            lblID = new Label();
            label6 = new Label();
            label8 = new Label();
            label9 = new Label();
            btnSubmit = new Button();
            label2 = new Label();
            label5 = new Label();
            label3 = new Label();
            statusStrip1 = new StatusStrip();
            lblReLoginMsg = new Label();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Window;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(10, 6);
            panel1.Name = "panel1";
            panel1.Size = new Size(690, 400);
            panel1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(22, 17);
            label1.Name = "label1";
            label1.Size = new Size(90, 15);
            label1.TabIndex = 1;
            label1.Text = "Payment Now -";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblReLoginMsg);
            groupBox1.Controls.Add(label17);
            groupBox1.Controls.Add(label16);
            groupBox1.Controls.Add(txtPayType);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label15);
            groupBox1.Controls.Add(cmbTestType);
            groupBox1.Controls.Add(lblUHID);
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(label14);
            groupBox1.Controls.Add(txtAmount);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(lblCopy);
            groupBox1.Controls.Add(lblAddress);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(lblMobileNo);
            groupBox1.Controls.Add(lblName);
            groupBox1.Controls.Add(lblID);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(btnSubmit);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(18, 34);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(620, 350);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label17.Location = new Point(154, 253);
            label17.Name = "label17";
            label17.Size = new Size(11, 17);
            label17.TabIndex = 35;
            label17.Text = ":";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label16.Location = new Point(52, 253);
            label16.Name = "label16";
            label16.Size = new Size(96, 17);
            label16.TabIndex = 34;
            label16.Text = "Payment Mode";
            // 
            // txtPayType
            // 
            txtPayType.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            txtPayType.FormattingEnabled = true;
            txtPayType.Items.AddRange(new object[] { "Online", "Cash" });
            txtPayType.Location = new Point(176, 253);
            txtPayType.Name = "txtPayType";
            txtPayType.Size = new Size(189, 25);
            txtPayType.TabIndex = 33;
            txtPayType.SelectedIndexChanged += txtPayType_SelectedIndexChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label10.Location = new Point(154, 182);
            label10.Name = "label10";
            label10.Size = new Size(11, 17);
            label10.TabIndex = 32;
            label10.Text = ":";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label15.Location = new Point(52, 182);
            label15.Name = "label15";
            label15.Size = new Size(64, 17);
            label15.TabIndex = 31;
            label15.Text = "Test Type";
            // 
            // cmbTestType
            // 
            cmbTestType.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            cmbTestType.FormattingEnabled = true;
            cmbTestType.Items.AddRange(new object[] { "APG Test", "HRV Test" });
            cmbTestType.Location = new Point(176, 179);
            cmbTestType.Name = "cmbTestType";
            cmbTestType.Size = new Size(189, 25);
            cmbTestType.TabIndex = 30;
            cmbTestType.SelectedIndexChanged += cmbTestType_SelectedIndexChanged;
            // 
            // lblUHID
            // 
            lblUHID.AutoSize = true;
            lblUHID.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblUHID.Location = new Point(176, 75);
            lblUHID.Name = "lblUHID";
            lblUHID.Size = new Size(20, 17);
            lblUHID.TabIndex = 29;
            lblUHID.Text = "ID";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label13.Location = new Point(154, 75);
            label13.Name = "label13";
            label13.Size = new Size(11, 17);
            label13.TabIndex = 28;
            label13.Text = ":";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label14.Location = new Point(52, 75);
            label14.Name = "label14";
            label14.Size = new Size(38, 17);
            label14.TabIndex = 27;
            label14.Text = "UHID";
            // 
            // txtAmount
            // 
            txtAmount.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            txtAmount.Location = new Point(176, 214);
            txtAmount.Name = "txtAmount";
            txtAmount.ReadOnly = true;
            txtAmount.Size = new Size(189, 25);
            txtAmount.TabIndex = 26;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(154, 215);
            label7.Name = "label7";
            label7.Size = new Size(11, 17);
            label7.TabIndex = 25;
            label7.Text = ":";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(52, 215);
            label4.Name = "label4";
            label4.Size = new Size(53, 17);
            label4.TabIndex = 24;
            label4.Text = "Amount";
            // 
            // lblCopy
            // 
            lblCopy.AutoSize = true;
            lblCopy.Font = new Font("Segoe UI Emoji", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            lblCopy.ForeColor = SystemColors.MenuHighlight;
            lblCopy.Location = new Point(176, 24);
            lblCopy.Name = "lblCopy";
            lblCopy.Size = new Size(31, 15);
            lblCopy.TabIndex = 22;
            lblCopy.Text = "copy";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblAddress.Location = new Point(176, 154);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(51, 17);
            lblAddress.TabIndex = 21;
            lblAddress.Text = "Gender";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label11.Location = new Point(154, 154);
            label11.Name = "label11";
            label11.Size = new Size(11, 17);
            label11.TabIndex = 20;
            label11.Text = ":";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label12.Location = new Point(52, 154);
            label12.Name = "label12";
            label12.Size = new Size(56, 17);
            label12.TabIndex = 19;
            label12.Text = "Address";
            // 
            // lblMobileNo
            // 
            lblMobileNo.AutoSize = true;
            lblMobileNo.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblMobileNo.Location = new Point(176, 126);
            lblMobileNo.Name = "lblMobileNo";
            lblMobileNo.Size = new Size(51, 17);
            lblMobileNo.TabIndex = 18;
            lblMobileNo.Text = "Gender";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblName.Location = new Point(176, 99);
            lblName.Name = "lblName";
            lblName.Size = new Size(43, 17);
            lblName.TabIndex = 16;
            lblName.Text = "Name";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblID.Location = new Point(176, 51);
            lblID.Name = "lblID";
            lblID.Size = new Size(20, 17);
            lblID.TabIndex = 15;
            lblID.Text = "ID";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(154, 126);
            label6.Name = "label6";
            label6.Size = new Size(11, 17);
            label6.TabIndex = 14;
            label6.Text = ":";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(154, 99);
            label8.Name = "label8";
            label8.Size = new Size(11, 17);
            label8.TabIndex = 12;
            label8.Text = ":";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(154, 51);
            label9.Name = "label9";
            label9.Size = new Size(11, 17);
            label9.TabIndex = 11;
            label9.Text = ":";
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.White;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnSubmit.ForeColor = SystemColors.ActiveCaptionText;
            btnSubmit.Location = new Point(176, 299);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(128, 32);
            btnSubmit.TabIndex = 10;
            btnSubmit.Text = "Payment Now";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(52, 126);
            label2.Name = "label2";
            label2.Size = new Size(71, 17);
            label2.TabIndex = 9;
            label2.Text = "Mobile No";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(52, 99);
            label5.Name = "label5";
            label5.Size = new Size(43, 17);
            label5.TabIndex = 6;
            label5.Text = "Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(52, 51);
            label3.Name = "label3";
            label3.Size = new Size(63, 17);
            label3.TabIndex = 5;
            label3.Text = "Patient ID";
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 418);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(710, 22);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblReLoginMsg
            // 
            lblReLoginMsg.AutoSize = true;
            lblReLoginMsg.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblReLoginMsg.Location = new Point(374, 257);
            lblReLoginMsg.Name = "lblReLoginMsg";
            lblReLoginMsg.Size = new Size(0, 17);
            lblReLoginMsg.TabIndex = 36;
            // 
            // frmPatientPayment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(710, 440);
            Controls.Add(panel1);
            Controls.Add(statusStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmPatientPayment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Patient Payment";
            Load += frmPatientPayment_Load;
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
        private Button btnSubmit;
        private Label label5;
        private Label label3;
        private StatusStrip statusStrip1;
        private Label lblName;
        private Label lblID;
        private Label label8;
        private Label label9;
        private Label lblAddress;
        private Label label11;
        private Label label12;
        private Label lblMobileNo;
        private Label label6;
        private Label label2;
        private Label lblCopy;
        private TextBox txtAmount;
        private Label label7;
        private Label label4;
        private Label label10;
        private Label label13;
        private Label label14;
        private Label lblUHID;
        private Label label15;
        private ComboBox cmbTestType;
        private Label label17;
        private Label label16;
        private ComboBox txtPayType;
        private Label lblReLoginMsg;
    }
}