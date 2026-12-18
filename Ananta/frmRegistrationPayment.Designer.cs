namespace Ananta
{
    partial class frmRegistrationPayment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRegistrationPayment));
            statusStrip1 = new StatusStrip();
            label1 = new Label();
            groupBox1 = new GroupBox();
            GridView_PatientList = new DataGridView();
            panel1 = new Panel();
            txtSeach = new TextBox();
            label2 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)GridView_PatientList).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 466);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1214, 22);
            statusStrip1.TabIndex = 11;
            statusStrip1.Text = "statusStrip1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(12, 17);
            label1.Name = "label1";
            label1.Size = new Size(166, 15);
            label1.TabIndex = 1;
            label1.Text = "Registration And Payment List";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(GridView_PatientList);
            groupBox1.Location = new Point(14, 38);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1162, 383);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // GridView_PatientList
            // 
            GridView_PatientList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            GridView_PatientList.Location = new Point(10, 18);
            GridView_PatientList.Name = "GridView_PatientList";
            GridView_PatientList.RowTemplate.Height = 25;
            GridView_PatientList.Size = new Size(1140, 355);
            GridView_PatientList.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Window;
            panel1.Controls.Add(txtSeach);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(15, 16);
            panel1.Name = "panel1";
            panel1.Size = new Size(1186, 434);
            panel1.TabIndex = 10;
            // 
            // txtSeach
            // 
            txtSeach.Location = new Point(864, 14);
            txtSeach.Multiline = true;
            txtSeach.Name = "txtSeach";
            txtSeach.Size = new Size(312, 28);
            txtSeach.TabIndex = 3;
            txtSeach.TextChanged += txtSeach_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(810, 22);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 2;
            label2.Text = "Search";
            // 
            // frmRegistrationPayment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(1214, 488);
            Controls.Add(statusStrip1);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(1230, 527);
            MinimizeBox = false;
            MinimumSize = new Size(1230, 527);
            Name = "frmRegistrationPayment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registration And Payment List";
            Load += frmRegistrationPayment_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)GridView_PatientList).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private Label label1;
        private GroupBox groupBox1;
        private DataGridView GridView_PatientList;
        private Panel panel1;
        private TextBox txtSeach;
        private Label label2;
    }
}