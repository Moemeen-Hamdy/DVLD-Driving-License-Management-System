using DVDL_Project.Applications.Local_Driving_License_Applications.Driver_Licenses_Histroy;
using DVDL_Project.Applications.Local_Driving_License_Applications.Local_License;
using DVDL_Project.Class;
using DVDL_Project.ClassGlobal;
using System;
using System.Windows.Forms;

namespace DVDL_Project.Applications.Detain_License
{
    public partial class frm_Detain_License_Application : Form
    {
        private int _DetainID = -1;
        private int _SelectedLicenseID = -1;
        public frm_Detain_License_Application()
        {
            InitializeComponent();
        }

        private void frm_Detain_License_Application_Load(object sender, EventArgs e)
        {
            lblDetainDate.Text = clsFormat.DateToShort(DateTime.Now);
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if (_SelectedLicenseID == -1)
            {
                MessageBox.Show("Please select a license first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show("Are you sure you want to detain this license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            if (!float.TryParse(txtFineFees.Text, out float FineFees))
            {
                MessageBox.Show("Invalid Fine Fees.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _DetainID = user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.Detain(FineFees, clsGlobal.CurrentUser.UserID);
            if (_DetainID == -1)
            {
                MessageBox.Show("Faild to Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lblDetainID.Text = _DetainID.ToString();
            MessageBox.Show("License Detained Successfully with ID=" + _DetainID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnDetain.Enabled = false;
            user_Control_Driver_License_Info_With_Filter1.FilterEnabled = false;
            txtFineFees.Enabled = false;
            llShowLicenseInfo.Enabled = true;

        }

        private void user_Control_Driver_License_Info_With_Filter1_OnLicenseSelected(int obj)
        {
            _SelectedLicenseID = obj;
            lblLicenseID.Text = _SelectedLicenseID.ToString();
            llShowLicenseHistory.Enabled = (_SelectedLicenseID != -1);
            if (_SelectedLicenseID == -1)
            {
                txtFineFees.Enabled = false;
                btnDetain.Enabled = false;
                return;
            }

            if (user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("Selected License i already detained, choose another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFineFees.Enabled = false;
                btnDetain.Enabled = false;
                return;
            }
            txtFineFees.Enabled = true;
            btnDetain.Enabled = true;

        }


        private void frm_Detain_License_Application_Activated(object sender, EventArgs e)
        {
            user_Control_Driver_License_Info_With_Filter1.txtLicenseIDFocus();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frm_Person_License_History frm = new frm_Person_License_History(user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frm_Show_License_Info frm = new frm_Show_License_Info(_SelectedLicenseID);
            frm.ShowDialog();
        }

        private void txtFineFees_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFineFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Fees cannot be empty!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtFineFees, null);
            }

            if (!clsValidatoin.IsNumber(txtFineFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Invalid Number.");
            }
            else
            {
                errorProvider1.SetError(txtFineFees, null);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
