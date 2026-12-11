using DVDL_Project.Applications;
using DVDL_Project.Applications.Local_Driving_License_Applications;
using DVDL_Project.Applications.Local_Driving_License_Applications.Driver_Licenses_Histroy;
using DVDL_Project.Applications.Renew_Driviing_License;
using DVDL_Project.Applications.Schedule_Test;
using DVDL_Project.Applications.Test_Tyep;
using DVDL_Project.Drivers;
using DVDL_Project.Pepole;
using DVDL_Project.Users;
using System;
using System.Windows.Forms;

namespace DVDL_Project
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //Application.Run(new frm_Add_User ());

            //Application.Run(new frmStart_Screen());

            Application.Run(new frm_Login_Screen());


        }
    }
}
