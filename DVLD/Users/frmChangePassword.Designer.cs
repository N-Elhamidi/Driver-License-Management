namespace DVLD.Users
{
    partial class frmChangePassword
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
            ctrlUserInformation1 = new DVLD.Users.Controls.ctrlUserInformation();
            lblCurrentPassword = new Label();
            lblNewPassword = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            txtCurrentPassword = new TextBox();
            txtNewPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            pbClose = new PictureBox();
            btnClose = new Button();
            pbSave = new PictureBox();
            btnSave = new Button();
            gbPassword = new GroupBox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbClose).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbSave).BeginInit();
            gbPassword.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // ctrlUserInformation1
            // 
            ctrlUserInformation1.BackColor = SystemColors.Window;
            ctrlUserInformation1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ctrlUserInformation1.Location = new Point(7, 12);
            ctrlUserInformation1.Name = "ctrlUserInformation1";
            ctrlUserInformation1.Size = new Size(913, 457);
            ctrlUserInformation1.TabIndex = 0;
            // 
            // lblCurrentPassword
            // 
            lblCurrentPassword.AutoSize = true;
            lblCurrentPassword.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCurrentPassword.Location = new Point(97, 4);
            lblCurrentPassword.Name = "lblCurrentPassword";
            lblCurrentPassword.Size = new Size(159, 24);
            lblCurrentPassword.TabIndex = 1;
            lblCurrentPassword.Text = "Current Password";
            // 
            // lblNewPassword
            // 
            lblNewPassword.AutoSize = true;
            lblNewPassword.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNewPassword.Location = new Point(353, 4);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new Size(136, 24);
            lblNewPassword.TabIndex = 2;
            lblNewPassword.Text = "New Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(580, 4);
            label2.Name = "label2";
            label2.Size = new Size(162, 24);
            label2.TabIndex = 3;
            label2.Text = "Confirm Password";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.password;
            pictureBox1.Location = new Point(296, 26);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(30, 25);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.password;
            pictureBox2.Location = new Point(51, 26);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(30, 25);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.password;
            pictureBox3.Location = new Point(536, 26);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(30, 25);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 6;
            pictureBox3.TabStop = false;
            // 
            // txtCurrentPassword
            // 
            txtCurrentPassword.BorderStyle = BorderStyle.FixedSingle;
            txtCurrentPassword.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCurrentPassword.Location = new Point(87, 30);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.Size = new Size(177, 21);
            txtCurrentPassword.TabIndex = 42;
            txtCurrentPassword.UseSystemPasswordChar = true;
            txtCurrentPassword.Validating += txtCurrentPassword_Validating;
            // 
            // txtNewPassword
            // 
            txtNewPassword.BorderStyle = BorderStyle.FixedSingle;
            txtNewPassword.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNewPassword.Location = new Point(332, 30);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(177, 21);
            txtNewPassword.TabIndex = 43;
            txtNewPassword.UseSystemPasswordChar = true;
            txtNewPassword.Validating += txtNewPassword_Validating;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmPassword.Location = new Point(572, 30);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(177, 21);
            txtConfirmPassword.TabIndex = 44;
            txtConfirmPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.Validating += txtConfirmPassword_Validating;
            // 
            // pbClose
            // 
            pbClose.Image = Properties.Resources.cancel;
            pbClose.Location = new Point(651, 583);
            pbClose.Name = "pbClose";
            pbClose.Size = new Size(35, 25);
            pbClose.SizeMode = PictureBoxSizeMode.Zoom;
            pbClose.TabIndex = 46;
            pbClose.TabStop = false;
            // 
            // btnClose
            // 
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.CausesValidation = false;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(649, 579);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(127, 33);
            btnClose.TabIndex = 45;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // pbSave
            // 
            pbSave.Image = Properties.Resources.save;
            pbSave.Location = new Point(785, 583);
            pbSave.Name = "pbSave";
            pbSave.Size = new Size(35, 25);
            pbSave.SizeMode = PictureBoxSizeMode.Zoom;
            pbSave.TabIndex = 48;
            pbSave.TabStop = false;
            // 
            // btnSave
            // 
            btnSave.BackgroundImageLayout = ImageLayout.Center;
            btnSave.FlatStyle = FlatStyle.Popup;
            btnSave.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSave.ImageAlign = ContentAlignment.MiddleLeft;
            btnSave.Location = new Point(782, 579);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(127, 33);
            btnSave.TabIndex = 47;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // gbPassword
            // 
            gbPassword.Controls.Add(txtConfirmPassword);
            gbPassword.Controls.Add(txtNewPassword);
            gbPassword.Controls.Add(txtCurrentPassword);
            gbPassword.Controls.Add(pictureBox3);
            gbPassword.Controls.Add(pictureBox2);
            gbPassword.Controls.Add(pictureBox1);
            gbPassword.Controls.Add(label2);
            gbPassword.Controls.Add(lblNewPassword);
            gbPassword.Controls.Add(lblCurrentPassword);
            gbPassword.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbPassword.Location = new Point(21, 479);
            gbPassword.Name = "gbPassword";
            gbPassword.Size = new Size(892, 73);
            gbPassword.TabIndex = 49;
            gbPassword.TabStop = false;
            gbPassword.Text = "Password";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmChangePassword
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            CancelButton = btnClose;
            ClientSize = new Size(923, 624);
            Controls.Add(gbPassword);
            Controls.Add(pbSave);
            Controls.Add(btnSave);
            Controls.Add(pbClose);
            Controls.Add(btnClose);
            Controls.Add(ctrlUserInformation1);
            Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmChangePassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Change Password";
            Load += frmChangePassword_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbClose).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbSave).EndInit();
            gbPassword.ResumeLayout(false);
            gbPassword.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Controls.ctrlUserInformation ctrlUserInformation1;
        private Label lblCurrentPassword;
        private Label lblNewPassword;
        private Label label2;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private TextBox txtCurrentPassword;
        private TextBox txtNewPassword;
        private TextBox txtConfirmPassword;
        private PictureBox pbClose;
        private Button btnClose;
        private PictureBox pbSave;
        private Button btnSave;
        private GroupBox gbPassword;
        private ErrorProvider errorProvider1;
    }
}