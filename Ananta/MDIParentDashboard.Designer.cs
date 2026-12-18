namespace Ananta
{
    partial class MDIParentDashboard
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MDIParentDashboard));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            menuStrip = new MenuStrip();
            editMenu = new ToolStripMenuItem();
            addNewPatientToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            selectExistingPatientToolStripMenuItem = new ToolStripMenuItem();
            registerPaymentToolStripMenuItem = new ToolStripMenuItem();
            testHistoryToolStripMenuItem = new ToolStripMenuItem();
            toolsMenu = new ToolStripMenuItem();
            helpMenu = new ToolStripMenuItem();
            statusStrip = new StatusStrip();
            toolTip = new ToolTip(components);
            panel1 = new Panel();
            panel9 = new Panel();
            btnTotalTest = new Button();
            btnTodayTest = new Button();
            btnTotalPatient = new Button();
            btnTotalHospital = new Button();
            btnTodayPayment = new Button();
            btnTodayPatient = new Button();
            pictureBox7 = new PictureBox();
            pictureBox9 = new PictureBox();
            pictureBox12 = new PictureBox();
            pictureBox11 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox10 = new PictureBox();
            GVTodayTestReport = new DataGridView();
            panel8 = new Panel();
            btnLogOut = new Button();
            lblName = new Label();
            label7 = new Label();
            panel7 = new Panel();
            label6 = new Label();
            pictureBox6 = new PictureBox();
            panel6 = new Panel();
            pictureBox4 = new PictureBox();
            label4 = new Label();
            panel5 = new Panel();
            label5 = new Label();
            pictureBox5 = new PictureBox();
            panel4 = new Panel();
            label3 = new Label();
            pictureBox3 = new PictureBox();
            panel3 = new Panel();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            panel2 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            menuStrip.SuspendLayout();
            panel1.SuspendLayout();
            panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)GVTodayTestReport).BeginInit();
            panel8.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { editMenu, registerPaymentToolStripMenuItem, testHistoryToolStripMenuItem, toolsMenu, helpMenu });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(7, 2, 0, 2);
            menuStrip.Size = new Size(1370, 24);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "MenuStrip";
            // 
            // editMenu
            // 
            editMenu.DropDownItems.AddRange(new ToolStripItem[] { addNewPatientToolStripMenuItem, toolStripSeparator1, selectExistingPatientToolStripMenuItem });
            editMenu.Name = "editMenu";
            editMenu.Size = new Size(61, 20);
            editMenu.Text = "Patients";
            // 
            // addNewPatientToolStripMenuItem
            // 
            addNewPatientToolStripMenuItem.Name = "addNewPatientToolStripMenuItem";
            addNewPatientToolStripMenuItem.Size = new Size(189, 22);
            addNewPatientToolStripMenuItem.Text = "Add New Patient";
            addNewPatientToolStripMenuItem.Click += addNewPatientToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(186, 6);
            // 
            // selectExistingPatientToolStripMenuItem
            // 
            selectExistingPatientToolStripMenuItem.Name = "selectExistingPatientToolStripMenuItem";
            selectExistingPatientToolStripMenuItem.Size = new Size(189, 22);
            selectExistingPatientToolStripMenuItem.Text = "Select existing Patient";
            selectExistingPatientToolStripMenuItem.Click += selectExistingPatientToolStripMenuItem_Click;
            // 
            // registerPaymentToolStripMenuItem
            // 
            registerPaymentToolStripMenuItem.Name = "registerPaymentToolStripMenuItem";
            registerPaymentToolStripMenuItem.Size = new Size(155, 20);
            registerPaymentToolStripMenuItem.Text = "Registration and Payment";
            registerPaymentToolStripMenuItem.Click += registerPaymentToolStripMenuItem_Click;
            // 
            // testHistoryToolStripMenuItem
            // 
            testHistoryToolStripMenuItem.Name = "testHistoryToolStripMenuItem";
            testHistoryToolStripMenuItem.Size = new Size(146, 20);
            testHistoryToolStripMenuItem.Text = "Test History and Reports";
            testHistoryToolStripMenuItem.Click += testHistoryToolStripMenuItem_Click;
            // 
            // toolsMenu
            // 
            toolsMenu.Name = "toolsMenu";
            toolsMenu.Size = new Size(64, 20);
            toolsMenu.Text = "Account";
            toolsMenu.Click += toolsMenu_Click;
            // 
            // helpMenu
            // 
            helpMenu.Name = "helpMenu";
            helpMenu.Size = new Size(85, 20);
            helpMenu.Text = "My Machine";
            helpMenu.Click += helpMenu_Click;
            // 
            // statusStrip
            // 
            statusStrip.Location = new Point(0, 727);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 16, 0);
            statusStrip.Size = new Size(1370, 22);
            statusStrip.TabIndex = 2;
            statusStrip.Text = "StatusStrip";
            // 
            // panel1
            // 
            panel1.Controls.Add(panel9);
            panel1.Controls.Add(panel8);
            panel1.Controls.Add(panel7);
            panel1.Controls.Add(panel6);
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.ForeColor = Color.White;
            panel1.Location = new Point(0, 24);
            panel1.Name = "panel1";
            panel1.Size = new Size(1370, 703);
            panel1.TabIndex = 4;
            // 
            // panel9
            // 
            panel9.Controls.Add(btnTotalTest);
            panel9.Controls.Add(btnTodayTest);
            panel9.Controls.Add(btnTotalPatient);
            panel9.Controls.Add(btnTotalHospital);
            panel9.Controls.Add(btnTodayPayment);
            panel9.Controls.Add(btnTodayPatient);
            panel9.Controls.Add(pictureBox7);
            panel9.Controls.Add(pictureBox9);
            panel9.Controls.Add(pictureBox12);
            panel9.Controls.Add(pictureBox11);
            panel9.Controls.Add(pictureBox8);
            panel9.Controls.Add(pictureBox10);
            panel9.Controls.Add(GVTodayTestReport);
            panel9.Location = new Point(214, 20);
            panel9.Name = "panel9";
            panel9.Size = new Size(858, 627);
            panel9.TabIndex = 15;
            // 
            // btnTotalTest
            // 
            btnTotalTest.BackColor = Color.Transparent;
            btnTotalTest.FlatAppearance.BorderSize = 0;
            btnTotalTest.FlatStyle = FlatStyle.Flat;
            btnTotalTest.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnTotalTest.ForeColor = Color.White;
            btnTotalTest.Image = Properties.Resources.TatalPatient;
            btnTotalTest.Location = new Point(292, 1);
            btnTotalTest.Name = "btnTotalTest";
            btnTotalTest.Padding = new Padding(10, 10, 0, 0);
            btnTotalTest.Size = new Size(205, 78);
            btnTotalTest.TabIndex = 156;
            btnTotalTest.Text = "Total Test";
            btnTotalTest.TextAlign = ContentAlignment.TopLeft;
            btnTotalTest.UseVisualStyleBackColor = false;
            // 
            // btnTodayTest
            // 
            btnTodayTest.BackColor = Color.Transparent;
            btnTodayTest.FlatAppearance.BorderSize = 0;
            btnTodayTest.FlatStyle = FlatStyle.Flat;
            btnTodayTest.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnTodayTest.ForeColor = Color.White;
            btnTodayTest.Image = Properties.Resources.TatalPatient;
            btnTodayTest.Location = new Point(291, 90);
            btnTodayTest.Name = "btnTodayTest";
            btnTodayTest.Padding = new Padding(10, 10, 0, 0);
            btnTodayTest.Size = new Size(205, 78);
            btnTodayTest.TabIndex = 155;
            btnTodayTest.Text = "Today Test";
            btnTodayTest.TextAlign = ContentAlignment.TopLeft;
            btnTodayTest.UseVisualStyleBackColor = false;
            // 
            // btnTotalPatient
            // 
            btnTotalPatient.BackColor = Color.Transparent;
            btnTotalPatient.FlatAppearance.BorderSize = 0;
            btnTotalPatient.FlatStyle = FlatStyle.Flat;
            btnTotalPatient.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnTotalPatient.ForeColor = Color.White;
            btnTotalPatient.Image = Properties.Resources.TatalPatient;
            btnTotalPatient.Location = new Point(4, 1);
            btnTotalPatient.Name = "btnTotalPatient";
            btnTotalPatient.Padding = new Padding(10, 10, 0, 0);
            btnTotalPatient.Size = new Size(205, 78);
            btnTotalPatient.TabIndex = 154;
            btnTotalPatient.Text = "Total Patient";
            btnTotalPatient.TextAlign = ContentAlignment.TopLeft;
            btnTotalPatient.UseVisualStyleBackColor = false;
            // 
            // btnTotalHospital
            // 
            btnTotalHospital.BackColor = Color.Transparent;
            btnTotalHospital.FlatAppearance.BorderSize = 0;
            btnTotalHospital.FlatStyle = FlatStyle.Flat;
            btnTotalHospital.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnTotalHospital.ForeColor = Color.White;
            btnTotalHospital.Image = Properties.Resources.TatalPatient;
            btnTotalHospital.Location = new Point(581, 1);
            btnTotalHospital.Name = "btnTotalHospital";
            btnTotalHospital.Padding = new Padding(10, 10, 0, 0);
            btnTotalHospital.Size = new Size(205, 78);
            btnTotalHospital.TabIndex = 153;
            btnTotalHospital.Text = "Total Payment";
            btnTotalHospital.TextAlign = ContentAlignment.TopLeft;
            btnTotalHospital.UseVisualStyleBackColor = false;
            // 
            // btnTodayPayment
            // 
            btnTodayPayment.BackColor = Color.Transparent;
            btnTodayPayment.FlatAppearance.BorderSize = 0;
            btnTodayPayment.FlatStyle = FlatStyle.Flat;
            btnTodayPayment.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnTodayPayment.ForeColor = Color.White;
            btnTodayPayment.Image = Properties.Resources.TatalPatient;
            btnTodayPayment.Location = new Point(580, 90);
            btnTodayPayment.Name = "btnTodayPayment";
            btnTodayPayment.Padding = new Padding(10, 10, 0, 0);
            btnTodayPayment.Size = new Size(205, 78);
            btnTodayPayment.TabIndex = 152;
            btnTodayPayment.Text = "Today Payment";
            btnTodayPayment.TextAlign = ContentAlignment.TopLeft;
            btnTodayPayment.UseVisualStyleBackColor = false;
            // 
            // btnTodayPatient
            // 
            btnTodayPatient.BackColor = Color.Transparent;
            btnTodayPatient.FlatAppearance.BorderSize = 0;
            btnTodayPatient.FlatStyle = FlatStyle.Flat;
            btnTodayPatient.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnTodayPatient.ForeColor = Color.White;
            btnTodayPatient.Image = Properties.Resources.TatalPatient;
            btnTodayPatient.Location = new Point(4, 90);
            btnTodayPatient.Name = "btnTodayPatient";
            btnTodayPatient.Padding = new Padding(10, 10, 0, 0);
            btnTodayPatient.Size = new Size(205, 78);
            btnTodayPatient.TabIndex = 151;
            btnTodayPatient.Text = "Today Patient";
            btnTodayPatient.TextAlign = ContentAlignment.TopLeft;
            btnTodayPatient.UseVisualStyleBackColor = false;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(579, 90);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(275, 78);
            pictureBox7.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox7.TabIndex = 14;
            pictureBox7.TabStop = false;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.Location = new Point(291, 90);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(275, 78);
            pictureBox9.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox9.TabIndex = 13;
            pictureBox9.TabStop = false;
            // 
            // pictureBox12
            // 
            pictureBox12.Image = (Image)resources.GetObject("pictureBox12.Image");
            pictureBox12.Location = new Point(4, 90);
            pictureBox12.Name = "pictureBox12";
            pictureBox12.Size = new Size(275, 78);
            pictureBox12.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox12.TabIndex = 12;
            pictureBox12.TabStop = false;
            // 
            // pictureBox11
            // 
            pictureBox11.Image = (Image)resources.GetObject("pictureBox11.Image");
            pictureBox11.Location = new Point(580, 1);
            pictureBox11.Name = "pictureBox11";
            pictureBox11.Size = new Size(275, 78);
            pictureBox11.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox11.TabIndex = 6;
            pictureBox11.TabStop = false;
            // 
            // pictureBox8
            // 
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(292, 1);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(275, 78);
            pictureBox8.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox8.TabIndex = 5;
            pictureBox8.TabStop = false;
            // 
            // pictureBox10
            // 
            pictureBox10.Image = (Image)resources.GetObject("pictureBox10.Image");
            pictureBox10.Location = new Point(5, 1);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(275, 78);
            pictureBox10.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox10.TabIndex = 1;
            pictureBox10.TabStop = false;
            // 
            // GVTodayTestReport
            // 
            GVTodayTestReport.BackgroundColor = Color.SteelBlue;
            GVTodayTestReport.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.LightGray;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.Padding = new Padding(5);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            GVTodayTestReport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            GVTodayTestReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            GVTodayTestReport.DefaultCellStyle = dataGridViewCellStyle2;
            GVTodayTestReport.Location = new Point(-1, 190);
            GVTodayTestReport.Name = "GVTodayTestReport";
            GVTodayTestReport.RowTemplate.Height = 25;
            GVTodayTestReport.Size = new Size(855, 424);
            GVTodayTestReport.TabIndex = 4;
            // 
            // panel8
            // 
            panel8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panel8.Controls.Add(btnLogOut);
            panel8.Controls.Add(lblName);
            panel8.Controls.Add(label7);
            panel8.Location = new Point(1076, 4);
            panel8.Name = "panel8";
            panel8.Size = new Size(294, 54);
            panel8.TabIndex = 14;
            // 
            // btnLogOut
            // 
            btnLogOut.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogOut.BackColor = Color.Transparent;
            btnLogOut.FlatAppearance.BorderSize = 0;
            btnLogOut.FlatStyle = FlatStyle.Flat;
            btnLogOut.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnLogOut.Image = Properties.Resources.logout__2_;
            btnLogOut.Location = new Point(253, 7);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(35, 35);
            btnLogOut.TabIndex = 2;
            btnLogOut.TabStop = false;
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblName.Location = new Point(75, 8);
            lblName.Name = "lblName";
            lblName.Size = new Size(50, 17);
            lblName.TabIndex = 13;
            lblName.Text = "Name :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(7, 8);
            label7.Name = "label7";
            label7.Size = new Size(50, 17);
            label7.TabIndex = 12;
            label7.Text = "Name :";
            // 
            // panel7
            // 
            panel7.BackColor = Color.White;
            panel7.Controls.Add(label6);
            panel7.Controls.Add(pictureBox6);
            panel7.Cursor = Cursors.Hand;
            panel7.ForeColor = Color.WhiteSmoke;
            panel7.Location = new Point(12, 550);
            panel7.Name = "panel7";
            panel7.Size = new Size(187, 101);
            panel7.TabIndex = 11;
            panel7.Click += panel7_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(48, 77);
            label6.Name = "label6";
            label6.Size = new Size(89, 17);
            label6.TabIndex = 5;
            label6.Text = "My Machines";
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(48, -7);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(90, 90);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 4;
            pictureBox6.TabStop = false;
            pictureBox6.Click += panel7_Click;
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.Controls.Add(pictureBox4);
            panel6.Controls.Add(label4);
            panel6.Cursor = Cursors.Hand;
            panel6.ForeColor = Color.WhiteSmoke;
            panel6.Location = new Point(12, 231);
            panel6.Name = "panel6";
            panel6.Size = new Size(187, 101);
            panel6.TabIndex = 10;
            panel6.Click += panel1_Click_1;
            panel6.Paint += panel6_Paint;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(48, -7);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(90, 90);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 2;
            pictureBox4.TabStop = false;
            pictureBox4.Click += panel1_Click_1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(9, 80);
            label4.Name = "label4";
            label4.Size = new Size(168, 17);
            label4.TabIndex = 1;
            label4.Text = "Registration and Payment";
            label4.Click += panel1_Click_1;
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(label5);
            panel5.Controls.Add(pictureBox5);
            panel5.Cursor = Cursors.Hand;
            panel5.ForeColor = Color.WhiteSmoke;
            panel5.Location = new Point(12, 444);
            panel5.Name = "panel5";
            panel5.Size = new Size(187, 101);
            panel5.TabIndex = 9;
            panel5.Click += panel5_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(66, 78);
            label5.Name = "label5";
            label5.Size = new Size(58, 17);
            label5.TabIndex = 4;
            label5.Text = "Account";
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(48, -9);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(90, 90);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 3;
            pictureBox5.TabStop = false;
            pictureBox5.Click += panel5_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(label3);
            panel4.Controls.Add(pictureBox3);
            panel4.Cursor = Cursors.Hand;
            panel4.ForeColor = Color.WhiteSmoke;
            panel4.Location = new Point(12, 337);
            panel4.Name = "panel4";
            panel4.Size = new Size(187, 101);
            panel4.TabIndex = 8;
            panel4.Click += panel4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(16, 76);
            label3.Name = "label3";
            label3.Size = new Size(161, 17);
            label3.TabIndex = 3;
            label3.Text = "Test History and Reports";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(48, -8);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(90, 90);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            pictureBox3.Click += panel4_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(label2);
            panel3.Controls.Add(pictureBox2);
            panel3.Cursor = Cursors.Hand;
            panel3.ForeColor = Color.WhiteSmoke;
            panel3.Location = new Point(12, 125);
            panel3.Name = "panel3";
            panel3.Size = new Size(187, 101);
            panel3.TabIndex = 7;
            panel3.Click += panel1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(24, 76);
            label2.Name = "label2";
            label2.Size = new Size(145, 17);
            label2.TabIndex = 3;
            label2.Text = "Select existing Patient";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(48, -8);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(90, 90);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            pictureBox2.Click += panel1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pictureBox1);
            panel2.Cursor = Cursors.Hand;
            panel2.ForeColor = Color.WhiteSmoke;
            panel2.Location = new Point(12, 20);
            panel2.Name = "panel2";
            panel2.Size = new Size(187, 101);
            panel2.TabIndex = 6;
            panel2.Click += panel2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(37, 78);
            label1.Name = "label1";
            label1.Size = new Size(112, 17);
            label1.TabIndex = 1;
            label1.Text = "Add New Patient";
            label1.Click += panel2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Frame_1;
            pictureBox1.Location = new Point(48, -8);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(90, 90);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += panel2_Click;
            // 
            // MDIParentDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(1370, 749);
            Controls.Add(panel1);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            MainMenuStrip = menuStrip;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "MDIParentDashboard";
            Text = "Dashboard ";
            WindowState = FormWindowState.Maximized;
            Load += MDIParentDashboard_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            panel1.ResumeLayout(false);
            panel9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)GVTodayTestReport).EndInit();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion


        private MenuStrip menuStrip;
        private StatusStrip statusStrip;
        private ToolStripMenuItem editMenu;
        private ToolStripMenuItem toolsMenu;
        private ToolStripMenuItem helpMenu;
        private ToolTip toolTip;
        private ToolStripMenuItem addNewPatientToolStripMenuItem;
        private ToolStripMenuItem testHistoryToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem selectExistingPatientToolStripMenuItem;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label4;
        private ToolStripMenuItem registerPaymentToolStripMenuItem;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Panel panel7;
        private Panel panel6;
        private Panel panel5;
        private Label lblName;
        private Label label7;
        private Panel panel8;
        private Panel panel9;
        private Button btnTotalTest11;
        private Button btnTotalHospital;
        private DataGridView GVTodayTestReport;
        private Button btnLogOut;
        private PictureBox pictureBox11;
        private PictureBox pictureBox8;
        private PictureBox pictureBox10;
        private PictureBox pictureBox7;
        private PictureBox pictureBox9;
        private PictureBox pictureBox12;
        private Button btnTodayPatient;
        private Button btnTodayPayment;
        private Button btnTotalTest;
        private Button btnTodayTest;
        private Button btnTotalPatient;
        private Button button3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox2;
        private Label label6;
        private PictureBox pictureBox6;
        private Label label5;
        private PictureBox pictureBox5;
        private Label label3;
        private PictureBox pictureBox3;
        private Label label2;
    }
}



