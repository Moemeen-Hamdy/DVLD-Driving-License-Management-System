using Business_Layer_DVLD;
using DVDL_Project.Applications.Local_Driving_License_Applications.Driver_Licenses_Histroy;
using DVDL_Project.Applications.Local_Driving_License_Applications.Local_License;
using DVDL_Project.Class;
using System;
using System.Windows.Forms;

namespace DVDL_Project.Applications.Renew_Driviing_License
{
    public partial class frm_Renew_Local_Driving_License_Application : Form
    {
        private int _NewLicenseID = -1;
        public frm_Renew_Local_Driving_License_Application()
        {
            InitializeComponent();
        }

        private void frm_Renew_Local_Driving_License_Application_Load(object sender, System.EventArgs e)
        {
            user_Control_Driver_License_Info_With_Filter1.txtLicenseIDFocus();
            lblApplicationDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblIssueDate.Text = lblApplicationDate.Text;
            lblExpirationDate.Text = "???";
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).ApplicationFees.ToString();
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
        }

        private void user_Control_Driver_License_Info_With_Filter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            lblOldLicenseID.Text = SelectedLicenseID.ToString();
            llShowLicenseHistory.Enabled = (SelectedLicenseID != -1);
            if (SelectedLicenseID == -1)
            {
                return;
            }

            int DefaultValidityLength = user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.LicenseClassIfo.DefaultValidityLength;
            lblExpirationDate.Text = DateTime.Now.AddYears(DefaultValidityLength).ToString("dd/MM/yyyy");
            lblLicenseFees.Text = user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.LicenseClassIfo.ClassFees.ToString();
            lblTotalFees.Text = (Convert.ToSingle(lblApplicationFees.Text) + Convert.ToSingle(lblLicenseFees.Text)).ToString();
            txtNotes.Text = user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.Notes;

            if (!user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.IsLicenseExpired())
            {
                MessageBox.Show("Selected License is not yet expiared, it will expire on: " + user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.ExpirationDate.ToString("dd/MM/yyyy"), "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenewLicense.Enabled = false;
                return;
            }

            if (!user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("Selected License is not Not Active, choose an active license.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenewLicense.Enabled = false;
                return;
            }

            btnRenewLicense.Enabled = true;

        }

        private void btnRenewLicense_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Renew the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense = user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.RenewLicense(txtNotes.Text.Trim(), clsGlobal.CurrentUser.UserID);
            if (NewLicense == null)
            {
                MessageBox.Show("Faild to Renew the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lblApplicationID.Text = NewLicense.ApplicationID.ToString();
            _NewLicenseID = NewLicense.LicenseID;
            lblRenewedLicenseID.Text = _NewLicenseID.ToString();
            MessageBox.Show("Licensed Renewed Successfully with ID=" + _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnRenewLicense.Enabled = false;
            user_Control_Driver_License_Info_With_Filter1.FilterEnabled = false;
            llShowLicenseInfo.Enabled = true;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frm_Show_License_Info frm = new frm_Show_License_Info(_NewLicenseID);
            frm.ShowDialog();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frm_Person_License_History frm = new frm_Person_License_History(user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }
    }
}
