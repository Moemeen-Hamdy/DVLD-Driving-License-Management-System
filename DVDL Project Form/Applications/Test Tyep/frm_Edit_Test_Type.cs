using Business_Layer_DVLD;
using System;
using System.Windows.Forms;

namespace DVDL_Project.Tests.Test_Tyep
{
    public partial class frm_Edit_Test_Type : Form
    {
        public enum enMode
        {
            AddNew = 0, Update = 1
        }
        private enMode _Mode;
        int _TestTypeID;
        clsTestType _TestType;
        public frm_Edit_Test_Type()
        {
            InitializeComponent();
        }
        public frm_Edit_Test_Type(int ID)
        {
            InitializeComponent();
            _TestTypeID = ID;
            if (_TestTypeID == -1)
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
                lblTitelAddOrEdit.Text = "Add New Test Type";
                this.Text = "Add New Test Type";
                _TestType = new clsTestType();
                return;
            }
            else
            {

                lblTitelAddOrEdit.Text = "Update Test Type";
                this.Text = "Update Test Type";

            }
            txtTestTypeTitle.Text = "";
            txtTestFees.Text = "";
            txtTestTypeDescription.Text = "";
            lblTestTypeID.Text = "???";
        }
        private void _LodeDateTestTypeInfo()
        {

            _TestType = clsTestType.Find(_TestType.enTestTypeID);
            if (_TestType == null)
            {
                MessageBox.Show("No User With ID : " + _TestType, " Test Type Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            txtTestTypeTitle.Text = _TestType.TestTypeTitle;
            txtTestTypeDescription.Text = _TestType.TestTypeDescription;
            txtTestFees.Text = _TestType.TestTypeFees.ToString();
            lblTestTypeID.Text = _TestType.enTestTypeID.ToString();
        }
        private void frm_Edit_Test_Type_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();
            if (_Mode == enMode.Update)
            {
                _LodeDateTestTypeInfo();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _TestType.TestTypeTitle = txtTestTypeTitle.Text.Trim();
            _TestType.TestTypeDescription = txtTestTypeDescription.Text.Trim();
            _TestType.TestTypeFees = decimal.Parse(txtTestFees.Text.Trim());
            if (_TestType.Save())
            {


                lblTestTypeID.Text = _TestType.enTestTypeID.ToString();
                _Mode = enMode.Update;
                lblTitelAddOrEdit.Text = "Update Test Type";
                this.Text = "Update Test Type";
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);



            }
            else
                MessageBox.Show("Error: Data Is Not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
