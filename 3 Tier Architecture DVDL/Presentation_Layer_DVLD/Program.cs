using Business_Layer_DVLD;
using System;
using System.Data;

namespace Presentation_Layer_DVLD
{
    internal class Program
    {
        static void Test(string UserName, string Password)
        {
            clsUsers users = clsUsers.FindByUserNamePassword(UserName,Password);
            if (users != null)
            {
                Console.WriteLine(users.UserID);
                Console.WriteLine(users.PersonID);
                Console.WriteLine(users.peopleInfo.FullName);
                Console.WriteLine(users.UserName);
                Console.WriteLine(users.IsActive);


            }
        }
        static void TestSave(int UserID)
        {
            clsUsers users = clsUsers.Find(UserID);
            users.PersonID = 1033;
            users.UserName = "U4";
            users.Password = "12";
            users.IsActive = false;
            if (users.Save())
            {
                Console.WriteLine("Yes");

              
            }
            else
                Console.WriteLine("no");
        }
        static void TestDelete(int UserID , string UserName)
        {
            if (clsUsers.IsUserExistForPersonID(UserID))
            {
                Console.WriteLine("Yes");


            }
            else
                Console.WriteLine("no");
        }
        static void Country()
        {
            DataTable dt = new DataTable();
            dt = clsApplicationType.GetAllApplicationType();
            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine(row[0] + "\t" + row[1]);
            }
        }
        static void Main(string[] args)
        {
            //Test("User1", "0465");
            //TestSave(1024);
            //TestDelete(19, "User");
            Country(); 
        }
    }
}
