
using DMS.DAL;
using System.Data;

namespace DMS.BL
{
    public class clsAdditionProcess
    {
        enum enMode { Add, Update }


        //Private Fields

        enMode _mode;



        //Propeties
        public int? ID { get; private set; }
        public string Title { get; set; }
        public string Number { get; set; }
        public string Details { get; set; }
        public DateTime CreatedDate { get; }
        public int ArchiveID { get; set; }



        //Constructors
        public clsAdditionProcess(string title, string number, string details, int archiveID)
        {
            _mode = enMode.Add;
            Title = title;
            Number = number;
            Details = details;
            ArchiveID = archiveID;
        }

        private clsAdditionProcess(int? iD, string title, string number, string details, DateTime createdDate, int archiveID)
        {
            _mode = enMode.Update;
            ID = iD;
            Title = title;
            Number = number;
            Details = details;
            CreatedDate = createdDate;
            ArchiveID = archiveID;
        }



        //Private methods for internal use
        private bool AddNewAdditionProcess()
        {
            this.ID = clsAdditionProcessData.AddNewAdditionProcess(this.Title, this.Number, this.Details, this.ArchiveID);
            return this.ID != null;
        }
        private bool UpdateAdditionProcess()
        {
            return clsAdditionProcessData.UpdateAdditionProcess(this.ID, this.Title, this.Number, this.Details, this.ArchiveID);
        }


        //Public methods
        public bool Save()
        {
            switch (_mode)
            {
                case enMode.Add:
                    if (AddNewAdditionProcess())
                    {
                        _mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return UpdateAdditionProcess();
            }

            return false;
        }

        public static clsAdditionProcess Find(int additionProcessID)
        {
            string title = default, number = default, details = default;
            DateTime createdDate = default;
            int archiveID = default;

            bool isFound = clsAdditionProcessData.GetAdditionProcessByID(additionProcessID, ref title, ref number, ref details, ref createdDate, ref archiveID);
            return isFound ? new clsAdditionProcess(additionProcessID, title, number, details, createdDate, archiveID) : null;
        }



        public static DataTable GetAdditionProcessesList(int archiveID)
        {
            return clsAdditionProcessData.GetAdditionProcessesList(archiveID);
        }

        public static DataTable GetAdditionProcessesList(string title, string number, int? year, int? month, int? day, int archiveID)
        {
            return clsAdditionProcessData.GetAdditionProcessesList(title, number, year, month, day, archiveID);
        }

        public static DataTable GetAdditionProcessesList(string titleOrNumber, int? departmentID)
        {
            return clsAdditionProcessData.GetAdditionProcessesList(titleOrNumber, departmentID);
        }



        public static bool DeleteAdditionProcessByID(int additionProcessID)
        {
            return clsAdditionProcessData.DeletetAdditionProcessByID(additionProcessID);
        }


        

        /// <returns>Returns the ID numbers of the added files in the same order as the names.</returns>
        public int[] AddFiles(string[] fileNames)
        {
            int[] filesIDNumbers = new int[fileNames.Length];
            clsFile file;
            FileInfo fileInfo;

            for(int i = 0; i < fileNames.Length; i++)
            {
                fileInfo = new FileInfo(fileNames[i]);
                file = new clsFile(Path.GetFileNameWithoutExtension(fileNames[i]), fileInfo.Extension, Convert.ToInt32(fileInfo.Length), Convert.ToInt32(this.ID));
                file.Save();
                filesIDNumbers[i] = (int)file.ID;
            }

            return filesIDNumbers;
        }


       


    }
}
