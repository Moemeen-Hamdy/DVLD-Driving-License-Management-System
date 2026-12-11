using Business_Layer_DVLD;
using System.Data;
using System.Windows.Forms;

namespace DVDL_Project.Applications
{
    public partial class frm_Manege_Application_Type : Form
    {
        private static DataTable _dtAllApplicationTypes = clsApplicationType.GetAllApplicationType();
        private DataTable _dtApplicationTypes = _dtAllApplicationTypes.DefaultView.ToTable(false, "ApplicationTypeID", "ApplicationTypeTitle", "ApplicationFees");
        public frm_Manege_Application_Type()
        {
            InitializeComponent();
        }

        public void LodeData()
        {
            dgvManageApplicationType.DataSource = clsApplicationType.GetAllApplicationType();
        }

        private void RefreshDataApplicationType()
        {
            _dtAllApplicationTypes = clsApplicationType.GetAllApplicationType();
            _dtApplicationTypes = _dtAllApplicationTypes.DefaultView.ToTable(false, "ApplicationTypeID", "ApplicationTypeTitle", "ApplicationFees");
            LodeData();
        }

        private void frm_Manege_Application_Type_Load(object sender, System.EventArgs e)
        {
            dgvManageApplicationType.DataSource = _dtAllApplicationTypes;
            if (dgvManageApplicationType.Rows.Count>0)
            {
                dgvManageApplicationType.Columns[0].HeaderText = "ID";
                dgvManageApplicationType.Columns[0].Width = 90;

                dgvManageApplicationType.Columns[1].HeaderText = "Application Type Title";
                dgvManageApplicationType.Columns[1].Width = 320;

                dgvManageApplicationType.Columns[2].HeaderText = "Application Fees";
                dgvManageApplicationType.Columns[2].Width = 120;
            }
        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            frm_Edit_Application_Type frm = new frm_Edit_Application_Type((int)dgvManageApplicationType.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            RefreshDataApplicationType();
        }
    }
}
