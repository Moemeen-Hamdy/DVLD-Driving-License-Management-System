using System;

namespace DVDL_Project.Applications.Local_Driving_License_Applications.Driver_Licenses_Histroy
{
    public partial class frm_Person_License_History : System.Windows.Forms.Form
    {
        private int _PersonID = -1; 
        public frm_Person_License_History(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_Person_License_History_Load(object sender, EventArgs e)
        {
            if (_PersonID != -1)
            {
                user_Control_Filter_Person1.LoadPersonInfo(_PersonID);
                user_Control_Filter_Person1.FilterEnabled = false;
                user_Control_Driver_Licenses1.LoadInfoByPersonID(_PersonID);
            }
            else
            {
                user_Control_Filter_Person1.Enabled = true;
                user_Control_Filter_Person1.FilterFocus();
            }

        }

        private void user_Control_Filter_Person1_OnPersonSelected(int obj)
        {
            {
                _PersonID = obj;
                if (_PersonID == -1)
                {
                    user_Control_Driver_Licenses1.Clear();
                }
                else
                    user_Control_Driver_Licenses1.LoadInfoByPersonID(_PersonID);
            }
        }
    }
}
