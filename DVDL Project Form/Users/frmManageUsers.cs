using Business_Layer_DVLD;
using DVDL_Project.Users;
using System.Data;
using System.Windows.Forms;

namespace DVDL_Project
{
    public partial class frmManageUsers : Form
    {
        private static DataTable _dtAllUsers = clsUsers.GetAllUser();
        private DataTable _dtUsers = _dtAllUsers.DefaultView.ToTable(false, "UserID", "UserName", "FullName", "IsActive");

        public frmManageUsers()
        {
            InitializeComponent();
        }

        public void LodeData()
        {
            dgvManageUser.DataSource = clsUsers.GetAllUser();
        }

        private void RefreshDataUsers()
        {
            _dtAllUsers = clsUsers.GetAllUser();
            _dtUsers = _dtAllUsers.DefaultView.ToTable(false, "UserID", "UserName", "FullName", "IsActive");
            dgvManageUser.DataSource = _dtUsers;
        }
        private void frmManageUsers_Load(object sender, System.EventArgs e)
        {
            dgvManageUser.DataSource = _dtUsers;
            cbFulterUser.SelectedIndex = 0;
            if (dgvManageUser.Rows.Count > 0)
            {
                dgvManageUser.Columns[0].HeaderText = "User ID";
                dgvManageUser.Columns[0].Width = 90;

                dgvManageUser.Columns[1].HeaderText = "User Name";
                dgvManageUser.Columns[1].Width = 100;

                dgvManageUser.Columns[2].HeaderText = "Full Name";
                dgvManageUser.Columns[2].Width = 300;

                dgvManageUser.Columns[3].HeaderText = "Is Active";
                dgvManageUser.Columns[3].Width = 90;
            }
        }

        private void textBoxFulterUser_TextChanged(object sender, System.EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFulterUser.Text)
            {
                case "User ID":
                    FilterColumn = "UserID";
                    break;
                case "User Name":
                    FilterColumn = "UserName";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                default:
                    FilterColumn = "Noun";
                    break;
            }
            if (textBoxFulterUser.Text.Trim() == "" || FilterColumn == "Noun")
            {
                _dtUsers.DefaultView.RowFilter = "";
                return;
            }
            if (FilterColumn == "UserID")
            {
                _dtUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, textBoxFulterUser.Text);
            }
            else
            {
                _dtUsers.DefaultView.RowFilter = string.Format("[{0}] LIKE '%{1}%'", FilterColumn, textBoxFulterUser.Text);
            }
        }

        private void cbFulterUser_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            textBoxFulterUser.Visible = (cbFulterUser.Text != "Noun");
            if (textBoxFulterUser.Visible)
            {
                textBoxFulterUser.Text = "";
                textBoxFulterUser.Focus();
            }


        }

        private void btnAddUser_Click(object sender, System.EventArgs e)
        {
            frm_Add_User frm = new frm_Add_User();
            frm.ShowDialog();
            RefreshDataUsers();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            frm_User_Info frm = new frm_User_Info((int)dgvManageUser.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            frm_Add_User frm = new frm_Add_User(-1);
            frm .ShowDialog();
            RefreshDataUsers();
        }

        private void editToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            frm_Add_User frm = new frm_Add_User((int)dgvManageUser.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            RefreshDataUsers();
        }

        private void deleteToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want Delete User ID : " + dgvManageUser.CurrentRow.Cells[0].Value, "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
            {
                MessageBox.Show("User Delete Successfully.", "Sussessful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                clsUsers.DeleteUser((int)dgvManageUser.CurrentRow.Cells[0].Value);
            }
            else
                MessageBox.Show("User Delete is not Successful.", "Sussessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
            RefreshDataUsers();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            frm_Change_Password frm = new frm_Change_Password((int)dgvManageUser.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}
