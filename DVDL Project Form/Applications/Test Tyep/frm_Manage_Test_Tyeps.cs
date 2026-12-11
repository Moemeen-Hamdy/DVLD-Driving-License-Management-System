using Business_Layer_DVLD;
using DVDL_Project.Tests.Test_Tyep;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDL_Project.Applications.Test_Tyep
{
    public partial class frm_Manage_Test_Tyeps : Form
    {
        private static DataTable _dtAllTestTypes = clsTestType.GetAllTestType();
        private DataTable _dtTestTypes = _dtAllTestTypes.DefaultView.ToTable(false, "TestTypeID", "TestTypeTitle", "TestTypeDescription", "TestTypeFees");
        public frm_Manage_Test_Tyeps()
        {
            InitializeComponent();
        }
        public void LodeData()
        {
            dgvManageTestType.DataSource = clsTestType.GetAllTestType();
        }

        private void RefreshDataTestType()
        {
            _dtAllTestTypes = clsTestType.GetAllTestType();
            _dtTestTypes = _dtAllTestTypes.DefaultView.ToTable(false, "TestTypeID", "TestTypeTitle", "TestTypeDescription", "TestTypeFees");
            LodeData();
        }

        private void frm_Manage_Test_Tyeps_Load(object sender, EventArgs e)
        {
            dgvManageTestType.DataSource = _dtAllTestTypes;
            if (dgvManageTestType.Rows.Count > 0)
            {
                dgvManageTestType.Columns[0].HeaderText = "ID";
                dgvManageTestType.Columns[0].Width = 40;

                dgvManageTestType.Columns[1].HeaderText = "Test Type Title";
                dgvManageTestType.Columns[1].Width = 150;

                dgvManageTestType.Columns[2].HeaderText = "Test Type Description";
                dgvManageTestType.Columns[2].Width = 280;

                dgvManageTestType.Columns[3].HeaderText = "Test Fees";
                dgvManageTestType.Columns[3].Width = 60;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Edit_Test_Type frm = new frm_Edit_Test_Type((int)dgvManageTestType.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
            RefreshDataTestType();
        }
    }
}
