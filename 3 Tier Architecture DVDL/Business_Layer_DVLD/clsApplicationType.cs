using Data_Access_Layer_DVLD;
using System.Data;

namespace Business_Layer_DVLD
{
    public class clsApplicationType
    {
        public enum enMode
        {
            AddMode = 0, updateMode = 1
        }
        public enMode Mode = enMode.AddMode;

        public int ApplicationTypeID
        {
            get; set;
        }
        public string ApplicationTypeTitle
        {
            get; set;
        }
        public decimal ApplicationFees
        {
            get; set;
        }

        public clsApplicationType()
        {
            this.Mode = enMode.AddMode;
            this.ApplicationTypeID = -1;
            this.ApplicationTypeTitle = "";
            this.ApplicationFees = -1;
        }
        private clsApplicationType(int ApplicationTypeID, string ApplicationTypeTitle, decimal ApplicationFees)
        {
            this.Mode = enMode.updateMode;
            this.ApplicationTypeID=ApplicationTypeID;
            this.ApplicationTypeTitle=ApplicationTypeTitle;
            this.ApplicationFees=ApplicationFees;
        }
        public static clsApplicationType Find(int ApplicationTypeID)
        {
            string ApplicationTypeTitle = "";
            decimal ApplicationFees = -1;
            if (clsApplicationTypeDataIn_DB.GetApplicationTypeByID(ApplicationTypeID,ref ApplicationTypeTitle,ref ApplicationFees))
            {
                return new clsApplicationType(ApplicationTypeID, ApplicationTypeTitle, ApplicationFees);
            }
            else
            {
                return null;
            }

        }
        private bool _AddNewApplicationType()
        {
            this.ApplicationTypeID = clsApplicationTypeDataIn_DB.AddNewApplicationType( this.ApplicationTypeTitle, this.ApplicationFees);
            return (this.ApplicationTypeID != -1);
        }
        private bool _UpdateApplicationType()
        {
            return clsApplicationTypeDataIn_DB.UpdateApplicationType(this.ApplicationTypeID, this.ApplicationTypeTitle, this.ApplicationFees);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddMode:
                    if (_AddNewApplicationType())
                    {
                        Mode = enMode.updateMode;
                        return true;
                    }
                    else
                        return false;
                case enMode.updateMode:
                    return _UpdateApplicationType();
            }
            return false;
        }
        public static bool DeleteApplicationType(int ID)
        {
            return clsApplicationTypeDataIn_DB.DeleteApplicationType(ID);
        }
        public static DataTable GetAllApplicationType()
        {
            return clsApplicationTypeDataIn_DB.GetAllApplicationTypes();
        }

    }
}
