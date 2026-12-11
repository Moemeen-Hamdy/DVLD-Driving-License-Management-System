using System;
using System.IO;
using System.Windows.Forms;

namespace DVDL_Project.Class
{
    public class clsUtil
    {

        public static string GenerateGUID()
        {
            Guid guid = Guid.NewGuid();
            return guid.ToString();
        }
        public static bool CreateFolderIfNotExist(string FolderPath)
        {
            if (Directory.Exists(FolderPath))
            {
                return true;
            }
            else
                return false;
        }
        public static string ReplaceFikeNameWithGUID(string sourcefile)
        {
            string fileName = sourcefile;
            FileInfo field = new FileInfo(fileName);
            string extn = field.Extension;
            return GenerateGUID() + extn;
        }
        public static bool SaveImageToProjectFolder(ref string sourcefile)
        {
            string DestinationFolder = "E:\\DR MOHAMMED ABO_HADHOUD\\Programming Adviced\\Course 19\\DVDL Project\\DVLD Pepole Image\\";
            if (!CreateFolderIfNotExist(DestinationFolder))
            {
                return false;
            }
            string destinationFile = DestinationFolder + ReplaceFikeNameWithGUID(sourcefile);
            try
            {
                File.Copy(sourcefile, destinationFile, true);
            }
            catch (IOException iox) { MessageBox.Show(iox.Message, "Error"); return false; }
            sourcefile = destinationFile;
            return true;

        }
    }
}
