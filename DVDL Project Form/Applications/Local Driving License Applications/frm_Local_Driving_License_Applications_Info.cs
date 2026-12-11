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

namespace DVDL_Project.Applications.Local_Driving_License_Applications
{
    public partial class frm_Local_Driving_License_Applications_Info : Form
    {
      
        private int _ApplicationID=-1;

        public frm_Local_Driving_License_Applications_Info()
        {
            InitializeComponent();
        }
   
        
        public frm_Local_Driving_License_Applications_Info(int ApplicationID)
        {
            InitializeComponent();
            _ApplicationID = ApplicationID;
        }

        private void frm_Local_Driving_License_Applications_Info_Load(object sender, EventArgs e)
        {
            user_Control_Local_Driving_License_Application_Info1.LoadApplicationInfoByLocalDrivingLicenseApplicationID(_ApplicationID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
    }
}
