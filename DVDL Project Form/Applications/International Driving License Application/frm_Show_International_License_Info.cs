using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDL_Project.Applications.International_Driving_License_Application
{
    public partial class frm_Show_International_License_Info : Form
    {
        private int _InternationalLicenseID;
        public frm_Show_International_License_Info(int InternationalLicenseID)
        {
            InitializeComponent();
            _InternationalLicenseID = InternationalLicenseID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_Show_International_License_Info_Load(object sender, EventArgs e)
        {
            user_Control_Driver_International_License_Info1.LoadInfo(_InternationalLicenseID);
        }
    }
}
