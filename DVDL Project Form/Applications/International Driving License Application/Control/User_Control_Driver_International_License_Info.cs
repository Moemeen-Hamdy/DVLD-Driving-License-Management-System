using Business_Layer_DVLD;
using DVDL_Project.Properties;
using System.IO;
using System.Windows.Forms;

namespace DVDL_Project.Applications.International_Driving_License_Application.Control
{
    public partial class User_Control_Driver_International_License_Info : UserControl
    {
        private int _InternationalLicenseID;
        private clsInternationalLicense _InternationalLicense;
        public User_Control_Driver_International_License_Info()
        {
            InitializeComponent();
        }
        public int InternationalLicenseID
        {
            get
            {
                return _InternationalLicenseID;
            }
        }
        private void _LoadPersonImage()
        {
            if (_InternationalLicense.DriverInfo.PersonInfo.Gendor == "Male")
                pbPersonImage.Image = Resources.Male;
            else
                pbPersonImage.Image = Resources.Female;
            string ImagePath = _InternationalLicense.DriverInfo.PersonInfo.ImagePath;
            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pbPersonImage.Load(ImagePath);
        }
        public void LoadInfo(int InternationalLicenseID)
        {
            _InternationalLicenseID = InternationalLicenseID;
            _InternationalLicense = clsInternationalLicense.Find(_InternationalLicenseID);
            if (_InternationalLicense == null)
            {
                MessageBox.Show("Could not find Internationa License ID = " + _InternationalLicenseID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _InternationalLicenseID = -1;
                return;
            }
            lblInternationalLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();
            lblApplicationID.Text = _InternationalLicense.ApplicationID.ToString();
            lblIsActive.Text = _InternationalLicense.IsActive ? "Yes" : "No";
            lblLocalLicenseID.Text = _InternationalLicense.IssuedUsingLocalLicenseID.ToString();
            lblFullName.Text = _InternationalLicense.DriverInfo.PersonInfo.FullName;
            lblNationalNo.Text = _InternationalLicense.DriverInfo.PersonInfo.NationalNo;
            lblGendor.Text = _InternationalLicense.DriverInfo.PersonInfo.Gendor == "Male" ? "Male" : "Female";
            lblDateOfBirth.Text = _InternationalLicense.DriverInfo.PersonInfo.DateOfBirth.ToString("dd/MM/yyyy");
            lblDriverID.Text = _InternationalLicense.DriverID.ToString();
            lblIssueDate.Text = _InternationalLicense.IssueDate.ToString("dd/MM/yyyy");
            lblExpirationDate.Text = _InternationalLicense.ExpirationDate.ToString("dd/MM/yyyy");

            _LoadPersonImage();
        }

        private void label8_Click(object sender, System.EventArgs e)
        {

        }

        private void lblIssueDate_Click(object sender, System.EventArgs e)
        {

        }

        private void label12_Click(object sender, System.EventArgs e)
        {

        }

        private void lblExpirationDate_Click(object sender, System.EventArgs e)
        {

        }

        private void lblDateOfBirth_Click(object sender, System.EventArgs e)
        {

        }

        private void lblGendor_Click(object sender, System.EventArgs e)
        {

        }

        private void lblLocalLicenseID_Click(object sender, System.EventArgs e)
        {

        }

        private void lblInternationalLicenseID_Click(object sender, System.EventArgs e)
        {

        }

        private void lblDriverID_Click(object sender, System.EventArgs e)
        {

        }

        private void lblNationalNo_Click(object sender, System.EventArgs e)
        {

        }

        private void lblIsActive_Click(object sender, System.EventArgs e)
        {

        }

        private void lblApplicationID_Click(object sender, System.EventArgs e)
        {

        }
    }
}