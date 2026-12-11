using DVDL_Project.Applications;
using DVDL_Project.Applications.Detain_License;
using DVDL_Project.Applications.International_Driving_License_Application;
using DVDL_Project.Applications.Local_Driving_License_Applications;
using DVDL_Project.Applications.Renew_Driviing_License;
using DVDL_Project.Applications.Replace_Lost_Or_Damaged_License;
using DVDL_Project.Applications.Test_Tyep;
using DVDL_Project.Class;
using DVDL_Project.Drivers;
using DVDL_Project.Users;
using System;
using System.Windows.Forms;

namespace DVDL_Project
{
    public partial class frmStart_Screen : Form
    {
        public frmStart_Screen()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }
        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManagePeople frm = new frmManagePeople();
            frm.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageUsers frm = new frmManageUsers();
            frm.ShowDialog();
        }

        private void singOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            frm_Login_Screen frm = new frm_Login_Screen();
            frm.ShowDialog();
            this.Close();

        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Change_Password frm = new frm_Change_Password(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_User_Info frm = new frm_User_Info(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void manageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Manege_Application_Type frm = new frm_Manege_Application_Type();
            frm.ShowDialog();
        }

        private void frmStart_Screen_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Manage_Test_Tyeps frm = new frm_Manage_Test_Tyeps();
            frm.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Add_New_Local_Driving_License_Applications frm = new frm_Add_New_Local_Driving_License_Applications();
            frm.ShowDialog();
        }

        private void localToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Local_Driving_License_Applications frm = new frm_Local_Driving_License_Applications();
            frm.ShowDialog();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Local_Driving_License_Applications frm = new frm_Local_Driving_License_Applications();
            frm.ShowDialog();
        }

        private void renewDriviingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Renew_Local_Driving_License_Application frm = new frm_Renew_Local_Driving_License_Application();
            frm.ShowDialog();
        }

        private void replacementForLostOrDamagedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Replace_Lost_Or_Damaged_License_Application frm = new frm_Replace_Lost_Or_Damaged_License_Application();
            frm.ShowDialog();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_List_Drivers frm = new frm_List_Drivers();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Detain_License_Application frm = new frm_Detain_License_Application();
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Release_Detained_License_Application frm = new frm_Release_Detained_License_Application();
            frm.ShowDialog();
        }

        private void manageDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_List_Detained_Licenses frm = new frm_List_Detained_Licenses();
            frm.ShowDialog();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Add_International_License_Application frm = new frm_Add_International_License_Application();
            frm.ShowDialog();
        }

        private void releaseDetainedDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Release_Detained_License_Application frm = new frm_Release_Detained_License_Application();
            frm.ShowDialog();
        }

        private void internationalLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_ListI_nternational_Licesnse_Applications frm = new frm_ListI_nternational_Licesnse_Applications();
            frm.ShowDialog();

        }
    }
}
