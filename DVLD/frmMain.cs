namespace DVLD
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void tsmiPeople_Click(object sender, EventArgs e)
        {
            People.frmManagePeople ManagePeople = new People.frmManagePeople();

            ManagePeople.MdiParent = this;

            ManagePeople.Show();
        }

        private void tsmiUsers_Click(object sender, EventArgs e)
        {
            Users.frmManageUsers frm = new Users.frmManageUsers();
            frm.MdiParent = this;
            frm.Show();
        }
    }
}
