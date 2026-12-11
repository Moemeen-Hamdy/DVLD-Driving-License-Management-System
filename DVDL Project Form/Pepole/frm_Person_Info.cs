using System;
using System.Windows.Forms;

namespace DVDL_Project.Pepole
{
    public partial class frm_Person_Info : Form
    {
        public frm_Person_Info()
        {
            InitializeComponent();
        }

        public frm_Person_Info(int ID)
        {
            InitializeComponent();
            user_Control_People_Info1.LoadPersonInfo(ID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
