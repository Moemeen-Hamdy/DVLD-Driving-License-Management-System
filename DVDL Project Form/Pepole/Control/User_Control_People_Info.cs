using Business_Layer_DVLD;
using DVDL_Project.Properties;
using System.IO;
using System.Windows.Forms;

namespace DVDL_Project
{
    public partial class User_Control_People_Info : UserControl
    {
        private clsPeople _Person;
        private int _PersonID = -1;

        public clsPeople selectedPerson
        {
            get
            {
                return _Person;
            }
        }
        public int PersonID
        {
            get
            {
                return _PersonID;
            }
        }
        public User_Control_People_Info()
        {
            InitializeComponent();
        }
        public void ResetPersonInfo()
        {
            lblPersonID.Text = "[???]";
            lblName.Text = "[???]";
            lblNationalNo.Text = "[???]";
            lblGendor.Text = "[???]";
            lblEmail.Text = "[???]";
            lblAddress.Text = "[???]";
            lblCountry.Text = "[???]";
            lblDateOfBirth.Text = "[???]";
            lblPhone.Text = "[???]";
            pictureBoxImage.Image = Resources.Male;
        }
        public void LoadPersonInfo(int PersonID)
        {
            _Person = clsPeople.Find(PersonID);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person with PersonID : " + PersonID.ToString(), "Error");
                return;
            }
            _FillPersonInfo();
        }
        public void LoadPersonInfo(string NationalNo)
        {
            _Person = clsPeople.Find(NationalNo);
            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person with NationalNo : " + NationalNo.ToString(), "Error");
                return;
            }
            _FillPersonInfo();
        }
        private void _LodePersonImage()
        {
            if (_Person.Gendor=="Male")
            {
                pictureBoxImage.Image = Resources.Male;
            }
            else
                pictureBoxImage.Image = Resources.Female;
            string ImagePath = _Person.ImagePath;
            if (ImagePath!="")
            {
                if (File.Exists(ImagePath))
                {
                    pictureBoxImage.ImageLocation= ImagePath;
                }
            }
        }
        private void _FillPersonInfo()
        {
            linkLabel1.Enabled = true;
            _PersonID = _Person.ID;
            lblPersonID.Text = _Person.ID.ToString();
            lblName.Text = _Person.FullName;
            lblNationalNo.Text = _Person.NationalNo;
            lblGendor.Text = _Person.Gendor;
            if (_Person.Gendor == "Male")
            {
                label15.Image = Resources.Man_32;
            }
            else
            {
                label15.Image = Resources.Woman_32;

            }
            lblEmail.Text = _Person.Email;
            lblAddress.Text = _Person.Address;
            lblCountry.Text = clsCountrys.FindCountryID(_Person.NationalityCountryID).CountryName;
            lblDateOfBirth.Text = _Person.DateOfBirth.ToString("dd/MM/yyyy");
            lblPhone.Text = _Person.Phone;
            _LodePersonImage();
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAdd_Edit_People_Info frm = new frmAdd_Edit_People_Info(_PersonID);
            frm.ShowDialog();
            LoadPersonInfo(_PersonID);
        }

        private void User_Control_People_Info_Load(object sender, System.EventArgs e)
        {

        }
    }
}