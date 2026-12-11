using System;
using System.Data;
using System.Data.SqlClient;

namespace Data_Access_Layer_DVLD
{
    public class clsUserDataIn_DB
    {
        public static bool GetUserByID(int UserID, ref int PersonID, ref string UserName, ref string Password, ref bool IsActive)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = "Select * from Users Where UserID = @UserID ";
            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;

                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];

                }
                else
                    isFound = false;

            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { Connection.Close(); }
            return isFound;
        }
        public static bool GetUserByPersonID(int PersonID, ref int UserID, ref string UserName, ref string Password, ref bool IsActive)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = "Select * from Users Where PersonID = @PersonID ";
            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;

                    UserID = (int)reader["UserID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];

                }
                else
                    isFound = false;

            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { Connection.Close(); }
            return isFound;
        }
        public static bool GetUserByUserNameAndPassword(string UserName, string Password,ref int UserID, ref int PersonID,  ref bool IsActive)
        {
            bool isFound = false;

            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "Select * from Users Where UserName =@UserName And Password =@Password";

            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);

            try
            {
                Connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    UserName = (string)reader["UserName"];
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
                }
                else
                    isFound = false;
            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { Connection.Close(); }
            return isFound;
        }
        public static bool GetUserByUserName(string UserName, ref int UserID, ref int PersonID, ref string Password, ref bool IsActive)
        {
            bool isFound = false;

            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "Select * from Users Where UserName = @UserName";

            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                Connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    UserName = (string)reader["UserName"];
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
                }
                else
                    isFound = false;
            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { Connection.Close(); }
            return isFound;
        }

        public static int AddNewUser(int PersonID, string UserName, string Password, bool IsActive)
        {
            int ID = -1;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "INSERT INTO Users(PersonID,UserName,Password,IsActive)" +
                "VALUES(@PersonID,@UserName,@Password,@IsActive )" +
                "select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);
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

        public static bool UpdateUser(int UserID, int PersonID, string UserName, string Password, bool IsActive)
        {
            int RowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "UPDATE Users SET PersonID = @PersonID , UserName  = @UserName,Password = @Password, IsActive  = @IsActive" +
                " WHERE UserID = @UserID";


            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                Connection.Open();
                RowAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine("Eror : " + ex.Message); }
            finally { Connection.Close(); }
            return (RowAffected > 0);
        }

        public static bool DeleteUser(int UserID)
        {
            int RowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = "DELETE FROM Users WHERE UserID = @UserID";
            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                Connection.Open();
                RowAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine("Eror : " + ex.Message); }
            finally { Connection.Close(); }
            return (RowAffected > 0);
        }

        public static DataTable GetAllUsers()
        {
            DataTable dataTable = new DataTable();
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "SELECT Users.UserID, Users.UserName, Concat_ws(' ',People.FirstName,People.SecondName,People.ThirdName,People.LastName)as FullName" +
                " ,Users.IsActive FROM Users INNER JOIN People ON Users.PersonID = People.PersonID";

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

        public static bool IsUserExist(int UserID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "select * From Users Where UserID = @UserID ";

            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { Connection.Close(); }
            return isFound;
        }
        public static bool IsUserExist(string UserName)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "select * From Users Where UserName = @UserName ";

            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            try
            {
                Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { Connection.Close(); }
            return isFound;
        }
        public static bool IsUserExistForPersonID(int PersonID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "select * From Users Where PersonID = @PersonID ";

            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { Connection.Close(); }
            return isFound;
        }

    }
}
