using Business_Layer_DVLD;
using DVDL_Project.Class;
using System;
using System.Windows.Forms;

namespace DVDL_Project
{
    public partial class frm_Login_Screen : Form
    {
        public clsUsers User;
        public frm_Login_Screen()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            clsUsers user = clsUsers.FindByUserNamePassword(textBoxUserName.Text.Trim(), textBoxPassword.Text.Trim());
            if (user != null)
            {
                if (user.IsActive)
                {
                    clsGlobal.CurrentUser = user;
                    this.Hide();

                    frmStart_Screen frm = new frmStart_Screen();
                    frm.ShowDialog();


                }
                else
                    MessageBox.Show("The  User [ " + textBoxUserName.Text + " ] is Not Activer,\nPlease Call the Admin", "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);


            }
            else
            {
                if (clsUsers.IsUserExist(textBoxUserName.Text.Trim()))
                {
                    errorProvider1.SetError(textBoxPassword, "Enter Password  ");
                    textBoxPassword.Text = "";
                }
                else
                MessageBox.Show("The  User [ " + textBoxUserName.Text + " ] is Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frm_Login_Screen_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                this.SelectNextControl(this.ActiveControl, true, true, true, true);
            }
        }
    }
}
