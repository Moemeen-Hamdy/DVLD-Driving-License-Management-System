using System;
using System.Data;
using System.Data.SqlClient;

namespace Data_Access_Layer_DVLD
{
    public class clsApplicationTypeDataIn_DB
    {
        public static bool GetApplicationTypeByID(int ApplicationTypeID, ref string ApplicationTypeTitle, ref decimal ApplicationFees)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = "SELECT * FROM ApplicationTypes Where ApplicationTypeID = @ApplicationTypeID ";
            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;


                    ApplicationTypeTitle = (string)reader["ApplicationTypeTitle"];
                    ApplicationFees = (decimal)reader["ApplicationFees"];


                }
                else
                    isFound = false;

            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { Connection.Close(); }
            return isFound;
        }
        public static int AddNewApplicationType(string ApplicationTypeTitle, decimal ApplicationFees)
        {
            int ID = -1;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "INSERT INTO ApplicationTypes (ApplicationTypeTitle,ApplicationFees)" +
                "VALUES(@ApplicationTypeTitle, @ApplicationFees)" +
                "select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
            command.Parameters.AddWithValue("@ApplicationFees", ApplicationFees);

            try
            {
                Connection.Open();
                object resalt = command.ExecuteScalar();
                if (resalt != null && int.TryParse(resalt.ToString(), out int inserted))
                {
                    ID = inserted;
                }
            }
            catch (Exception ex) { Console.WriteLine("Eror : " + ex.Message); }
            finally { Connection.Close(); }

            return ID;
        }
        public static bool UpdateApplicationType(int ApplicationTypeID, string ApplicationTypeTitle, decimal ApplicationFees)
        {
            int RowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "UPDATE ApplicationTypes SET ApplicationTypeTitle = @ApplicationTypeTitle,ApplicationFees = @ApplicationFees " +
                           "WHERE ApplicationTypeID = @ApplicationTypeID";


            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
            command.Parameters.AddWithValue("@ApplicationFees", ApplicationFees);

            try
            {
                Connection.Open();
                RowAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine("Eror : " + ex.Message); }
            finally { Connection.Close(); }
            return (RowAffected > 0);
        }
        public static bool DeleteApplicationType(int ApplicationTypeID)
        {
            int RowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = "DELETE FROM ApplicationTypes WHERE ApplicationTypeID = @ApplicationTypeID";
            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            try
            {
                Connection.Open();
                RowAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine("Eror : " + ex.Message); }
            finally { Connection.Close(); }
            return (RowAffected > 0);
        }
        public static DataTable GetAllApplicationTypes()
        {
            DataTable dataTable = new DataTable();
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "SELECT * FROM ApplicationTypes";

            SqlCommand command = new SqlCommand(Query, Connection);
            try
            {
                Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dataTable.Load(reader);
                }
            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { Connection.Close(); }
            return dataTable;
        }
    }
}
