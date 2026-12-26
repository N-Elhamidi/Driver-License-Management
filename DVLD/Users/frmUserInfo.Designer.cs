namespace DVLD.Users
{
    partial class frmUserInfo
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
            ctrlUserInformation1 = new DVLD.Users.Controls.ctrlUserInformation();
            btnClose = new Button();
            pbClose = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbClose).BeginInit();
            SuspendLayout();
            // 
            // ctrlUserInformation1
            // 
            ctrlUserInformation1.BackColor = SystemColors.Window;
            ctrlUserInformation1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ctrlUserInformation1.Location = new Point(9, -2);
            ctrlUserInformation1.Name = "ctrlUserInformation1";
            ctrlUserInformation1.Size = new Size(914, 460);
            ctrlUserInformation1.TabIndex = 0;
            // 
            // btnClose
            // 
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(796, 464);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(119, 33);
            btnClose.TabIndex = 38;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // pbClose
            // 
            pbClose.Image = Properties.Resources.cancel;
            pbClose.Location = new Point(801, 468);
            pbClose.Name = "pbClose";
            pbClose.Size = new Size(30, 25);
            pbClose.SizeMode = PictureBoxSizeMode.Zoom;
            pbClose.TabIndex = 40;
            pbClose.TabStop = false;
            // 
            // frmUserInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            CancelButton = btnClose;
            ClientSize = new Size(932, 514);
            Controls.Add(pbClose);
            Controls.Add(btnClose);
            Controls.Add(ctrlUserInformation1);
            Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmUserInfo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User Information";
            Load += frmUserInfo_Load;
            ((System.ComponentModel.ISupportInitialize)pbClose).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Controls.ctrlUserInformation ctrlUserInformation1;
        private Button btnClose;
        private PictureBox pbClose;
    }
}