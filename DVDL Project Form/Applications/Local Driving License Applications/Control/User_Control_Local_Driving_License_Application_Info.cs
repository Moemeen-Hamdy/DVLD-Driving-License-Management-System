using Business_Layer_DVLD;
using System.Windows.Forms;

namespace DVDL_Project.Applications.Local_Driving_License_Applications.Control
{
    public partial class User_Control_Local_Driving_License_Application_Info : UserControl
    {

        private clsLocalDrivingLicenseApplications _localDrivingLicenseApplication;
        private int _localDrivingLicenseApplicationID = -1;
        private int _licenseID;
        public int LocalDrivingLicenseApplicationID
        {
            get
            {
                return _localDrivingLicenseApplicationID;
            }
        }
        public User_Control_Local_Driving_License_Application_Info()
        {
            InitializeComponent();
        }
        private void _ResetLocalDrivingLicenseApplicationInfo()
        {
            _localDrivingLicenseApplicationID = -1;
            user_Control_Application_Basic_Info2.ResetApplicationInfo();
            lblLocalDrivingLicenseApplicationsID.Text = "???";
            lblPassedTests.Text = "???";
            lblApplidForLicense.Text = "???";
          
        }
        private void _FillLocalDrivingLicenseApplicationInfo()
        {
            
            lblLocalDrivingLicenseApplicationsID.Text =_localDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblApplidForLicense.Text = clsLicenseClasses.Find(_localDrivingLicenseApplication.LicenseClassID).ClassName;
            lblPassedTests.Text = "0";
            user_Control_Application_Basic_Info2.LoadApplicationInfo(_localDrivingLicenseApplication.ApplicationID);
            
        }
        public void LoadApplicationInfoByLocalDrivingLicenseApplicationID(int LocalDrivingLicenseApplicationID)
        {
            _localDrivingLicenseApplication = clsLocalDrivingLicenseApplications.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID);
            if (_localDrivingLicenseApplication == null)
            {
                _ResetLocalDrivingLicenseApplicationInfo();
                MessageBox.Show("No Application with ApplicationID = " + LocalDrivingLicenseApplicationID.ToString(),"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillLocalDrivingLicenseApplicationInfo();
        }

        public void LoadApplicationInfoByApplicationID(int ApplicationID)
        {
            _localDrivingLicenseApplication = clsLocalDrivingLicenseApplications.FindByApplicationID(ApplicationID);
            if (_localDrivingLicenseApplication == null)
            {
                _ResetLocalDrivingLicenseApplicationInfo();
                MessageBox.Show("No Application with ApplicationID = " + LocalDrivingLicenseApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillLocalDrivingLicenseApplicationInfo();
        }


    }
}
