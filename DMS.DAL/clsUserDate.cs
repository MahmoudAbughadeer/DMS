using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Xml.Linq;

namespace DMS.DAL
{
    public class clsUserData
    {

        public static int? AddNewUser(string fullName, string userName, string password, byte permissions, int departmentID)
        {
            int? userID = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"INSERT INTO Users (FullName, Username, Password, Permissions, DepartmentID)
                                     VALUES (@FullName, @Username, @Password, @Permissions, @DepartmentID);
                                     SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", fullName);
                        command.Parameters.AddWithValue("@Username", userName);
                        command.Parameters.AddWithValue("@Password", password);
                        command.Parameters.AddWithValue("@Permissions", permissions);
                        command.Parameters.AddWithValue("@DepartmentID", departmentID);

                     
                        object result = command.ExecuteScalar();
                        if(result != null)
                            userID = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                userID = null;
                clsEventLogger.LogError(ex.ToString());
            }

            return userID;
        }

        public static bool UpdateUser(int? userID, string fullName, string userName, string password, byte permissions, int departmentID)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"UPDATE Users
                                     SET
                                     FullName= @FullName,
                                     Username= @Username,
                                     Password= @Password,
                                     Permissions= @Permissions,
                                     DepartmentID=@DepartmentID
                                     WHERE ID = @ID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", userID);
                        command.Parameters.AddWithValue("@FullName", fullName);
                        command.Parameters.AddWithValue("@Username", userName);
                        command.Parameters.AddWithValue("@Password", password);
                        command.Parameters.AddWithValue("@Permissions", permissions);
                        command.Parameters.AddWithValue("@DepartmentID", departmentID);

                        affectedRows = command.ExecuteNonQuery();
                    }
                }
            }
            catch(Exception ex)
            {
                affectedRows = 0;
                clsEventLogger.LogError(ex.ToString());
            }

            return affectedRows > 0;
        }

        public static bool GetUserByID(int id, ref string fullName, ref string userName, ref byte permissions,
            ref DateTime createdDate, ref int departmentID)
        {
            bool isUserFound = false;
            
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = @"Select *
                                     FROM Users
                                     WHERE ID = @UserID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", id);
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {        
                            fullName = Convert.ToString(reader["FullName"]);
                            userName = Convert.ToString(reader["Username"]);
                            permissions = Convert.ToByte(reader["Permissions"]);
                            createdDate = Convert.ToDateTime(reader["CreatedDate"]);
                            departmentID = Convert.ToInt32(reader["DepartmentID"]);
                            isUserFound = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                isUserFound = false;
                clsEventLogger.LogError(ex.ToString());
            }


            return isUserFound;
        }

        public static DataTable GetUsersList()
        {
            DataTable table = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = @"SELECT U.ID, U.FullName, U.Username,
                                     PrmissionAsText = CASE 
                                     WHEN U.Permissions = 1 THEN 'Manager'
                                     WHEN U.Permissions = 2 THEN 'User'
                                     WHEN U.Permissions = 3 THEN 'Reader' END,
                                     DepartmentName = D.Name, U.CreatedDate 
                                     FROM Users U
                                     JOIN Departments D ON U.DepartmentID = D.ID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        SqlDataReader reader = command.ExecuteReader();
                        table.Load(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex.ToString());
            }

            return table;
        }

        public static bool DeleteUserByID(int userID)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = @"DELETE FROM Users WHERE ID = @UserID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);
                        affectedRows = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex.ToString());
            }

            return affectedRows > 0;
        }

        public static bool IsPasswordCorrect(int userID, string password)
        {
            bool isPasswordCorrect = false;
          
            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = "SELECT CAST(CASE WHEN EXISTS(SELECT ID FROM Users WHERE ID = @UserID AND Password = @Password) THEN 1 ELSE 0 END AS BIT);";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);
                        command.Parameters.AddWithValue("@Password", password);
                        object result = command.ExecuteScalar();
                        if (result != null)
                            isPasswordCorrect = (bool)result;
                    }
                }
            }
            catch (Exception ex)
            {
                isPasswordCorrect = false;
                clsEventLogger.LogError(ex.ToString());
            }

            return isPasswordCorrect;
        }

        public static bool GetUserByUsernameAndPassword(ref int userID, ref string fullName, string userName, string password, ref byte permissions,
          ref DateTime createdDate, ref int departmentID)
        {
            bool isUserFound = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = @"Select *
                                     FROM Users
                                     WHERE Username = @Username AND Password = @Password;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", userName);
                        command.Parameters.AddWithValue("@Password", password);
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            userID = Convert.ToInt32(reader["ID"]);
                            fullName = Convert.ToString(reader["FullName"]);
                            permissions = Convert.ToByte(reader["Permissions"]);
                            createdDate = Convert.ToDateTime(reader["CreatedDate"]);
                            departmentID = Convert.ToInt32(reader["DepartmentID"]);
                            isUserFound = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                isUserFound = false;
                clsEventLogger.LogError(ex.ToString());
            }


            return isUserFound;
        }

        public static bool IsUserExists(string username)
        {
            bool isUsersExists = false;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = "SELECT CAST(CASE WHEN EXISTS(SELECT ID FROM Users WHERE Username = @Username) THEN 1 ELSE 0 END AS BIT);";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        object result = command.ExecuteScalar();
                        if (result != null)
                            isUsersExists = (bool)result;
                    }
                }
            }
            catch (Exception ex)
            {
                isUsersExists = false;
                clsEventLogger.LogError(ex.ToString());
            }

            return isUsersExists;
        }
    
        public static int GetTotalUsersCount()
        {
            int totalCounts = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"SELECT COUNT(ID) FROM Users;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        object result = command.ExecuteScalar();
                        if (result != null)
                            totalCounts = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                totalCounts = 0;
                clsEventLogger.LogError(ex.ToString());
            }

            return totalCounts;
        }

    }
}
