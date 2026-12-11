using Business_Layer_DVLD;
using DVDL_Project.Class;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVDL_Project.Applications.Local_Driving_License_Applications
{
    public partial class frm_Add_New_Local_Driving_License_Applications : Form
    {
        public frm_Add_New_Local_Driving_License_Applications()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public frm_Add_New_Local_Driving_License_Applications(int ID)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationsID = ID;

            if (_LocalDrivingLicenseApplicationsID == -1)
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
        int _LocalDrivingLicenseApplicationsID = -1;
        int _SelectedPersonID = -1;
        clsLocalDrivingLicenseApplications _localDrivingLicenseApplications;


        private void _ResetDefualtValues()
        {
            _FillLicenseClassInComboBox();

            if (_Mode == enMode.AddNew)
            {
                lblTitelAddOrEdit.Text = "Add New Local Driving License Applications";
                this.Text = "Add New Local Driving License Appliction";
                _localDrivingLicenseApplications = new clsLocalDrivingLicenseApplications();
                tabPageApplicationInfo.Enabled = false;

                cbLicenseClass.SelectedIndex = 2;
                lblApplictionFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.NewDivingLicense).ApplicationFees.ToString();
                lblApplictionDate.Text = DateTime.Now.ToShortDateString();
                lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
                return;
            }
            else
            {
                lblTitelAddOrEdit.Text = "Update Local Driving License Appliction";
                this.Text = "Update Local Driving License Appliction";
                tabPageApplicationInfo.Enabled = true;
                btnSave.Enabled = true;
            }
            lblLocalDrivingLicenseApplicationsID.Text = "???";
            lblApplictionDate.Text = "???";
            lblApplictionFees.Text = "???";
            lblCreatedBy.Text = "???";
            cbLicenseClass.Text = "";
        }
        public void _FillLicenseClassInComboBox()
        {
            DataTable dt = new DataTable();
            dt = clsLicenseClasses.GetAllLicenseClasses();
            foreach (DataRow row in dt.Rows)
            {
                cbLicenseClass.Items.Add(row[1]);
            }
        }

        private void _LodeDateApplictionInfo()
        {
            user_Control_Filter_Person1.FilterEnabled = false;
            _localDrivingLicenseApplications = clsLocalDrivingLicenseApplications.FindByLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationsID);

            if (_localDrivingLicenseApplications == null)
            {
                MessageBox.Show("No Appliction With ID : " + _localDrivingLicenseApplications, " Appliction Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
            user_Control_Filter_Person1.LoadPersonInfo(_localDrivingLicenseApplications.ApplicantPersonID);
            lblLocalDrivingLicenseApplicationsID.Text = _localDrivingLicenseApplications.ApplicationID.ToString();
            lblApplictionDate.Text = _localDrivingLicenseApplications.ApplicationDate.ToString();
            lblApplictionFees.Text = _localDrivingLicenseApplications.PaidFees.ToString();
            lblCreatedBy.Text = _localDrivingLicenseApplications.CreatedByUserInfo.UserName;
            cbLicenseClass.SelectedIndex = cbLicenseClass.FindString(clsLicenseClasses.Find(_localDrivingLicenseApplications.LicenseClassID).ClassName);
        }

        private void frm_Add_New_Local_Driving_License_Applications_Load(object sender, EventArgs e)
        {
            btnSave.Enabled = false;

            _ResetDefualtValues();
            if (_Mode == enMode.Update)
            {
                _LodeDateApplictionInfo();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some Filed are not valide!, put the mouse over the red icon", "Check Fileds", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int LicenseClassID = clsLicenseClasses.Find(cbLicenseClass.Text).LicenseClassID;
            int ActiveApplicationID = clsApplication.GetActiveApplicationIDForLicevcseClass(_SelectedPersonID, (int)clsApplication.enApplicationType.NewDivingLicense, LicenseClassID);
            if (ActiveApplicationID != -1)
            {
                MessageBox.Show("Choose anther Livense Class , The selected Person Already", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClass.Focus();
                return;
            }
            if (ActiveApplicationID>1)
            {
                MessageBox.Show("Person already have a license with the same applied driving class, Choose diffrent driving class", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _localDrivingLicenseApplications.ApplicantPersonID = user_Control_Filter_Person1.PersonID;
            _localDrivingLicenseApplications.ApplicationDate = DateTime.Now;
            _localDrivingLicenseApplications.ApplicationTypeID = 1;
            _localDrivingLicenseApplications.ApplicationStatus = clsApplication.enApplicationStatus.New;
            _localDrivingLicenseApplications.LastStatusDate = DateTime.Now;
            _localDrivingLicenseApplications.PaidFees = Convert.ToDecimal(lblApplictionFees.Text);
            _localDrivingLicenseApplications.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            _localDrivingLicenseApplications.LicenseClassID = LicenseClassID;
            if (_localDrivingLicenseApplications.Save())
            {
                lblLocalDrivingLicenseApplicationsID.Text = _localDrivingLicenseApplications.LocalDrivingLicenseApplicationID.ToString();
                _Mode = enMode.Update;
                lblTitelAddOrEdit.Text = "Update Local Driving License Appliction";
                this.Text = "Update Local Driving License Appliction";
                MessageBox.Show("Data Save Successfully");

            }
            else
                MessageBox.Show("Error: Data is not Saved Successfully");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click_1(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tabPageApplicationInfo.Enabled = true;
                tabPageApplication.SelectedTab = tabPageApplication.TabPages["tabPagePersonInfo"];
                return;
            }
            if (user_Control_Filter_Person1.PersonID != -1)
            {


                btnSave.Enabled = true;
                tabPageApplicationInfo.Enabled = true;
                tabPageApplication.SelectedTab = tabPageApplication.TabPages["tabPageApplicationInfo"];
            }
        }

        private void frm_Add_New_Local_Driving_License_Applications_Activated(object sender, EventArgs e)
        {

        }

        private void user_Control_Filter_Person1_OnPersonSelected(int obj)
        {
            _SelectedPersonID = obj;
        }
    }
}
