namespace DVLD.Users
{
    partial class frmManageUsers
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblManageUsersHeader = new Label();
            lblFilterBy = new Label();
            txtFilterBy = new TextBox();
            cbFilter = new ComboBox();
            dgvListUsers = new DataGridView();
            cmsUsers = new ContextMenuStrip(components);
            tsmiShowDetails = new ToolStripMenuItem();
            tsmiAddNewUser = new ToolStripMenuItem();
            tsmiEdit = new ToolStripMenuItem();
            tsmiDelete = new ToolStripMenuItem();
            tsmiChangePassword = new ToolStripMenuItem();
            lblTotalRecordsResult = new Label();
            lblTotalRecords = new Label();
            pictureBox2 = new PictureBox();
            btnClose = new Button();
            btnAddNewUser = new Button();
            cbIsActive = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvListUsers).BeginInit();
            cmsUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lblManageUsersHeader
            // 
            lblManageUsersHeader.AutoSize = true;
            lblManageUsersHeader.BackColor = SystemColors.Window;
            lblManageUsersHeader.FlatStyle = FlatStyle.System;
            lblManageUsersHeader.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblManageUsersHeader.ForeColor = SystemColors.WindowText;
            lblManageUsersHeader.Location = new Point(522, 19);
            lblManageUsersHeader.Name = "lblManageUsersHeader";
            lblManageUsersHeader.Size = new Size(236, 37);
            lblManageUsersHeader.TabIndex = 2;
            lblManageUsersHeader.Text = "Manage Users";
            // 
            // lblFilterBy
            // 
            lblFilterBy.AutoSize = true;
            lblFilterBy.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFilterBy.Location = new Point(12, 106);
            lblFilterBy.Name = "lblFilterBy";
            lblFilterBy.Size = new Size(82, 24);
            lblFilterBy.TabIndex = 6;
            lblFilterBy.Text = "Filter By:";
            // 
            // txtFilterBy
            // 
            txtFilterBy.BorderStyle = BorderStyle.FixedSingle;
            txtFilterBy.Location = new Point(303, 108);
            txtFilterBy.Name = "txtFilterBy";
            txtFilterBy.Size = new Size(177, 21);
            txtFilterBy.TabIndex = 41;
            txtFilterBy.Visible = false;
            txtFilterBy.TextChanged += txtFilterBy_TextChanged;
            txtFilterBy.KeyPress += txtFilterBy_KeyPress;
            // 
            // cbFilter
            // 
            cbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFilter.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbFilter.FormattingEnabled = true;
            cbFilter.Items.AddRange(new object[] { "None", "User ID", "Username", "Person ID", "Full Name", "Is Active" });
            cbFilter.Location = new Point(117, 106);
            cbFilter.Name = "cbFilter";
            cbFilter.Size = new Size(161, 26);
            cbFilter.TabIndex = 40;
            cbFilter.SelectedIndexChanged += cbFilter_SelectedIndexChanged;
            // 
            // dgvListUsers
            // 
            dgvListUsers.AllowUserToAddRows = false;
            dgvListUsers.AllowUserToDeleteRows = false;
            dgvListUsers.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = Color.AliceBlue;
            dataGridViewCellStyle1.ForeColor = SystemColors.ActiveCaptionText;
            dgvListUsers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvListUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvListUsers.BackgroundColor = Color.White;
            dgvListUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.CornflowerBlue;
            dataGridViewCellStyle2.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvListUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvListUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListUsers.ContextMenuStrip = cmsUsers;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvListUsers.DefaultCellStyle = dataGridViewCellStyle3;
            dgvListUsers.EnableHeadersVisualStyles = false;
            dgvListUsers.GridColor = SystemColors.ActiveCaptionText;
            dgvListUsers.Location = new Point(10, 138);
            dgvListUsers.Name = "dgvListUsers";
            dgvListUsers.ReadOnly = true;
            dgvListUsers.RowHeadersVisible = false;
            dgvListUsers.RowHeadersWidth = 51;
            dgvListUsers.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvListUsers.RowTemplate.Height = 35;
            dgvListUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvListUsers.Size = new Size(1275, 422);
            dgvListUsers.TabIndex = 42;
            // 
            // cmsUsers
            // 
            cmsUsers.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmsUsers.ImageScalingSize = new Size(30, 30);
            cmsUsers.Items.AddRange(new ToolStripItem[] { tsmiShowDetails, tsmiAddNewUser, tsmiEdit, tsmiDelete, tsmiChangePassword });
            cmsUsers.Name = "cmsPeople";
            cmsUsers.Size = new Size(199, 206);
            // 
            // tsmiShowDetails
            // 
            tsmiShowDetails.Image = Properties.Resources.show_details;
            tsmiShowDetails.Name = "tsmiShowDetails";
            tsmiShowDetails.Size = new Size(198, 36);
            tsmiShowDetails.Text = "Show Details";
            tsmiShowDetails.Click += tsmiShowDetails_Click;
            // 
            // tsmiAddNewUser
            // 
            tsmiAddNewUser.Image = Properties.Resources.add_new_person;
            tsmiAddNewUser.Name = "tsmiAddNewUser";
            tsmiAddNewUser.Size = new Size(198, 36);
            tsmiAddNewUser.Text = "Add New User";
            // 
            // tsmiEdit
            // 
            tsmiEdit.Image = Properties.Resources.edit_person;
            tsmiEdit.Name = "tsmiEdit";
            tsmiEdit.Size = new Size(198, 36);
            tsmiEdit.Text = "Edit";
            // 
            // tsmiDelete
            // 
            tsmiDelete.Image = Properties.Resources.delete_person;
            tsmiDelete.Name = "tsmiDelete";
            tsmiDelete.Size = new Size(198, 36);
            tsmiDelete.Text = "Delete";
            tsmiDelete.Click += tsmiDelete_Click;
            // 
            // tsmiChangePassword
            // 
            tsmiChangePassword.Image = Properties.Resources.password;
            tsmiChangePassword.Name = "tsmiChangePassword";
            tsmiChangePassword.Size = new Size(198, 36);
            tsmiChangePassword.Text = "Change Password";
            tsmiChangePassword.Click += tsmiChangePassword_Click;
            // 
            // lblTotalRecordsResult
            // 
            lblTotalRecordsResult.AutoSize = true;
            lblTotalRecordsResult.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalRecordsResult.Location = new Point(139, 563);
            lblTotalRecordsResult.Name = "lblTotalRecordsResult";
            lblTotalRecordsResult.Size = new Size(36, 20);
            lblTotalRecordsResult.TabIndex = 44;
            lblTotalRecordsResult.Text = "???";
            // 
            // lblTotalRecords
            // 
            lblTotalRecords.AutoSize = true;
            lblTotalRecords.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalRecords.Location = new Point(10, 563);
            lblTotalRecords.Name = "lblTotalRecords";
            lblTotalRecords.Size = new Size(112, 20);
            lblTotalRecords.TabIndex = 43;
            lblTotalRecords.Text = "Total Records:";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.cancel;
            pictureBox2.Location = new Point(1161, 570);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(35, 25);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 46;
            pictureBox2.TabStop = false;
            // 
            // btnClose
            // 
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.FlatStyle = FlatStyle.Popup;
            btnClose.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(1158, 566);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(127, 33);
            btnClose.TabIndex = 45;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnAddNewUser
            // 
            btnAddNewUser.BackgroundImage = Properties.Resources.add_user_1;
            btnAddNewUser.BackgroundImageLayout = ImageLayout.Zoom;
            btnAddNewUser.FlatStyle = FlatStyle.Flat;
            btnAddNewUser.Location = new Point(1221, 100);
            btnAddNewUser.Name = "btnAddNewUser";
            btnAddNewUser.Size = new Size(63, 35);
            btnAddNewUser.TabIndex = 47;
            btnAddNewUser.UseVisualStyleBackColor = true;
            // 
            // cbIsActive
            // 
            cbIsActive.DropDownStyle = ComboBoxStyle.DropDownList;
            cbIsActive.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbIsActive.FormattingEnabled = true;
            cbIsActive.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbIsActive.Location = new Point(303, 106);
            cbIsActive.Name = "cbIsActive";
            cbIsActive.Size = new Size(110, 26);
            cbIsActive.TabIndex = 48;
            cbIsActive.Visible = false;
            cbIsActive.SelectedIndexChanged += cbIsActive_SelectedIndexChanged;
            // 
            // frmManageUsers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            CancelButton = btnClose;
            ClientSize = new Size(1296, 622);
            Controls.Add(cbIsActive);
            Controls.Add(btnAddNewUser);
            Controls.Add(pictureBox2);
            Controls.Add(btnClose);
            Controls.Add(lblTotalRecordsResult);
            Controls.Add(lblTotalRecords);
            Controls.Add(dgvListUsers);
            Controls.Add(txtFilterBy);
            Controls.Add(cbFilter);
            Controls.Add(lblFilterBy);
            Controls.Add(lblManageUsersHeader);
            Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmManageUsers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manage Users";
            Load += frmManageUsers_Load;
            ((System.ComponentModel.ISupportInitialize)dgvListUsers).EndInit();
            cmsUsers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblManageUsersHeader;
        private Label lblFilterBy;
        private TextBox txtFilterBy;
        private ComboBox cbFilter;
        private DataGridView dgvListUsers;
        private Label lblTotalRecordsResult;
        private Label lblTotalRecords;
        private PictureBox pictureBox2;
        private Button btnClose;
        private Button btnAddNewUser;
        private ContextMenuStrip cmsUsers;
        private ToolStripMenuItem tsmiShowDetails;
        private ToolStripMenuItem tsmiAddNewUser;
        private ToolStripMenuItem tsmiEdit;
        private ToolStripMenuItem tsmiDelete;
        private ToolStripMenuItem tsmiChangePassword;
        private ComboBox cbIsActive;
    }
}