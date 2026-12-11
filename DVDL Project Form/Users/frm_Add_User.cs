using Business_Layer_DVLD;
using System.Windows.Forms;

namespace DVDL_Project.Users
{
    public partial class frm_Add_User : Form
    {
        public frm_Add_User()
        {
            InitializeComponent();
        }
        public frm_Add_User(int ID)
        {
            InitializeComponent();
            _UserID = ID;

            if (_UserID == -1)
            {
                _Mode = enMode.AddNew;
            }
            else
                _Mode = enMode.Update;
        }
        public enum enMode
        {
            AddNew = 0, Update = 1
        }
        private enMode _Mode;
        int _UserID;
        clsUsers _User;


        private void _ResetDefualtValues()
        {

            if (_Mode == enMode.AddNew)
            {
                lblTitelAddOrEdit.Text = "Add New User";
                this.Text = "Add New User";
                _User = new clsUsers();
                tabPageLoginInfo.Enabled = false;

                return;
            }
            else
            {

                lblTitelAddOrEdit.Text = "Update User";
                this.Text = "Update User";
                tabPageLoginInfo.Enabled = true;
                btnSave.Enabled = true;
            }
            txtUaserName.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            lblUserID.Text = "???";
            cbIsActive.Checked = true;
        }



        private void _LodeDateUserInfo()
        {

            _User = clsUsers.Find(_UserID);
            user_Control_Filter_Person1.FilterEnabled = false;
            if (_User == null)
            {
                MessageBox.Show("No User With ID : " + _User, " User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            txtUaserName.Text = _User.UserName;
            txtPassword.Text = _User.Password;
            txtConfirmPassword.Text = _User.Password;
            lblUserID.Text = _User.UserID.ToString();
            cbIsActive.Checked = _User.IsActive;
            user_Control_Filter_Person1.LoadPersonInfo(_User.PersonID);
        }

        private void frm_Add_User_Load(object sender, System.EventArgs e)
        {
            _ResetDefualtValues();
            if (_Mode == enMode.Update)
            {
                _LodeDateUserInfo();
            }
        }

        private void btnNext_Click(object sender, System.EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tabPageLoginInfo.Enabled = true;
                tabPageUserInfo.SelectedTab = tabPageUserInfo.TabPages["tabPageLoginInfo"];
                return;
            }
            if (user_Control_Filter_Person1.PersonID != -1)
            {
                if (clsUsers.IsUserExistForPersonID(user_Control_Filter_Person1.PersonID))
                {

                    MessageBox.Show("Selected Person already has a user , choose another one");



                }
                else
                {

                    btnSave.Enabled = true;
                    tabPageLoginInfo.Enabled = true;
                    tabPageUserInfo.SelectedTab = tabPageUserInfo.TabPages["tabPageLoginInfo"];
                }
            }
            else
            {
                MessageBox.Show("Pelese Select a Pesron ", "Select a Person");
            }
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            if (!clsUsers.IsUserExist(txtUaserName.Text))
            {
                if (txtPassword.Text == txtConfirmPassword.Text)
                {
                    _User.PersonID = user_Control_Filter_Person1.PersonID;
                    _User.UserName = txtUaserName.Text;
                    _User.Password = txtPassword.Text;
                    _User.IsActive = cbIsActive.Checked;

                    if (_User.Save())
                    {


                        lblUserID.Text = _User.UserID.ToString();
                        _Mode = enMode.Update;
                        lblTitelAddOrEdit.Text = "Update User";
                        this.Text = "Update User";
                        MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);



                    }
                    else
                        MessageBox.Show("Error: Data Is Not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
                else
                {
                    MessageBox.Show("Password confirmation does not match, please make sure to re-enter the password correctly. ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    errorProvider1.SetError(txtPassword, "Password confirmation does not match");
                    errorProvider1.SetError(txtConfirmPassword, "Password confirmation does not match");
                    txtPassword.Focus();
                    txtPassword.Text = "";
                    txtConfirmPassword.Text = "";

                }
            }
            else
            {
                MessageBox.Show("This username [ " + txtUaserName.Text + " ] is already taken, please enter a new username ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorProvider1.SetError(txtUaserName, "This username is already taken");
                txtUaserName.Focus();
                txtUaserName.Text = "";
                txtUaserName.SelectAll();
            }

        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }
    }
}

