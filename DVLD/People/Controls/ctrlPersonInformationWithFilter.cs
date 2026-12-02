using DVLD.Properties;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DVLD.People.Controls
{
    public partial class ctrlPersonInformationWithFilter : UserControl
    {
        public enum enFilterBy { ByPersonID = 1, ByNationalNO = 2 }
        private enFilterBy _Filter = enFilterBy.ByPersonID;

        public ctrlPersonInformationWithFilter()
        {
            InitializeComponent();
        }

        public void ResetValues()
        {
            cbFilter.SelectedIndex = 0;
            _Filter = enFilterBy.ByPersonID;
            txtFilterBy.Text = "";

            ctrlPersonInformation1.ResetValues();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterBy.Text = "";

            if (cbFilter.SelectedIndex == 0)
            {
                _Filter = enFilterBy.ByPersonID;
            }
            else
            {
                _Filter = enFilterBy.ByNationalNO;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilterBy.Text))
            {
                return;
            }
            else
            {
                txtFilterBy.Text = txtFilterBy.Text.Trim();
            }
            switch (_Filter)
            {
                case enFilterBy.ByPersonID:

                    {
                        if (int.TryParse(txtFilterBy.Text, out int personID))
                        {
                            ctrlPersonInformation1.LoadPersonData(personID);
                        }
                        else
                        {
                            MessageBox.Show("Please enter a valid Person ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        break;
                    }
                case enFilterBy.ByNationalNO:
                    {
                        ctrlPersonInformation1.LoadPersonData(txtFilterBy.Text);
                        break;
                    }
            }

        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (_Filter == enFilterBy.ByPersonID)
            {
                e.Handled = (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar));
            }
        }

        private void ctrlPersonInformationWithFilter_Load(object sender, EventArgs e)
        {
            ResetValues();
        }
    }
}
