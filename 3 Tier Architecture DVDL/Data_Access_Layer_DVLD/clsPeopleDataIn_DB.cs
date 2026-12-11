using System;
using System.Data;
using System.Data.SqlClient;

namespace Data_Access_Layer_DVLD
{
    public class clsPeopleDataIn_DB
    {
        public static bool GetPeopleByID(int ID, ref string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName,
            ref DateTime DateOfBirth, ref string Gendor, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = "select  * from People Where PersonID = @PersonID ";
            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@PersonID", ID);

            try
            {
                Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;

                    int PersonID = (int)reader["PersonID"];
                    NationalNo = (string)reader["NationalNo"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    if (reader["ThirdName"] != DBNull.Value)
                    {
                        ThirdName = (string)reader["ThirdName"];
                    }
                    else
                        ImagePath = "NULL";
                    LastName = (string)reader["LastName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gendor = (string)reader["Gendor"];
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    if (reader["Email"] != DBNull.Value)
                    {
                        Email = (string)reader["Email"];
                    }
                    else
                        ImagePath = "NULL";
                    NationalityCountryID = (int)reader["NationalityCountryID"];
                    if (reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)reader["ImagePath"];
                    }
                    else
                        ImagePath = "NULL";
                }
                else
                    isFound = false;

            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { Connection.Close(); }
            return isFound;
        }
        public static bool GetPeopleByNationalNo(string NationalNo, ref int ID, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName,
                    ref DateTime DateOfBirth, ref string Gendor, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool isFound = false;

            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "select  * from People Where NationalNo = @NationalNo ";

            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                Connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;

                    ID = (int)reader["PersonID"];
                    NationalNo = (string)reader["NationalNo"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    if (reader["ThirdName"] != DBNull.Value)
                    {
                        ThirdName = (string)reader["ThirdName"];
                    }
                    else
                        ImagePath = "NULL";
                    LastName = (string)reader["LastName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gendor = (string)reader["Gendor"];
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    if (reader["Email"] != DBNull.Value)
                    {
                        Email = (string)reader["Email"];
                    }
                    else
                        ImagePath = "NULL";
                    NationalityCountryID = (int)reader["NationalityCountryID"];
                    if (reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)reader["ImagePath"];
                    }
                    else
                        ImagePath = "NULL";
                }
                else
                    isFound = false;

            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { Connection.Close(); }
            return isFound;
        }

     public static int AddNewPeople(string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName,
               DateTime DateOfBirth, string Gendor, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            int PersonID = -1;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "INSERT INTO People(NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,Gendor,Address,Phone,Email,NationalityCountryID,ImagePath)" +
                "VALUES(@NationalNo,@FirstName,@SecondName,@ThirdName,@LastName,@DateOfBirth,@Gendor,@Address,@Phone,@Email,@NationalityCountryID,@ImagePath )" +
                "select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            if (ThirdName != "")
            {
                command.Parameters.AddWithValue("@ThirdName", ThirdName);
            }
            else
            {
                command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);
            }
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            if (ImagePath != "")
            {
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            }
            else
            {
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);
            }
            try
            {
                Connection.Open();
                object resalt = command.ExecuteScalar();
                if (resalt != null && int.TryParse(resalt.ToString(), out int inserted))
                {
                    PersonID = inserted;
                }
            }
            catch (Exception ex) { Console.WriteLine("Eror : " + ex.Message); }
            finally { Connection.Close(); }

            return PersonID;
        }

        public static bool UpdatePeople(int ID, string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName,
            DateTime DateOfBirth, string Gendor, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            int RowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "UPDATE People SET NationalNo = @NationalNo , FirstName  = @FirstName,SecondName = @SecondName, ThirdName  = @ThirdName, LastName = @LastName,DateOfBirth = @DateOfBirth, " +
                "Gendor = @Gendor, Address = @Address,Phone = @Phone, Email = @Email,NationalityCountryID = @NationalityCountryID,ImagePath  = @ImagePath " +
                " WHERE PersonID = @PersonID";


            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@PersonID", ID);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            if (ThirdName != "")
            {
                command.Parameters.AddWithValue("@ThirdName", ThirdName);
            }
            else
            {
                command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);
            }
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            if (ImagePath != "")
            {
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            }
            else
            {
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);
            }
            try
            {
                Connection.Open();
                RowAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine("Eror : " + ex.Message); }
            finally { Connection.Close(); }
            return (RowAffected > 0);
        }

        public static bool DeletePeople(int ID)
        {
            int RowAffected = 0;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);
            string Query = "DELETE FROM People WHERE PersonID = @PersonID";
            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@PersonID", ID);
            try
            {
                Connection.Open();
                RowAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine("Eror : " + ex.Message); }
            finally { Connection.Close(); }
            return (RowAffected > 0);
        }

        public static DataTable GetAllPeople()
        {
            DataTable dataTable = new DataTable();
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "SELECT People.*, Countries.CountryName FROM People INNER JOIN Countries ON People.NationalityCountryID = Countries.CountryID";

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

        public static bool IsPeopleExist(int ID)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "select * From People Where PersonID = @PersonID ";

            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@PersonID", ID);
            try
            {
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { Connection.Close(); }
            return isFound;
        }
        public static bool IsPeopleExist(string NationalNo)
        {
            bool isFound = false;
            SqlConnection Connection = new SqlConnection(clsConnectionString.ConnectionString);

            string Query = "select * From People Where NationalNo = @NationalNo ";

            SqlCommand command = new SqlCommand(Query, Connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            try
            {
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message); }
            finally { Connection.Close(); }
            return isFound;
        }
    }
}