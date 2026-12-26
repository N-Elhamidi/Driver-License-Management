namespace DVLD.Users.Controls
{
    partial class ctrlUserInformation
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ctrlPersonInformation1 = new DVLD.People.Controls.ctrlPersonInformation();
            gbLoginInformation = new GroupBox();
            lblUserID = new Label();
            lblUsername = new Label();
            lblIsActive = new Label();
            lblUserIDResult = new Label();
            lblUsernameResult = new Label();
            lblIsActiveResult = new Label();
            gbLoginInformation.SuspendLayout();
            SuspendLayout();
            // 
            // ctrlPersonInformation1
            // 
            ctrlPersonInformation1.BackColor = SystemColors.Window;
            ctrlPersonInformation1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ctrlPersonInformation1.Location = new Point(3, 3);
            ctrlPersonInformation1.Name = "ctrlPersonInformation1";
            ctrlPersonInformation1.Size = new Size(907, 340);
            ctrlPersonInformation1.TabIndex = 0;
            // 
            // gbLoginInformation
            // 
            gbLoginInformation.Controls.Add(lblIsActiveResult);
            gbLoginInformation.Controls.Add(lblUsernameResult);
            gbLoginInformation.Controls.Add(lblUserIDResult);
            gbLoginInformation.Controls.Add(lblIsActive);
            gbLoginInformation.Controls.Add(lblUsername);
            gbLoginInformation.Controls.Add(lblUserID);
            gbLoginInformation.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbLoginInformation.Location = new Point(15, 345);
            gbLoginInformation.Name = "gbLoginInformation";
            gbLoginInformation.Size = new Size(890, 106);
            gbLoginInformation.TabIndex = 1;
            gbLoginInformation.TabStop = false;
            gbLoginInformation.Text = "Login Information";
            // 
            // lblUserID
            // 
            lblUserID.AutoSize = true;
            lblUserID.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserID.Location = new Point(101, 53);
            lblUserID.Name = "lblUserID";
            lblUserID.Size = new Size(86, 24);
            lblUserID.TabIndex = 0;
            lblUserID.Text = "User ID : ";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(320, 53);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(112, 24);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username : ";
            // 
            // lblIsActive
            // 
            lblIsActive.AutoSize = true;
            lblIsActive.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIsActive.Location = new Point(565, 53);
            lblIsActive.Name = "lblIsActive";
            lblIsActive.Size = new Size(94, 24);
            lblIsActive.TabIndex = 2;
            lblIsActive.Text = "Is Active : ";
            // 
            // lblUserIDResult
            // 
            lblUserIDResult.AutoSize = true;
            lblUserIDResult.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserIDResult.Location = new Point(182, 53);
            lblUserIDResult.Name = "lblUserIDResult";
            lblUserIDResult.Size = new Size(42, 24);
            lblUserIDResult.TabIndex = 3;
            lblUserIDResult.Text = "N/A";
            // 
            // lblUsernameResult
            // 
            lblUsernameResult.AutoSize = true;
            lblUsernameResult.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsernameResult.Location = new Point(426, 53);
            lblUsernameResult.Name = "lblUsernameResult";
            lblUsernameResult.Size = new Size(42, 24);
            lblUsernameResult.TabIndex = 4;
            lblUsernameResult.Text = "N/A";
            // 
            // lblIsActiveResult
            // 
            lblIsActiveResult.AutoSize = true;
            lblIsActiveResult.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIsActiveResult.Location = new Point(656, 53);
            lblIsActiveResult.Name = "lblIsActiveResult";
            lblIsActiveResult.Size = new Size(42, 24);
            lblIsActiveResult.TabIndex = 5;
            lblIsActiveResult.Text = "N/A";
            // 
            // ctrlUserInformation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            Controls.Add(gbLoginInformation);
            Controls.Add(ctrlPersonInformation1);
            Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "ctrlUserInformation";
            Size = new Size(913, 457);
            gbLoginInformation.ResumeLayout(false);
            gbLoginInformation.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private People.Controls.ctrlPersonInformation ctrlPersonInformation1;
        private GroupBox gbLoginInformation;
        private Label lblUserID;
        private Label lblIsActive;
        private Label lblUsername;
        private Label lblIsActiveResult;
        private Label lblUsernameResult;
        private Label lblUserIDResult;
    }
}
