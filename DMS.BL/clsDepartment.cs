
using DMS.DAL;
using System.Data;
using System.Net;
using System.Security.Policy;

namespace DMS.BL
{
    public class clsDepartment
    {
        //Enums
        enum enMode { Add, Update}

        //Private Fields

        enMode _mode;


        //Propeties
        public int? ID { get; private set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; }


        //Constructors
        public clsDepartment(string name, string description)
        {
            _mode = enMode.Add;
            Name = name;
            Description = description;
        }

        private clsDepartment(int iD, string name, string description, DateTime createdDateTime)
        {
            _mode = enMode.Update;
            ID = iD;
            Name = name;
            Description = description;
            CreatedDate = createdDateTime;
        }

        //Private methods for internal use
        private bool AddNewDepartment()
        {
            this.ID = clsDepartmentData.AddNewDepartment(this.Name, this.Description); 

            return this.ID != null;
        }
        private bool UpdateDepartment()
        {
            return clsDepartmentData.UpdateDepartment(this.ID, this.Name, this.Description);
        }


        //Public methods
        public bool Save()
        {
            switch (_mode)
            {
                case enMode.Add:
                    if (AddNewDepartment())
                    {
                        _mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return UpdateDepartment();         
            }

            return false;
        }

        public static clsDepartment Find(int departmentID)
        {
            string name = null, description = null;
            DateTime createdDateTime = DateTime.Now;

            bool isFound = clsDepartmentData.GetDepartmentByID(departmentID, ref name, ref description, ref createdDateTime);
            return isFound? new clsDepartment(departmentID, name, description, createdDateTime) : null;
        }

        public static DataTable GetDepartmentsList()
        {
            return clsDepartmentData.GetDepartmentsList();
        }

        public static bool DeleteDepartmentByID(int departmentID)
        {
            return clsDepartmentData.DeletetDepartmentByID(departmentID);
        }

        public static int GetTotalDepartmentsCount()
        {
            return clsDepartmentData.GetTotalDepartmentsCount();
        }

    }


}
