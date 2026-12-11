using Business_Layer_DVLD;
using DVDL_Project.Properties;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVDL_Project.Applications.Schedule_Test
{
    public partial class frm_List_Test_Appointments : Form
    {
        public frm_List_Test_Appointments()
        {
            InitializeComponent();
        }

        public frm_List_Test_Appointments(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestType)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestType = TestType;
        }
        private int _LocalDrivingLicenseApplicationID;
        private clsTestType.enTestType _TestType = clsTestType.enTestType.VisionTest;
        private DataTable _dtLicenseTestAppointment;
        public void RefreshData()
        {

            _dtLicenseTestAppointment = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_LocalDrivingLicenseApplicationID, _TestType);
            dgvAppointments.DataSource = _dtLicenseTestAppointment;


        }
        private void _LoadTestTypeImageAndTitle()
        {
            switch (_TestType)
            {
                case clsTestType.enTestType.VisionTest:
                    {
                        lblTitle.Text = "Vision Test Appointments";
                        this.Text = lblTitle.Text;
                        pictureBox1.Image = Resources.Vision_512;
                        break;
                    }
                case clsTestType.enTestType.WrittenTest:
                    {
                        lblTitle.Text = "Written Test Appointments";
                        this.Text = lblTitle.Text;
                        pictureBox1.Image = Resources.Written_Test_512;
                        break;
                    }
                case clsTestType.enTestType.StreetTest:
                    {
                        lblTitle.Text = "Street Test Appointments";
                        this.Text = lblTitle.Text;
                        pictureBox1.Image = Resources.driving_test_512;
                        break;
                    }
            }
        }
        private void frm_List_Test_Appointments_Load(object sender, EventArgs e)
        {
            _LoadTestTypeImageAndTitle();
            user_Control_Local_Driving_License_Application_Info1.LoadApplicationInfoByLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationID);
            RefreshData();
            if (dgvAppointments.Rows.Count > 0)
            {
                dgvAppointments.Columns[0].HeaderText = "Appointment ID";
                dgvAppointments.Columns[0].Width = 80;
                dgvAppointments.Columns[1].HeaderText = "Appointment Date";
                dgvAppointments.Columns[1].Width = 150;
                dgvAppointments.Columns[2].HeaderText = "Paid Fees";
                dgvAppointments.Columns[2].Width = 70;
                dgvAppointments.Columns[3].HeaderText = "Is Locked";
                dgvAppointments.Columns[3].Width = 50;
            }
        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplications localDrivingLicenseApplications = clsLocalDrivingLicenseApplications.FindByLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationID);

            if (localDrivingLicenseApplications.IsThereAnActiveScheduledTest(_TestType))
            {
                MessageBox.Show("Person Already have an active appointment for this test, You cannot add new appointment", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsTest LastTest = localDrivingLicenseApplications.GetLastTestPerTestType(_TestType);
            if (LastTest == null)
            {
                frm_Schedule_Test frm1 = new frm_Schedule_Test(_LocalDrivingLicenseApplicationID, _TestType);
                frm1.ShowDialog();
                RefreshData();
                return;
            }
            if (LastTest.TestResult == true)
            {
                MessageBox.Show("This person already passed this test before, you can only retake faild test", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frm_Schedule_Test frm = new frm_Schedule_Test(LastTest.TestAppointmentInfo.LocalDrivingLicenseApplicationID, _TestType);
            frm.ShowDialog();
            RefreshData();

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentId = (int)dgvAppointments.CurrentRow.Cells[0].Value;
            frm_Schedule_Test frm = new frm_Schedule_Test(_LocalDrivingLicenseApplicationID, _TestType, TestAppointmentId);
            frm.ShowDialog();
            RefreshData();

        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvAppointments.CurrentRow.Cells[0].Value;
            frm_Take_Test frm = new frm_Take_Test(TestAppointmentID, _TestType);
            frm.ShowDialog();
            RefreshData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
