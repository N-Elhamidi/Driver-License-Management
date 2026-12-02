namespace DVLD.People.Controls
{
    partial class ctrlPersonInformationWithFilter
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
            gbFilter = new GroupBox();
            btnAdd = new Button();
            btnSearch = new Button();
            txtFilterBy = new TextBox();
            cbFilter = new ComboBox();
            lblFindBy = new Label();
            ctrlPersonInformation1 = new ctrlPersonInformation();
            gbFilter.SuspendLayout();
            SuspendLayout();
            // 
            // gbFilter
            // 
            gbFilter.Controls.Add(btnAdd);
            gbFilter.Controls.Add(btnSearch);
            gbFilter.Controls.Add(txtFilterBy);
            gbFilter.Controls.Add(cbFilter);
            gbFilter.Controls.Add(lblFindBy);
            gbFilter.Font = new Font("Microsoft Sans Serif", 12F);
            gbFilter.Location = new Point(13, 19);
            gbFilter.Name = "gbFilter";
            gbFilter.Size = new Size(887, 67);
            gbFilter.TabIndex = 2;
            gbFilter.TabStop = false;
            gbFilter.Text = "Filter";
            // 
            // btnAdd
            // 
            btnAdd.BackgroundImage = Properties.Resources.add_person_user;
            btnAdd.BackgroundImageLayout = ImageLayout.Zoom;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Microsoft Sans Serif", 10F);
            btnAdd.ForeColor = SystemColors.ActiveCaption;
            btnAdd.Location = new Point(612, 24);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(50, 36);
            btnAdd.TabIndex = 42;
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.BackgroundImage = Properties.Resources.search_person;
            btnSearch.BackgroundImageLayout = ImageLayout.Zoom;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Microsoft Sans Serif", 10F);
            btnSearch.ForeColor = SystemColors.ActiveCaption;
            btnSearch.Location = new Point(553, 24);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(50, 36);
            btnSearch.TabIndex = 41;
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtFilterBy
            // 
            txtFilterBy.BorderStyle = BorderStyle.FixedSingle;
            txtFilterBy.Location = new Point(327, 29);
            txtFilterBy.Name = "txtFilterBy";
            txtFilterBy.Size = new Size(207, 26);
            txtFilterBy.TabIndex = 40;
            txtFilterBy.KeyPress += txtFilterBy_KeyPress;
            // 
            // cbFilter
            // 
            cbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFilter.FormattingEnabled = true;
            cbFilter.Items.AddRange(new object[] { "Person ID", "National NO." });
            cbFilter.Location = new Point(101, 27);
            cbFilter.Name = "cbFilter";
            cbFilter.Size = new Size(207, 28);
            cbFilter.TabIndex = 30;
            cbFilter.SelectedIndexChanged += cbFilter_SelectedIndexChanged;
            // 
            // lblFindBy
            // 
            lblFindBy.AutoSize = true;
            lblFindBy.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFindBy.Location = new Point(16, 28);
            lblFindBy.Name = "lblFindBy";
            lblFindBy.Size = new Size(79, 24);
            lblFindBy.TabIndex = 28;
            lblFindBy.Text = "Find By:";
            // 
            // ctrlPersonInformation1
            // 
            ctrlPersonInformation1.BackColor = SystemColors.Window;
            ctrlPersonInformation1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ctrlPersonInformation1.Location = new Point(0, 92);
            ctrlPersonInformation1.Name = "ctrlPersonInformation1";
            ctrlPersonInformation1.Size = new Size(907, 340);
            ctrlPersonInformation1.TabIndex = 3;
            // 
            // ctrlPersonInformationWithFilter
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            Controls.Add(ctrlPersonInformation1);
            Controls.Add(gbFilter);
            Font = new Font("Microsoft Sans Serif", 9F);
            Name = "ctrlPersonInformationWithFilter";
            Size = new Size(913, 447);
            Load += ctrlPersonInformationWithFilter_Load;
            gbFilter.ResumeLayout(false);
            gbFilter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox gbFilter;
        private Label lblFindBy;
        private ComboBox cbFilter;
        private TextBox txtFilterBy;
        private Button btnAdd;
        private Button btnSearch;
        private ctrlPersonInformation ctrlPersonInformation1;
    }
}
