using Data_Access_Layer_DVLD;
using System.Data;

namespace Business_Layer_DVLD
{
    public class clsUsers
    {
        public enum enMode
        {
            AddMode = 0, updateMode = 1
        }
        public enMode Mode = enMode.AddMode;

        public int UserID
        {
            get; set;
        }
        public int PersonID
        {
            get; set;
        }
        public clsPeople peopleInfo;
        public string UserName
        {
            get; set;
        }
        public string Password
        {
            get; set;
        }
        public bool IsActive
        {
            get; set;
        }

        public clsUsers()
        {
            this.Mode = enMode.AddMode;
            this.UserID = -1;
            this.PersonID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = false;
        }
        private clsUsers(int UserID, int PersonID, string UserName, string Password, bool IsActive)
        {
            this.Mode = enMode.updateMode;
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.peopleInfo = clsPeople.Find(PersonID);
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;

        }

        public static clsUsers Find(int UserID)
        {
            int PersonID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            if (clsUserDataIn_DB.GetUserByID(UserID, ref PersonID, ref UserName, ref Password, ref IsActive))
            {
                return new clsUsers(UserID, PersonID, UserName, Password, IsActive);
            }
            else
                return null;

        }
        public static clsUsers FindByPersonID(int PersonID)
        {
            int UserID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            if (clsUserDataIn_DB.GetUserByPersonID(PersonID, ref UserID, ref UserName, ref Password, ref IsActive))
            {
                return new clsUsers(UserID, PersonID, UserName, Password, IsActive);
            }
            else
                return null;

        }
        public static clsUsers Find(string UserName)
        {
            int PersonID = -1, UserID = -1;
            string Password = "";
            bool IsActive = false;

            if (clsUserDataIn_DB.GetUserByUserName(UserName, ref UserID, ref PersonID, ref Password, ref IsActive))
            {
                return new clsUsers(UserID, PersonID, UserName, Password, IsActive);
            }
            else
                return null;

        }
        public static clsUsers FindByUserNamePassword(string UserName, string Password)
        {
            int PersonID = -1, UserID = -1;
            bool IsActive = false;

            if (clsUserDataIn_DB.GetUserByUserNameAndPassword(UserName, Password, ref UserID, ref PersonID, ref IsActive))
                return new clsUsers(UserID, PersonID, UserName, Password, IsActive);
            else
                return null;

        }
        private bool _AddNewUser()
        {
            this.UserID = clsUserDataIn_DB.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive);
            return (this.UserID != -1);
        }
        private bool _UpdateUser()
        {
            return clsUserDataIn_DB.UpdateUser(this.UserID, this.PersonID, this.UserName, this.Password, this.IsActive);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddMode:
                    if (_AddNewUser())
                    {
                        Mode = enMode.updateMode;
                        return true;
                    }
                    else
                        return false;
                case enMode.updateMode:
                    return _UpdateUser();
            }
            return false;
        }
        public static bool DeleteUser(int ID)
        {
            return clsUserDataIn_DB.DeleteUser(ID);
        }
        public static DataTable GetAllUser()
        {
            return clsUserDataIn_DB.GetAllUsers();
        }
        public static bool IsUserExist(int UserID)
        {
            return clsUserDataIn_DB.IsUserExist(UserID);
        }
        public static bool IsUserExistForPersonID(int PersonID)
        {
            return clsUserDataIn_DB.IsUserExistForPersonID(PersonID);
        }
        public static bool IsUserExist(string UserName)
        {
            return clsUserDataIn_DB.IsUserExist(UserName);
        }

    }
}

