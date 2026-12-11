using Business_Layer_DVLD;
using DVDL_Project.Pepole.Control;
using System.Windows.Forms;

namespace DVDL_Project.Applications
{
    public partial class frm_Edit_Application_Type : Form
    {
        public enum enMode
        {
            AddNew = 0, Update = 1
        }
        private enMode _Mode;
        int _ApplicationTypeID;
        clsApplicationType _applicationType;
        public frm_Edit_Application_Type()
        {
            InitializeComponent();
        }
        public frm_Edit_Application_Type(int ID)
        {
            InitializeComponent();
            _ApplicationTypeID = ID;
            if (_ApplicationTypeID == -1)
            {
                _Mode = enMode.AddNew;
            }
            else
                _Mode = enMode.Update;
        }


        private void _ResetDefualtValues()
        {

            if (_Mode == enMode.AddNew)
            {
                lblTitelAddOrEdit.Text = "Add New Application Type";
                this.Text = "Add New Application Type";
                _applicationType = new clsApplicationType();
                return;
            }
            else
            {

                lblTitelAddOrEdit.Text = "Update Application Type";
                this.Text = "Update Application Type";

            }
            txtApplicationTypeTitle.Text = "";
            txtApplicationFees.Text = "";
            lblApplicationTypeID.Text = "???";
        }
        private void _LodeDateApplicationTypeInfo()
        {

            _applicationType = clsApplicationType.Find(_ApplicationTypeID);
            if (_applicationType == null)
            {
                MessageBox.Show("No User With ID : " + _applicationType, " Application Type Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            txtApplicationTypeTitle.Text = _applicationType.ApplicationTypeTitle;
            txtApplicationFees.Text =_applicationType.ApplicationFees.ToString();
            lblApplicationTypeID.Text = _applicationType.ApplicationTypeID.ToString();
        }

        private void frm_Edit_Application_Type_Load(object sender, System.EventArgs e)
        {
            _ResetDefualtValues();
            if (_Mode == enMode.Update)
            {
                _LodeDateApplicationTypeInfo();
            }
        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            _applicationType.ApplicationTypeTitle = txtApplicationTypeTitle.Text.Trim();
            _applicationType.ApplicationFees = decimal.Parse(txtApplicationFees.Text.Trim());
            if (_applicationType.Save())
            {


                lblApplicationTypeID.Text = _applicationType.ApplicationTypeID.ToString();
                _Mode = enMode.Update;
                lblTitelAddOrEdit.Text = "Update Application Type";
                this.Text = "Update Application Type";
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);



            }
            else
                MessageBox.Show("Error: Data Is Not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
