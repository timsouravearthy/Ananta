namespace Ananta
{
    partial class frmTestHistory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTestHistory));
            statusStrip1 = new StatusStrip();
            groupBox1 = new GroupBox();
            GridView_PatientList = new DataGridView();
            panel1 = new Panel();
            label5 = new Label();
            groupBox2 = new GroupBox();
            btnSubmit = new Button();
            label3 = new Label();
            EndDate = new DateTimePicker();
            StartDate = new DateTimePicker();
            label4 = new Label();
            txtSeach = new TextBox();
            label2 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)GridView_PatientList).BeginInit();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 624);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1230, 22);
            statusStrip1.TabIndex = 9;
            statusStrip1.Text = "statusStrip1";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(GridView_PatientList);
            groupBox1.Location = new Point(14, 74);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1183, 510);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // GridView_PatientList
            // 
            GridView_PatientList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            GridView_PatientList.Location = new Point(10, 18);
            GridView_PatientList.Name = "GridView_PatientList";
            GridView_PatientList.RowTemplate.Height = 25;
            GridView_PatientList.Size = new Size(1164, 476);
            GridView_PatientList.TabIndex = 0;
            GridView_PatientList.CellContentDoubleClick += GridView_PatientList_CellContentDoubleClick;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Window;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(txtSeach);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(11, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(1210, 597);
            panel1.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(438, 9);
            label5.Name = "label5";
            label5.Size = new Size(140, 15);
            label5.TabIndex = 10;
            label5.Text = "Search By Datetime Filter";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnSubmit);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(EndDate);
            groupBox2.Controls.Add(StartDate);
            groupBox2.Controls.Add(label4);
            groupBox2.Location = new Point(431, 18);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(543, 58);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            // 
            // btnSubmit
            // 
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI Emoji", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnSubmit.Location = new Point(453, 18);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(75, 29);
            btnSubmit.TabIndex = 8;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(18, 27);
            label3.Name = "label3";
            label3.Size = new Size(32, 15);
            label3.TabIndex = 4;
            label3.Text = "Start";
            // 
            // EndDate
            // 
            EndDate.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            EndDate.Location = new Point(283, 24);
            EndDate.Name = "EndDate";
            EndDate.Size = new Size(141, 23);
            EndDate.TabIndex = 7;
            // 
            // StartDate
            // 
            StartDate.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            StartDate.Location = new Point(69, 24);
            StartDate.Name = "StartDate";
            StartDate.Size = new Size(141, 23);
            StartDate.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(234, 27);
            label4.Name = "label4";
            label4.Size = new Size(27, 15);
            label4.TabIndex = 6;
            label4.Text = "End";
            // 
            // txtSeach
            // 
            txtSeach.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            txtSeach.Location = new Point(14, 45);
            txtSeach.Multiline = true;
            txtSeach.Name = "txtSeach";
            txtSeach.Size = new Size(411, 28);
            txtSeach.TabIndex = 3;
            txtSeach.TextChanged += txtSeach_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(14, 19);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 2;
            label2.Text = "Search";
            // 
            // frmTestHistory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(1230, 646);
            Controls.Add(statusStrip1);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(1246, 685);
            MinimizeBox = false;
            MinimumSize = new Size(1246, 685);
            Name = "frmTestHistory";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Test History";
            Load += frmTestHistory_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)GridView_PatientList).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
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
        private DateTimePicker EndDate;
        private Label label4;
        private DateTimePicker StartDate;
        private Label label3;
        private Button btnSubmit;
        private GroupBox groupBox2;
        private Label label5;
    }
}