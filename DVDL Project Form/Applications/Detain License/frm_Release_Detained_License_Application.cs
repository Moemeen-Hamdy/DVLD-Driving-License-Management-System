using Business_Layer_DVLD;
using DVDL_Project.Applications.Local_Driving_License_Applications.Driver_Licenses_Histroy;
using DVDL_Project.Applications.Local_Driving_License_Applications.Local_License;
using DVDL_Project.Class;
using DVDL_Project.ClassGlobal;
using System;
using System.Windows.Forms;

namespace DVDL_Project.Applications.Detain_License
{
    public partial class frm_Release_Detained_License_Application : Form
    {
        private int _SelectedLicenseID = -1;
        public frm_Release_Detained_License_Application()
        {
            InitializeComponent();
            btnRelease.Enabled = false;
        }
        public frm_Release_Detained_License_Application(int LicenseID)
        {
            InitializeComponent();

            _SelectedLicenseID = LicenseID;

            user_Control_Driver_License_Info_With_Filter1.LoadLicenseInfo(_SelectedLicenseID);
            user_Control_Driver_License_Info_With_Filter1.FilterEnabled = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void user_Control_Driver_License_Info_With_Filter1_OnLicenseSelected(int obj)
        {
            _SelectedLicenseID = obj;
            lblLicenseID.Text = _SelectedLicenseID.ToString();
            llShowLicenseHistory.Enabled = (_SelectedLicenseID != -1);
            if (_SelectedLicenseID == -1)
            {
                btnRelease.Enabled = false;
                llShowLicenseHistory.Enabled = false;
                llShowLicenseInfo.Enabled = false;
                return;
            }
            btnRelease.Enabled = false;
            llShowLicenseInfo.Enabled = false;

            lblDetainID.Text = "???";
            lblDetainDate.Text = "???";
            lblFineFees.Text = "???";
            lblTotalFees.Text = "???";
            lblApplicationFees.Text = "???";
            if (!user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("Selected License i is not detained, choose another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRelease.Enabled = false;
                return;
            }
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).ApplicationFees.ToString();
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
            lblDetainID.Text = user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.DetainedInfo.DetainID.ToString();
            lblLicenseID.Text = user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.LicenseID.ToString();
            lblDetainDate.Text = clsFormat.DateToShort(user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.DetainedInfo.DetainDate);
            lblFineFees.Text = user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.DetainedInfo.FineFees.ToString();
            lblTotalFees.Text = (Convert.ToSingle(lblApplicationFees.Text) + Convert.ToSingle(lblFineFees.Text)).ToString();
            btnRelease.Enabled = true;
        }

        private void frm_Release_Detained_License_Application_Activated(object sender, EventArgs e)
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

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to release this detained  license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            int ApplicationID = -1;

            bool IsReleased = user_Control_Driver_License_Info_With_Filter1.SelectedLicenseInfo.ReleaseDetainedLicense(clsGlobal.CurrentUser.UserID, ref ApplicationID);
            
            lblApplicationID.Text = ApplicationID.ToString();

            if (!IsReleased)
            {
                MessageBox.Show("Faild to to release the Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Detained License released Successfully ", "Detained License Released", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnRelease.Enabled = false;
            user_Control_Driver_License_Info_With_Filter1.FilterEnabled = false;
            llShowLicenseInfo.Enabled = true;
        }

        private void lblFineFees_Click(object sender, EventArgs e)
        {

        }

        private void lblApplicationID_Click(object sender, EventArgs e)
        {

        }

        private void lblLicenseID_Click(object sender, EventArgs e)
        {

        }

        private void lblCreatedByUser_Click(object sender, EventArgs e)
        {

        }
    }
}
