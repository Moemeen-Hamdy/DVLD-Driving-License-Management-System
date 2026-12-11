using Data_Access_Layer_DVLD;
using System;
using System.Data;

namespace Business_Layer_DVLD
{
    public class clsApplication
    {
        public enum enMode
        {
            AddMode = 0, updateMode = 1
        }
        public enum enApplicationType
        {
            NewDivingLicense = 1, RenewDrivingLicense = 2, ReplaceLostDrivingLicense = 3,
            ReplaceDamagedDrivingLicense = 4, ReleaseDetainedDrivingLicsense = 5, NewInternationalLicense = 6, RetakeTest = 7
        }
        public enum enApplicationStatus
        {
            New = 1, Cancelled = 2, Completed = 3
        }
        public enMode Mode = enMode.AddMode;

        public int ApplicationID
        {
            get; set;
        }
        public int ApplicantPersonID
        {
            get; set;
        }
        public clsPeople ApplicantPersonInfo;
        public DateTime ApplicationDate
        {
            get; set;
        }
        public int ApplicationTypeID
        {
            get; set;
        }
        public clsApplicationType ApplicationTypeInfo;
        public enApplicationStatus ApplicationStatus
        {
            get; set;
        }
        public string StatusText
        {
            get
            {

                switch (ApplicationStatus)
                {
                    case enApplicationStatus.New:
                        return "New";
                    case enApplicationStatus.Cancelled:
                        return "Cancelled";
                    case enApplicationStatus.Completed:
                        return "Completed";
                    default:
                        return "Unknown";
                }
            }

        }
        public DateTime LastStatusDate
        {
            get; set;
        }
        public decimal PaidFees
        {
            get; set;
        }
        public int CreatedByUserID
        {
            get; set;
        }
        public clsUsers CreatedByUserInfo;


        public clsApplication()
        {
            this.Mode = enMode.AddMode;
            this.ApplicationID = -1;
            this.ApplicantPersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = -1;
            this.ApplicationStatus = enApplicationStatus.New;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = -1;
            this.CreatedByUserID = -1;
        }
        private clsApplication(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate, int ApplicationTypeID,
             enApplicationStatus ApplicationStatus, DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID)
        {
            this.Mode = enMode.updateMode;
            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicantPersonInfo = clsPeople.Find(ApplicantPersonID);
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationTypeInfo = clsApplicationType.Find(ApplicationTypeID);
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedByUserInfo = clsUsers.Find(CreatedByUserID);
        }
        public static clsApplication Find(int ApplicationID)
        {
            int ApplicantPersonID = -1, ApplicationTypeID = -1, CreatedByUserID = -1;
            DateTime ApplicationDate = DateTime.Now, LastStatusDate = DateTime.Now;
            byte ApplicationStatus = 0;
            decimal PaidFees = -1;
            if (clsApplicationDataIn_DB.GetApplicationByID(ApplicationID, ref ApplicantPersonID, ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus, ref LastStatusDate, ref PaidFees, ref CreatedByUserID))
            {
                return new clsApplication(ApplicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, (enApplicationStatus)ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);
            }
            else
            {
                return null;
            }

        }
        private bool _AddNewApplication()
        {
            this.ApplicationID = clsApplicationDataIn_DB.AddNewApplication(this.ApplicantPersonID, this.ApplicationDate, this.ApplicationTypeID, (byte)this.ApplicationStatus, this.LastStatusDate, this.PaidFees, this.CreatedByUserID);
            return (this.ApplicationID != -1);
        }
        private bool _UpdateApplication()
        {
            return clsApplicationDataIn_DB.UpdateApplication(this.ApplicationID, this.ApplicantPersonID, this.ApplicationDate, this.ApplicationTypeID, (byte)this.ApplicationStatus, this.LastStatusDate, this.PaidFees, this.CreatedByUserID);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddMode:
                    if (_AddNewApplication())
                    {
                        Mode = enMode.updateMode;
                        return true;
                    }
                    else
                        return false;
                case enMode.updateMode:
                    return _UpdateApplication();
            }
            return false;
        }
        public static bool DeleteApplication(int ID)
        {
            return clsApplicationDataIn_DB.DeleteApplication(ID);
        }
        public static DataTable GetAllApplication()
        {
            return clsApplicationDataIn_DB.GetAllApplications();
        }
        public bool Cancel()
        {
            return clsApplicationDataIn_DB.UpdateStatus(ApplicationID, 2);
        }
        public bool Delete()
        {
            return clsApplicationDataIn_DB.DeleteApplication(this.ApplicationID);
        }
        public bool SetComplete()
        {
            return clsApplicationDataIn_DB.UpdateStatus(ApplicationID, 3);
        }
        public bool IsApplicationsExist(int ApplicationID)
        {
            return clsApplicationDataIn_DB.IsApplicationsExist(ApplicationID);
        }
        public static int GetActiveApplicationID(int PersonID, int LicenseClassID)
        {
            return clsApplicationDataIn_DB.GetActiveApplicationID(PersonID, LicenseClassID);
        }

        public static int GetActiveApplicationIDForLicevcseClass(int PersonID, int ApplicationTypeID, int LicenseClassID)
        {
            return clsApplicationDataIn_DB.GetActiveApplicationForLicenseClassID(PersonID, ApplicationTypeID, LicenseClassID);
        }

    }
}
