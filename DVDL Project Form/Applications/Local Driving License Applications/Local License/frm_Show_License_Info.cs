using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDL_Project.Applications.Local_Driving_License_Applications.Local_License
{
    public partial class frm_Show_License_Info : Form
    {
        private int _LicenseID;

        public frm_Show_License_Info()
        {
            InitializeComponent();
        }

        public frm_Show_License_Info(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
        }

        private void frm_Show_License_Info_Load(object sender, EventArgs e)
        {
            user_Control_Driver_License_Info1.LoadInfo(_LicenseID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
