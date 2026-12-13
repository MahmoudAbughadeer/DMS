using DMS.DAL;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.BL
{
    public class clsFile
    {
        enum enMode { Add, Update }


        //Private Fields

        enMode _mode;


        //Propeties
        public int? ID { get; private set; }
        public string Name { get; set; }
        public string Extension { get; set; }
        public int Size { get; set; }
        public int AdditionProcessID { get; set; }



        //Constructors

        public clsFile(string name, string extension, int size, int additionProcessID)
        {
            Name = name;
            Extension = extension;
            Size = size;
            AdditionProcessID = additionProcessID;
        }

        private clsFile(int? iD, string name, string extension, int size, int additionProcessID)
        {
            ID = iD;
            Name = name;
            Extension = extension;
            Size = size;
            AdditionProcessID = additionProcessID;
        }



        //Private methods for internal use
        private bool AddNewFile()
        {
            this.ID = clsFileData.AddNewFile(this.Name, this.Extension, this.Size, this.AdditionProcessID);
            return this.ID != null;
        }



        //Public methods
        public bool Save()
        {
            switch (_mode)
            {
                case enMode.Add:
                    if (AddNewFile())
                    {
                        _mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
            }

            return false;
        }

        public static clsFile Find(int fileID)
        {
            string name = default, extension = default;
            int size = default, additionProcessID = default;

            bool isFound = clsFileData.GetFileByID(fileID, ref name, ref extension, ref size, ref additionProcessID);
            return isFound ? new clsFile(fileID, name, extension, size, additionProcessID) : null;
        }

        public static DataTable GetFilesList()
        {
            return clsFileData.GetFilesList();
        }

        public static DataTable GetFilesList(int additionProcessID)
        {
            return clsFileData.GetFilesList(additionProcessID);
        }

        public static bool DeleteFileByID(int archiveID)
        {
            return clsFileData.DeleteFileByID(archiveID);
        }

        public static int GetTotalFilesCount()
        {
            return clsFileData.GetTotalFilesCount();
        }

        public static float GetTotalFilesSizeInMB()
        {
            return clsFileData.GetTotalFilesSizeInMB();
        }

    }
}
