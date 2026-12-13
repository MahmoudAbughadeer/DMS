using DMS.DAL;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.BL
{
    public class clsArchive
    {
        enum enMode { Add, Update }
        public enum enColor : byte {Non = 0, Red, Blue, Yellow}

        //Private Fields

        enMode _mode;
        int _departmentID;
      
        //Propeties
        public int? ID { get; private set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; }
        public enColor Color { get; set; }
        public int DepartmentID
        {
            get => _departmentID;
            set
            {
                if(_departmentID != value)
                {
                    _departmentID = value;
                    _departmentInfo = clsDepartment.Find(_departmentID);
                }
            }
        }

        public clsDepartment DepartmentInfo { get => _departmentInfo; }


        //Composition
        clsDepartment _departmentInfo = null;



        //Constructors

        public clsArchive(string title, string description, enColor color , int departmentID)
        {
            _mode = enMode.Add;
            Title = title;
            Description = description;
            Color = color;
            DepartmentID = departmentID;
        }

        private clsArchive(int? iD, string title, string description, DateTime createdDate, enColor color, int departmentID)
        {
            _mode = enMode.Update;
            ID = iD;
            Title = title;
            Description = description;
            CreatedDate = createdDate;
            Color = color;
            DepartmentID = departmentID;
        }




        //Private methods for internal use
        private bool AddNewArchive()
        {
            this.ID = clsArchiveData.AddNewArchive(this.Title, this.Description, Convert.ToByte(this.Color), this.DepartmentID);
            return this.ID != null;
        }
        private bool UpdateArchive()
        {
            return clsArchiveData.UpdateArchive(this.ID, this.Title, this.Description, Convert.ToByte(this.Color));
        }


        //Public methods
        public bool Save()
        {
            switch (_mode)
            {
                case enMode.Add:
                    if (AddNewArchive())
                    {
                        _mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return UpdateArchive();
            }

            return false;
        }

        public static clsArchive Find(int archiveID)
        {
            string title = null, description = null;
            DateTime createdDateTime = DateTime.Now;
            int departmentID = default;
            byte color = default;

            bool isFound = clsArchiveData.GetArchiveByID(archiveID, ref title, ref description, ref createdDateTime, ref color, ref departmentID);
            return isFound ? new clsArchive(archiveID, title, description, createdDateTime, (enColor)color, departmentID) : null;
        }

        public static DataTable GetArchiveList(int departmentID)
        {
            return clsArchiveData.GetArchiveList(departmentID);
        }

        public static bool DeleteArchiveByID(int archiveID)
        {
            return clsArchiveData.DeletetArchiveByID(archiveID);
        }

        public static int GetTotalArchivesCount()
        {
            return clsArchiveData.GetTotalArchivesCount();
        }


    }
}
