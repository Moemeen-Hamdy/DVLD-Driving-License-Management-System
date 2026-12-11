using Business_Layer_DVLD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDL_Project.Applications.Schedule_Test
{
    public partial class frm_Schedule_Test : Form
    {
        private int _LocalDrivingLicenseApplicationID = -1;
        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;
        private int _Appointment = -1;

        public frm_Schedule_Test()
        {
            InitializeComponent();
        }

        public frm_Schedule_Test(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID, int Appointment = -1)
        {
            InitializeComponent();

            _LocalDrivingLicenseApplicationID= LocalDrivingLicenseApplicationID;
            _TestTypeID= TestTypeID;
            _Appointment=Appointment;
        }

        private void frm_Schedule_Test_Load(object sender, EventArgs e)
        {
            user_Control_Schedule_Test1.TestTypeID = _TestTypeID;
            user_Control_Schedule_Test1.LoadInfo(_LocalDrivingLicenseApplicationID, _Appointment);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
