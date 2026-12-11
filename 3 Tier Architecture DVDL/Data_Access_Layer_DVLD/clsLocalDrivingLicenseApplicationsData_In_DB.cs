using System;
using System.Data;
using System.Data.SqlClient;

namespace Data_Access_Layer_DVLD
{
    public class clsLocalDrivingLicenseApplicationsData_In_DB
    {
        public static bool GetLocalDrivingLicenseApplicationsByID(int LocalDrivingLicenseApplicationID, ref int ApplicationID, ref int LicenseClassID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = "SELECT * FROM LocalDrivingLicenseApplications Where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID ";
            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    LocalDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                    ApplicationID = (int)reader["ApplicationID"];
                    LicenseClassID = (int)reader["LicenseClassID"];


                }
                else
                    isFound = false;

            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { Connection.Close(); }
            return isFound;
        }
        public static bool GetLocalDrivingLicenseApplicationsByApplicationID(ref int LocalDrivingLicenseApplicationID, int ApplicationID, ref int LicenseClassID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = "SELECT * FROM LocalDrivingLicenseApplications Where ApplicationID = @ApplicationID ";
            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    LocalDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                    ApplicationID = (int)reader["ApplicationID"];
                    LicenseClassID = (int)reader["LicenseClassID"];


                }
                else
                    isFound = false;

            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { Connection.Close(); }
            return isFound;
        }
        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            DataTable dataTable = new DataTable();
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "SELECT * FROM LocalDrivingLicenseApplications_View order by ApplicationDate desc";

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
        public static int AddNewLocalDrivingLicenseApplications(int ApplicationID, int LicenseClassID)
        {
            int ID = -1;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "INSERT INTO LocalDrivingLicenseApplications(ApplicationID,LicenseClassID)" +
                           "VALUES(@ApplicationID, @LicenseClassID)" +
                           "select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);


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
        public static bool UpdateLocalDrivingLicenseApplications(int LocalDrivingLicenseApplicationID, int ApplicationID, int LicenseClassID)
        {
            int RowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "UPDATE LocalDrivingLicenseApplications SET ApplicationID = @ApplicationID,LicenseClassID = @LicenseClassID " +
                           "WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";


            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            try
            {
                Connection.Open();
                RowAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine("Eror : " + ex.Message); }
            finally { Connection.Close(); }
            return (RowAffected > 0);
        }
        public static bool DeleteLocalDrivingLicenseApplications(int LocalDrivingLicenseApplicationID)
        {
            int RowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = "DELETE FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";
            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            try
            {
                Connection.Open();
                RowAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine("Eror : " + ex.Message); }
            finally { Connection.Close(); }
            return (RowAffected > 0);
        }
        public static bool DoesAttendTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = " SELECT *  FROM LocalDrivingLicenseApplications INNER JOIN TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID WHERE (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID)  AND(TestAppointments.TestTypeID = @TestTypeID) ORDER BY TestAppointments.TestAppointmentID desc";
            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                Connection.Open();
                object resalt = command.ExecuteScalar();
                if (resalt != null)
                {
                    isFound = true;
                }
            }
            catch (Exception ex) { Console.WriteLine("Eror : " + ex.Message); }
            finally { Connection.Close(); }
            return isFound;
        }
        public static byte TotalTrialsPerTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            byte TotalTrialsPerTest = 0;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = " SELECT TotalTrialsPerTest = count)TestID(FROM LocalDrivingLicenseApplications INNER JOIN" +
                " TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN" +
                " Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID WHERE (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) " +
                "AND (TestAppointments.TestTypeID = @TestTypeID)";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && byte.TryParse(result.ToString(), out byte Trials))
                {
                    TotalTrialsPerTest = Trials;
                }
            }
            catch (Exception ex) { Console.WriteLine("Eror : " + ex.Message); }
            finally { connection.Close(); }
            return TotalTrialsPerTest;
        }
        public static bool IsThereAnActiveScheduledTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool Result = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = @" SELECT top 1 Found=1
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = 
TestAppointments.LocalDrivingLicenseApplicationID 
                            WHERE                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = 
@LocalDrivingLicenseApplicationID)
                            AND(TestAppointments.TestTypeID = @TestTypeID) and isLocked=0
                            ORDER BY TestAppointments.TestAppointmentID desc";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null)

                {
                    Result = true;
                }
            }
            catch (Exception ex) { Console.WriteLine("Eror : " + ex.Message); }
            finally { connection.Close(); }
            return Result;
        }
        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {


            bool Result = false;
            SqlConnection connection = new SqlConnection(clsConnectionString.ConnectionString);
            string query = @" SELECT top 1 TestResult
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                            ORDER BY TestAppointments.TestAppointmentID desc";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {

                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && bool.TryParse(result.ToString(), out bool returnedResult))
                {
                    Result = returnedResult;
                }
            }
            catch (Exception ex) { Console.WriteLine("Eror : " + ex.Message); }
            finally { connection.Close(); }
            return Result;
        }
    }
}
