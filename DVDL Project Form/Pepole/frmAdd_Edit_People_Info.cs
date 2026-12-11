using Business_Layer_DVLD;
using DVDL_Project.Class;
using DVDL_Project.Properties;
using System;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace DVDL_Project
{
    public partial class frmAdd_Edit_People_Info : Form
    {
        public delegate void DataBackEventHandler(object sender, int PersonID);
        public event DataBackEventHandler DataBack;

        public frmAdd_Edit_People_Info()
        {
            InitializeComponent();
            rbMale.Checked = true;
            textBoxFirst.Focus();
            dateTimePickerBrith.MaxDate = DateTime.Today.AddYears(-18);
            dateTimePickerBrith.Value = dateTimePickerBrith.MaxDate;
            dateTimePickerBrith.MinDate = DateTime.Today.AddYears(-100);

            llblRemove.Visible = false;


        }

        public enum enMode
        {
            AddNew = 0, Update = 1
        }
        private enMode _Mode;
        int _PeopleID;
        clsPeople _Person;


        public frmAdd_Edit_People_Info(int ID)
        {
            InitializeComponent();

            _PeopleID = ID;
            if (_PeopleID == -1)
            {
                _Mode = enMode.AddNew;
            }
            else
                _Mode = enMode.Update;
        }

        private void _ResetDefualtValues()
        {
            _FillCountryInComboBox();
            if (_Mode == enMode.AddNew)
            {
                lblTitelAddOrEdit.Text = "Add New Person";
                _Person = new clsPeople();

                return;
            }
            _Person = clsPeople.Find(_PeopleID);
            if (_Person == null)
            {
                MessageBox.Show("This is not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            textBoxFirst.Text = "";
            textBoxSecond.Text = "";
            textBoxThird.Text = "";
            textBoxLast.Text = "";
            textBoxNationalNo.Text = "";
            textBoxEmail.Text = _Person.Email;
            textBoxAddress.Text = _Person.Address;
            dateTimePickerBrith.Value = _Person.DateOfBirth;
            textBoxPhone.Text = _Person.Phone;
            comboBoxCountry.SelectedIndex = comboBoxCountry.FindString("Egypt");

            if (!string.IsNullOrWhiteSpace(_Person.ImagePath) &&
                    _Person.ImagePath != "Null" &&
                    System.IO.File.Exists(_Person.ImagePath))
            {
                pictureBoxImage.Load(_Person.ImagePath);
            }
            else
            {
                pictureBoxImage.Image = null;
            }
            llblRemove.Visible = (pictureBoxImage.Image != null);


        }

        private void _LodeDatePeopleInfo()
        {
            lblTitelAddOrEdit.Text = "Update Person";
            _Person = clsPeople.Find(_PeopleID);
            if (_Person == null)
            {
                MessageBox.Show("No Person With ID : " + _PeopleID, "Person Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            lblPersonID.Text = _PeopleID.ToString();
            textBoxFirst.Text = _Person.FirstName;
            textBoxSecond.Text = _Person.SecondName;
            textBoxThird.Text = _Person.ThirdName;
            textBoxLast.Text = _Person.LastName;
            textBoxNationalNo.Text = _Person.NationalNo;
            if (_Person.Gendor == "Male")
            {
                rbMale.Checked = true;
            }
            else
            {
                rbFemale.Checked = true;
            }
            textBoxEmail.Text = _Person.Email;
            textBoxAddress.Text = _Person.Address;
            dateTimePickerBrith.Value = _Person.DateOfBirth;
            textBoxPhone.Text = _Person.Phone;
            comboBoxCountry.SelectedIndex = comboBoxCountry.FindString(clsCountrys.FindCountryID(_Person.NationalityCountryID).CountryName);

            if (_Person.ImagePath != "NULL" )
            {
                pictureBoxImage.Load(_Person.ImagePath);
            }

            llblRemove.Visible = (_Person.ImagePath != "");
        }
        private void frmAdd_Edit_People_Info_Load(object sender, EventArgs e)
        {
            textBoxFirst.Focus();

            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LodeDatePeopleInfo();
        }


        public void _FillCountryInComboBox()
        {
            DataTable dt = new DataTable();
            dt = clsCountrys.GetAllCountry();
            foreach (DataRow row in dt.Rows)
            {
                comboBoxCountry.Items.Add(row["CountryName"]);
            }


        }

        private void llblSetImage_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string SelectFilePath = openFileDialog1.FileName;
                pictureBoxImage.Load(SelectFilePath);
                llblRemove.Visible = true;
            }
        }

        private void rbMale_CheckedChanged_1(object sender, EventArgs e)
        {
            if (rbMale.Checked)
            {
                pictureBoxImage.Image = Resources.Male;
            }
        }

        private void rbFemale_CheckedChanged_1(object sender, EventArgs e)
        {
            if (rbFemale.Checked)
            {
                pictureBoxImage.Image = Resources.Female;
            }
        }



        private void llblRemove_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBoxImage.Image = null;

            if (rbMale.Checked)
            {
                pictureBoxImage.Image = Resources.Male;
            }
            else
                pictureBoxImage.Image = Resources.Female;
            llblRemove.Visible = false;

        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some Filed are not valide!, put the mouse over the red icon", "Check Fileds", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!_handlePersonImage())
                return;


            int CountryID = clsCountrys.FindCountryName(comboBoxCountry.Text).CountryID;

            _Person.FirstName = textBoxFirst.Text.Trim();
            _Person.SecondName = textBoxSecond.Text.Trim();
            _Person.ThirdName = textBoxThird.Text.Trim();
            _Person.LastName = textBoxLast.Text.Trim();
            _Person.NationalNo = textBoxNationalNo.Text.Trim();
            if (rbMale.Checked)
            {
                _Person.Gendor = "Male";
            }
            else
            {
                _Person.Gendor = "Female";
            }
            _Person.Email = textBoxEmail.Text.Trim();
            _Person.Address = textBoxAddress.Text.Trim();
            _Person.DateOfBirth = dateTimePickerBrith.Value;
            _Person.Phone = textBoxPhone.Text.Trim();
            if (pictureBoxImage.ImageLocation != null)
            {
                _Person.ImagePath = pictureBoxImage.ImageLocation;
            }
            else
                _Person.ImagePath = "";
            _Person.NationalityCountryID = CountryID;

            if (_Person.Save())
            {
                lblTitelAddOrEdit.Text = "Update Person";
                lblPersonID.Text = _Person.ID.ToString();
                MessageBox.Show("Data Save Successfully");
                _Mode = enMode.Update;

                DataBack?.Invoke(this, _Person.ID);
            }
            else
                MessageBox.Show("Error: Data is not Saved Successfully");

        }

        private bool _handlePersonImage()
        {
            if (_Person.ImagePath != pictureBoxImage.ImageLocation)
            {
                if (_Person.ImagePath != "")
                {
                    try
                    {
                        File.Delete(_Person.ImagePath);
                    }
                    catch (IOException) { }
                }


                if (pictureBoxImage.ImageLocation != null)
                {
                    string SourceImageFile = pictureBoxImage.ImageLocation.ToString();
                    if (clsUtil.SaveImageToProjectFolder(ref SourceImageFile))
                    {
                        pictureBoxImage.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copy Image File", "Error");
                        return false;
                    }
                }
            }
            return true;
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }

        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            TextBox Temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "This Field is required!");
            }
            else
            {
                errorProvider1.SetError(Temp, null);
            }

        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {

            if (textBoxEmail.Text.Trim() == "")
                return;

            if (string.IsNullOrEmpty(textBoxEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxEmail, "This Field is required!");
            }
            else
            {
                errorProvider1.SetError(textBoxEmail, null);
            }

        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxNationalNo, "This Field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(textBoxNationalNo, null);
            }
            if (textBoxNationalNo.Text.Trim() != _Person.NationalNo && clsPeople.IsPeopleExist(textBoxNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxNationalNo, "National Number is used for another person");
                return;
            }
            else
                errorProvider1.SetError(textBoxNationalNo, null);
        }

        private void textBoxEmail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
