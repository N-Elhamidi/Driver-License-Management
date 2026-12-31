using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DVLD.Users.Controls
{
    public partial class ctrlUserInformation : UserControl
    {
        public ctrlUserInformation()
        {
            InitializeComponent();
        }

        private clsUser _CurrentUser = null;

        private void _ResetValues()
        {
            _CurrentUser = null;
            ctrlPersonInformation1.ResetValues();
            lblIsActiveResult.Text ="N/A";
            lblUsernameResult.Text = "N/A";
            lblUserIDResult.Text = "N/A";
        }

        public bool LoadUserData(clsUser User)
        {
            _CurrentUser = User;

            if (_CurrentUser == null)
            {
                _ResetValues();
                return false;
            }

            ctrlPersonInformation1.LoadPersonData(_CurrentUser.PersonID);
            lblUserIDResult.Text = _CurrentUser.UserID.ToString();
            lblUsernameResult.Text = _CurrentUser.Username;
            lblIsActiveResult.Text = (_CurrentUser.IsActive ? "Yes" : "No");

            return true;
        }

        public bool LoadUserData(int UserID)
        {
            return LoadUserData(clsUser.FindUser(UserID));
        }


    }
}
