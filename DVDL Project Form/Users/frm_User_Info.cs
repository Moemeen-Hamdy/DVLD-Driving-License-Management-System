using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDL_Project.Users
{
    public partial class frm_User_Info : Form
    {
        public frm_User_Info()
        {
            InitializeComponent();
        }

        public frm_User_Info(int ID)
        {
            InitializeComponent();
            user_Control_User_Info1.LodeUserInfo(ID);
        }

       

        private void btnClose_Click(object sender, EventArgs e)
        {
this.Close();
        }
    }
}
