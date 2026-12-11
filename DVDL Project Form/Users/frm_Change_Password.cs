using Business_Layer_DVLD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDL_Project.Users
{
    public partial class frm_Change_Password : Form
    {
        int _UserID;
        clsUsers _User;
        public frm_Change_Password()
        {
            InitializeComponent();
        }

        public frm_Change_Password(int ID)
        {
            InitializeComponent();
            _UserID = ID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _User = clsUsers.Find(_UserID);
            if (_User.Password == txtCurrentPassword.Text)
            {
                if (txtNewPassword.Text==txtConfirmPassword.Text)
                {
                    _User.Password = txtNewPassword.Text;
                    if (_User.Save())
                    {
                        MessageBox.Show("Change Password Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();

                    }
                    else
                        MessageBox.Show("Change Password is not Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {
                    MessageBox.Show("Password do not Match", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            else
            {
                MessageBox.Show("Enter Change Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void frm_Change_Password_Load(object sender, EventArgs e)
        {
            user_Control_User_Info1.LodeUserInfo(_UserID);
        }
    }
}
