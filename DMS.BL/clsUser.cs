
using System;
using System.Data;
using DMS.DAL;

namespace DMS.BL
{
    public class clsUser
    {
        //Enums
        enum enMode { Add, Update}
        public enum enPermissions { Non = 0, Manager, User, Reader }


        //Private Fields

        enMode _mode;
        string _Password;
        int _departmentID;



        //Propeties
        public int? ID { get; private set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Password { set => _Password = value; }
        public enPermissions Permissions { get; set; }
        public DateTime CreatedDate { get; }
        public int DepartmentID
        { 
            get => _departmentID;
            set
            {
                if(_departmentID != value)
                {
                    _departmentID = value;
                    DepartemntInof = clsDepartment.Find(_departmentID);
                }
            }
        }

        //Composition
        public clsDepartment DepartemntInof { get; private set; }


        //Constructors

        public clsUser(string fullName, string userName, string password, enPermissions permissions, int departmentID)
        {
            _mode = enMode.Add;
            FullName = fullName;
            UserName = userName;
            Password = password;
            Permissions = permissions;
            DepartmentID = departmentID;
        }

        private clsUser(int? iD, string fullName, string userName, enPermissions permissions, DateTime createdDate, int departmentID)
        {
            _mode = enMode.Update;
            ID = iD;
            FullName = fullName;
            UserName = userName;
            Permissions = permissions;
            CreatedDate = createdDate;
            DepartmentID = departmentID;
        }




        //Private methods for internal use
        private bool AddNewUser()
        {
            this.ID = clsUserData.AddNewUser(this.FullName, this.UserName, _Password, (byte)this.Permissions, this.DepartmentID);
            return this.ID != null;
        }

        private bool UpdateUsers()
        {
            return clsUserData.UpdateUser(this.ID, this.FullName, this.UserName, _Password, (byte)this.Permissions, this.DepartmentID);
        }


        //Public methods
        public bool Save()
        {
            switch (_mode)
            {
                case enMode.Add:
                    if (AddNewUser())
                    {
                        _mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return UpdateUsers();         
            }

            return false;
        }

        public static clsUser Find(int userID)
        {
            string fullName = null, userName = null;
            byte permissions = default;
            int departmentID = default;
            DateTime createdDate = default;

            bool isFound = clsUserData.GetUserByID(userID, ref fullName, ref userName, ref permissions, ref createdDate,ref departmentID);
            return isFound? new clsUser(userID, fullName, userName, (enPermissions)permissions, createdDate, departmentID) : null;
        }

        public static clsUser FindByUsernameAndPassword(string username, string password)
        {
            int userID = default;
            string fullName = null;
            byte permissions = default;
            int departmentID = default;
            DateTime createdDate = default;

            bool isFound = clsUserData.GetUserByUsernameAndPassword(ref userID, ref fullName, username, password, ref permissions, ref createdDate, ref departmentID);
            return isFound ? new clsUser(userID, fullName, username, (enPermissions)permissions, createdDate, departmentID) : null;
        }


        public static DataTable GetUsersList() => clsUserData.GetUsersList();

        public static bool DeleteUserByID(int userID) => clsUserData.DeleteUserByID(userID);


        public static bool IsPasswordCorrect(int userID, string password) => clsUserData.IsPasswordCorrect(userID, password);

        public static bool IsUserExists(string username) => clsUserData.IsUserExists(username);
    
        public static int GetTotalUsersCount()
        {
            return clsUserData.GetTotalUsersCount();
        }

    }


}
