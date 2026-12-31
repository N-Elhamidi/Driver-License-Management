using DVLD.People;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DVLD.Users
{
    public partial class frmManageUsers : Form
    {
        private DataTable _dtUsers;
        public frmManageUsers()
        {
            InitializeComponent();
        }

        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            _SetDataView();

        }

        private void _SetDataView()
        {
            _dtUsers = clsUser.GetAllUsers();
            dgvListUsers.DataSource = _dtUsers;

            if (dgvListUsers.Columns.Count > 0)
            {
                dgvListUsers.Columns["UserID"].Width = 120;
                dgvListUsers.Columns["UserID"].HeaderText = "User ID";

                dgvListUsers.Columns["PersonID"].Width = 120;
                dgvListUsers.Columns["PersonID"].HeaderText = "Person ID";

                dgvListUsers.Columns["Username"].Width = 190;

                dgvListUsers.Columns["FullName"].Width = 300;
                dgvListUsers.Columns["FullName"].HeaderText = "Full Name";

                dgvListUsers.Columns["IsActive"].Width = 80;
                dgvListUsers.Columns["IsActive"].HeaderText = "Is Active";
            }

            cbFilter.SelectedIndex = 0;

            dgvListUsers.AllowUserToResizeRows = false;
            dgvListUsers.AllowUserToResizeColumns = false;


            lblTotalRecordsResult.Text = dgvListUsers.RowCount.ToString();
        }


        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dtUsers != null)
            {
                _dtUsers.DefaultView.RowFilter = "";
                lblTotalRecordsResult.Text = dgvListUsers.Rows.Count.ToString();
            }

            txtFilterBy.Visible = (cbFilter.SelectedIndex != 0 && cbFilter.SelectedIndex != 5);
            txtFilterBy.Text = "";
            cbIsActive.Visible = (cbFilter.SelectedIndex == 5);

            if (txtFilterBy.Visible)
            {
                txtFilterBy.Focus();
            }
            if (cbIsActive.Visible)
            {
                cbIsActive.SelectedIndex = 0;
                cbIsActive.Focus();
            }
        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            string Filter = "None";

            switch (cbFilter.Text)
            {
                case "User ID":
                    {
                        Filter = "UserID";
                        break;
                    }
                case "Person ID":
                    {
                        Filter = "PersonID";
                        break;
                    }
                case "Username":
                    {
                        Filter = "Username";
                        break;
                    }
                case "Full Name":
                    {
                        Filter = "FullName";
                        break;
                    }
                default:
                    {
                        Filter = "None";
                        break;
                    }
            }

            if (string.IsNullOrWhiteSpace(txtFilterBy.Text) || Filter == "None")
            {
                _dtUsers.DefaultView.RowFilter = "";
                lblTotalRecordsResult.Text = dgvListUsers.Rows.Count.ToString();
                return;
            }

            if (Filter == "PersonID" || Filter == "UserID")
            {
                _dtUsers.DefaultView.RowFilter = string.Format("[{0}]={1}", Filter, txtFilterBy.Text.Trim());
            }
            else
            {
                _dtUsers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", Filter, txtFilterBy.Text.Trim());
            }
            lblTotalRecordsResult.Text = (dgvListUsers.RowCount).ToString();


        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "Person ID" || cbFilter.Text == "User ID")
            {
                e.Handled = (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar));
            }
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbIsActive.Text)
            {
                case "All":
                    _dtUsers.DefaultView.RowFilter = "";
                    break;
                case "Yes":
                    _dtUsers.DefaultView.RowFilter = "[IsActive] = 1";
                    break;
                case "No":
                    _dtUsers.DefaultView.RowFilter = "[IsActive] = 0";
                    break;
            }
            lblTotalRecordsResult.Text = dgvListUsers.Rows.Count.ToString();
        }

        private void tsmiDelete_Click(object sender, EventArgs e)
        {
            if (dgvListUsers.CurrentRow != null)
            {
                int UserID = Convert.ToInt32(dgvListUsers.CurrentRow.Cells["UserID"].Value);

                if (MessageBox.Show("Are you sure you want to delete User with User ID: " + UserID, "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsUser.DeleteUser(UserID))
                    {
                        MessageBox.Show("User deleted successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        _SetDataView();
                    }
                    else
                    {
                        MessageBox.Show("User not deleted because it has data linked to it.", "Fail", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tsmiShowDetails_Click(object sender, EventArgs e)
        {

            if (dgvListUsers.CurrentRow != null)
            {
                frmUserInfo frm = new frmUserInfo(Convert.ToInt32(dgvListUsers.CurrentRow.Cells[0].Value));
                frm.ShowDialog();
                _SetDataView();
            }
        }

        private void tsmiChangePassword_Click(object sender, EventArgs e)
        {
            if (dgvListUsers.CurrentRow != null)
            {
                frmChangePassword frm = new frmChangePassword(Convert.ToInt32(dgvListUsers.CurrentRow.Cells[0].Value));
                frm.ShowDialog();
            }
        }
    }
}
