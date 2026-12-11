using Business_Layer_DVLD;
using DVDL_Project.Pepole;
using System.Windows.Forms;

namespace DVDL_Project.Applications.Application_Tyep.Control
{
    public partial class User_Control_Application_Basic_Info : UserControl
    {
        private clsApplication _application;
        private int _applicationID = -1;
        public int ApplicationID
        {
            get
            {
                return _applicationID;
            }
        }

        public void ResetApplicationInfo()
        {
            _application=null;
            _applicationID = -1;
            
            lblApplicationID.Text = "???";
            lblStatus.Text = "???";
            lblFees.Text = "???";
            lblType.Text = "???";
            lblApplicant.Text = "???";
            lblDate.Text = "???";
            lblStatusDate.Text = "???";
            lblCreatedBy.Text = "???";
            
        }
        private void _FillApplicationInfo()
        {
            lblApplicationID.Text = _application.ApplicationID.ToString();
            switch (_application.ApplicationStatus)
            {
                case clsApplication.enApplicationStatus.New:
                    lblStatus.Text = "New";
                    break;

                case clsApplication.enApplicationStatus.Cancelled:
                    lblStatus.Text = "Cancelled";
                    break;

                case clsApplication.enApplicationStatus.Completed:
                    lblStatus.Text = "Completed";
                    break;
            }


            lblFees.Text =_application.PaidFees.ToString();
            lblType.Text = "New Local Driving License Service";
            lblApplicant.Text = _application.ApplicantPersonInfo.FullName;
            lblDate.Text = _application.ApplicationDate.ToString("dd/MM/yyyy");
            lblStatusDate.Text = _application.LastStatusDate.ToString("dd/MM/yyyy");
            lblCreatedBy.Text = _application.CreatedByUserInfo.UserName;

        }
        public void LoadApplicationInfo(int ApplicationID)
        {
            _application = clsApplication.Find(ApplicationID);
            if (_application == null)
            {
                ResetApplicationInfo();
                MessageBox.Show("No Application with ApplicationID = " + ApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            _applicationID = ApplicationID;
            _FillApplicationInfo();
        }


        public User_Control_Application_Basic_Info()
        {
            InitializeComponent();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frm_Person_Info frm = new frm_Person_Info(_application.ApplicantPersonInfo.ID);
            frm.ShowDialog();
        }
    }
}
