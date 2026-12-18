namespace Ananta
{
    partial class frmControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmControl));
            CloseNotepad = new Button();
            btnOpenNotepad = new Button();
            SuspendLayout();
            // 
            // CloseNotepad
            // 
            CloseNotepad.Location = new Point(227, 70);
            CloseNotepad.Name = "CloseNotepad";
            CloseNotepad.Size = new Size(121, 41);
            CloseNotepad.TabIndex = 3;
            CloseNotepad.Text = "Close MaxPulse";
            CloseNotepad.UseVisualStyleBackColor = true;
            CloseNotepad.Click += CloseNotepad_Click;
            // 
            // btnOpenNotepad
            // 
            btnOpenNotepad.Location = new Point(69, 70);
            btnOpenNotepad.Name = "btnOpenNotepad";
            btnOpenNotepad.Size = new Size(121, 41);
            btnOpenNotepad.TabIndex = 2;
            btnOpenNotepad.Text = "Open MaxPulse";
            btnOpenNotepad.UseVisualStyleBackColor = true;
            btnOpenNotepad.Click += btnOpenNotepad_Click;
            // 
            // frmControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(457, 177);
            Controls.Add(CloseNotepad);
            Controls.Add(btnOpenNotepad);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmControl";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Control";
            ResumeLayout(false);
        }

        #endregion

        private Button CloseNotepad;
        private Button btnOpenNotepad;
    }
}