using Business_Layer_DVLD;
using System.Windows.Forms;

namespace DVDL_Project.Users.Control
{
    public partial class User_Control_User_Info : UserControl
    {
        private int _UserID;
        private clsUsers _User;
        public int UserID
        {
            get
            {
                return _UserID;
            }
        }
        public clsUsers SelectedUser
        {
            get
            {
                return _User;
            }
        }

        public User_Control_User_Info()
        {
            InitializeComponent();
        }

       public void ResetUserInfo()
        {
            user_Control_People_Info1.ResetPersonInfo();
            lblUserID.Text = "[???]";
            lblUserName.Text = "[???]";
            lblIsActive.Text = "[???]";
        }

        public void LodeUserInfo(int UserID)
        {
            _User = clsUsers.Find(UserID);
            if (_User == null)
            {
                ResetUserInfo();
                MessageBox.Show("No User with UserID : " + UserID.ToString(), "Error");
                return;
            }
            
            user_Control_People_Info1.LoadPersonInfo(_User.PersonID);
            lblUserID.Text=_User.UserID.ToString();
            lblUserName.Text = _User.UserName.ToString();
            if (_User.IsActive)
            {
                lblIsActive.Text = "True";
            }
            else
                lblIsActive.Text = "False";
        }













    }
}
