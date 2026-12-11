using Business_Layer_DVLD;
using DVDL_Project.Pepole;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVDL_Project
{
    public partial class frmManagePeople : Form
    {
        private static DataTable _dtAllPeople = clsPeople.GetAllPeople();
        private DataTable _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo",
            "FirstName", "SecondName", "ThirdName", "LastName", "Gendor", "DateOfBirth", "CountryName", "Phone", "Email", "ImagePath");


        public frmManagePeople()
        {
            InitializeComponent();

        }

        private void btnAddPeolpe_Click(object sender, EventArgs e)
        {
            frmAdd_Edit_People_Info frm = new frmAdd_Edit_People_Info();
            frm.ShowDialog();
            _Refresh();
        }

        private void _Refresh()
        {
            _dtAllPeople = clsPeople.GetAllPeople();
            _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo",
            "FirstName", "SecondName", "ThirdName", "LastName", "Gendor", "DateOfBirth", "CountryName", "Phone", "Email", "ImagePath");

            dgvManagePeople.DataSource = _dtPeople;

        }


        private void frmManagePeople_Load(object sender, EventArgs e)
        {
            dgvManagePeople.DataSource = _dtPeople;
            cbFilterPeolpe.SelectedIndex = 0;

            if (dgvManagePeople.Rows.Count > 0)
            {
                dgvManagePeople.Columns[0].HeaderText = "Person ID";
                dgvManagePeople.Columns[0].Width = 110;

                dgvManagePeople.Columns[1].HeaderText = "National No";
                dgvManagePeople.Columns[1].Width = 120;

                dgvManagePeople.Columns[2].HeaderText = "First Name";
                dgvManagePeople.Columns[2].Width = 130;

                dgvManagePeople.Columns[3].HeaderText = "Second Name";
                dgvManagePeople.Columns[3].Width = 130;

                dgvManagePeople.Columns[4].HeaderText = "Third Name";
                dgvManagePeople.Columns[4].Width = 130;

                dgvManagePeople.Columns[5].HeaderText = "Last Name";
                dgvManagePeople.Columns[5].Width = 130;

                dgvManagePeople.Columns[6].HeaderText = "Gendor";
                dgvManagePeople.Columns[6].Width = 110;

                dgvManagePeople.Columns[7].HeaderText = "Date Of Birth";
                dgvManagePeople.Columns[7].Width = 140;

                dgvManagePeople.Columns[8].HeaderText = "Country";
                dgvManagePeople.Columns[8].Width = 120;

                dgvManagePeople.Columns[9].HeaderText = "Phone";
                dgvManagePeople.Columns[9].Width = 120;

                dgvManagePeople.Columns[10].HeaderText ="Email";
                dgvManagePeople.Columns[10].Width = 170;

                dgvManagePeople.Columns[11].HeaderText ="image";
                dgvManagePeople.Columns[11].Width = 170;

            }

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Person_Info frm = new frm_Person_Info((int)dgvManagePeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _Refresh();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdd_Edit_People_Info frm = new frmAdd_Edit_People_Info(-1);
            frm.ShowDialog();
            _Refresh();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdd_Edit_People_Info frm = new frmAdd_Edit_People_Info((int)dgvManagePeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _Refresh();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want Delete Person ID : " + dgvManagePeople.CurrentRow.Cells[0].Value, "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
            {
                MessageBox.Show("Person Delete Successfully.", "Sussessful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                clsPeople.DeletePeople((int)dgvManagePeople.CurrentRow.Cells[0].Value);
            }
            else
                MessageBox.Show("Person Delete is not Successful.", "Sussessful", MessageBoxButtons.OK, MessageBoxIcon.Error);

            _Refresh();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilterPeolpe.Text)
            {
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "National No":
                    FilterColumn = "NationalNo";
                    break;
                case "First Name":
                    FilterColumn = "FirstName";
                    break;
                case "Second Name":
                    FilterColumn = "SecondName";
                    break;
                case "Third Name":
                    FilterColumn = "ThirdName";
                    break;
                case "Last Name":
                    FilterColumn = "LastName";
                    break;

                case "Country Name":
                    FilterColumn = "Country";
                    break;
                case "Gendor":
                    FilterColumn = "Gendor";
                    break;
                case "Phone":
                    FilterColumn = "Phone";
                    break;
                case "Email":
                    FilterColumn = "Email";
                    break;
                default:
                    FilterColumn = "None";
                    break;

            }

            if (textBox1.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtPeople.DefaultView.RowFilter = "";
                return;
            }
            if (FilterColumn == "PersonID")
                _dtPeople.DefaultView.RowFilter = string.Format("[{0}]={1}", FilterColumn, textBox1.Text);
            else
                _dtPeople.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, textBox1.Text);

        }

        private void cbFilterPeolpe_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox1.Visible = (cbFilterPeolpe.Text != "None");
            if (textBox1.Visible)
            {
                textBox1.Text = "";
                textBox1.Focus();
            }
        }

     
    }
}
