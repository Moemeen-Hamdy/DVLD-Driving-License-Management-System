using Data_Access_Layer_DVLD;
using System.Data;

namespace Business_Layer_DVLD
{
    public class clsCountrys
    {
        public int CountryID
        {
            get; set;
        }
        public string CountryName
        {
            get; set;
        }
        public clsCountrys()
        {
            this.CountryID = -1;
            this.CountryName = "";
        }
        private clsCountrys(int CountryID, string CountryName)
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
        }
        public static clsCountrys FindCountryID(int CountryID)
        {
            string CountryName = "";
            clsCountrys country = new clsCountrys();
            if (clsCountryData_In_DB.GitCountryByID(CountryID, ref CountryName))
            {
                return new clsCountrys(CountryID, CountryName);
            }
            else
                return null;
        }

        public static clsCountrys FindCountryName(string CountryName)
        {
            int CountryID = -1;
            clsCountrys country = new clsCountrys();
            if (clsCountryData_In_DB.GitCountryByName(ref CountryID, CountryName))
            {
                return new clsCountrys(CountryID, CountryName);
            }
            else
                return null;
        }
        public static DataTable GetAllCountry()
        {
            return clsCountryData_In_DB.GetAllCountry();
        }
    }
}
