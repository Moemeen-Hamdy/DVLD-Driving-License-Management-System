using Data_Access_Layer_DVLD;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Layer_DVLD
{
    public class clsTestType
    {

        public enum enMode
        {
            AddMode = 0, updateMode = 1
        }
        public enMode Mode = enMode.AddMode;
        public enum enTestType { VisionTest = 1, WrittenTest = 2, StreetTest = 3 };
        public clsTestType.enTestType enTestTypeID
        {
            set; get;
        }
     
        public string TestTypeTitle
        {
            get; set;
        }
        public string TestTypeDescription
        {
            get; set;
        }
        public decimal TestTypeFees
        {
            get; set;
        }

        public clsTestType()
        {
            this.enTestTypeID = clsTestType.enTestType.VisionTest;
            this.Mode = enMode.AddMode;
           
            this.TestTypeTitle = "";
            this.TestTypeDescription = "";
            this.TestTypeFees = -1;
        }
        private clsTestType(clsTestType.enTestType ID, string TestTypeTitle, string TestTypeDescription, decimal TestTypeFees)
        {
            this.Mode = enMode.updateMode;
            this.enTestTypeID = ID;
            this.TestTypeTitle = TestTypeTitle;
            this.TestTypeDescription = TestTypeDescription;
            this.TestTypeFees = TestTypeFees;
        }
        public static clsTestType Find(clsTestType.enTestType TestTypeID)
        {
            string TestTypeTitle = "", TestTypeDescription = "";
            decimal TestTypeFees = -1;
            if (clsTestTypeDataIn_DB.GetTestTypeByID((int)TestTypeID, ref TestTypeTitle, ref TestTypeDescription, ref TestTypeFees))
            {
                return new clsTestType(TestTypeID, TestTypeTitle,TestTypeDescription ,TestTypeFees);
            }
            else
            {
                return null;
            }

        }
        private bool _AddNewTestType()
        {
            this.enTestTypeID = (clsTestType.enTestType)clsTestTypeDataIn_DB.AddNewTestType(this.TestTypeTitle,this.TestTypeDescription ,this.TestTypeFees);
            return (this.TestTypeTitle != "");
        }
        private bool _UpdateTestType()
        {
            return clsTestTypeDataIn_DB.UpdateTestType((int)this.enTestTypeID, this.TestTypeTitle, this.TestTypeDescription, this.TestTypeFees);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddMode:
                    if (_AddNewTestType())
                    {
                        Mode = enMode.updateMode;
                        return true;
                    }
                    else
                        return false;
                case enMode.updateMode:
                    return _UpdateTestType();
            }
            return false;
        }
        public static bool DeleteTestType(int ID)
        {
            return clsTestTypeDataIn_DB.DeleteTestType(ID);
        }
        public static DataTable GetAllTestType()
        {
            return clsTestTypeDataIn_DB.GetAllTestTypes();
        }






    }
}
