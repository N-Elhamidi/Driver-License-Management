using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DVLD.Users
{
    public partial class frmUserInfo : Form
    {
        private int _UserID;
        public frmUserInfo(int UserID)
        {
            InitializeComponent();
            this._UserID = UserID;
        }

        private void frmUserInfo_Load(object sender, EventArgs e)
        {
            if (!ctrlUserInformation1.LoadUserData(_UserID))
            {
                MessageBox.Show("User with ID: " + _UserID + " not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
         }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
