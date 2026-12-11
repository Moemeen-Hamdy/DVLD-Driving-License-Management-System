using Data_Access_Layer_DVLD;
using System;
using System.Data;

namespace Business_Layer_DVLD
{
    public class clsPeople
    {
        public enum enMode
        {
            AddMode = 0, updateMode = 1
        }
        public enMode Mode = enMode.AddMode;
        public int ID
        {
            get; set;
        }
        public string NationalNo
        {
            get; set;
        }
        public string FirstName
        {
            get; set;
        }
        public string SecondName
        {
            get; set;
        }
        public string ThirdName
        {
            get; set;
        }
        public string LastName
        {
            get; set;
        }
        public string FullName
        {
            get
            {
                return FirstName+" " + SecondName +" "+ ThirdName+ " " + LastName;
            }
        }
        public DateTime DateOfBirth
        {
            get; set;
        }
        public string Gendor
        {
            get; set;
        }
        public string Address
        {
            get; set;
        }
        public string Phone
        {
            get; set;
        }
        public string Email
        {
            get; set;
        }
        public clsCountrys CountrysInfo;
        public int NationalityCountryID
        {
            get; set;
        }
        public string ImagePath
        {
            get; set;
        }
        public clsPeople()
        {
            this.Mode = enMode.AddMode;
            this.ID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Gendor = "";
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";
        }
        private clsPeople(int ID, string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName,
            DateTime DateOfBirth, string Gendor, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            this.Mode = enMode.updateMode;
            this.ID = ID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;
            this.CountrysInfo = clsCountrys.FindCountryID(NationalityCountryID);

        }

        public static clsPeople Find(int ID)
        {
            string NationalNo = "", FirstName = "", SecondName = "", ThirdName = "",
                LastName = "", Address = "", Phone = "", Email = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            int NationalityCountryID = -1;
            string Gendor = "";
            if (clsPeopleDataIn_DB.GetPeopleByID(ID, ref NationalNo, ref FirstName, ref SecondName, ref ThirdName, ref LastName,
                  ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            {
                return new clsPeople(ID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                    DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            }
            else
                return null;

        }
        public static clsPeople Find(string NationalNo)
        {
            int ID = -1, NationalityCountryID = -1;
            string FirstName = "", SecondName = "", ThirdName = "", Gendor = "",
             LastName = "", Address = "", Phone = "", Email = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;

            if (clsPeopleDataIn_DB.GetPeopleByNationalNo(NationalNo, ref ID, ref FirstName, ref SecondName, ref ThirdName, ref LastName,
                  ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            {
                return new clsPeople(ID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                    DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            }
            else
                return null;

        }

        private bool _AddNewPeople()
        {
            this.ID = clsPeopleDataIn_DB.AddNewPeople(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName,
                this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
            return (this.ID != -1);
        }

        private bool _UpdatePeople()
        {
            return clsPeopleDataIn_DB.UpdatePeople(this.ID, this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName,
                this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddMode:
                    if (_AddNewPeople())
                    {
                        Mode = enMode.updateMode;
                        return true;
                    }
                    else
                        return false;
                case enMode.updateMode:
                    return _UpdatePeople();
            }
            return false;
        }
        public static bool DeletePeople(int ID)
        {
            return clsPeopleDataIn_DB.DeletePeople(ID);
        }
        public static DataTable GetAllPeople()
        {
            return clsPeopleDataIn_DB.GetAllPeople();
        }
        public static bool IsPeopleExist(int ID)
        {
            return clsPeopleDataIn_DB.IsPeopleExist(ID);
        }
        public static bool IsPeopleExist(string NationalNo)
        {
            return clsPeopleDataIn_DB.IsPeopleExist(NationalNo);
        }
    }
}
