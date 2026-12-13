using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Xml.Linq;

namespace DMS.DAL
{
    public class clsDepartmentData
    {

        public static int? AddNewDepartment(string name, string description)
        {
            int? departmentID = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"INSERT INTO Departments (Name, Description)  VALUES (@Name, @Description);
                             SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Description", description ?? (object)DBNull.Value);
                     
                        object result = command.ExecuteScalar();
                        if(result != null)
                            departmentID = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                departmentID = null;
                clsEventLogger.LogError(ex.ToString());
            }

            return departmentID;
        }

        public static bool UpdateDepartment(int? departmentID, string name, string description)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"UPDATE Departments
                                     SET Name= @Name,
                                     Description=@Description
                                     WHERE ID = @DepartmentID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Description", description ?? (object)DBNull.Value);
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

        public static bool GetDepartmentByID(int departmentID, ref string name, ref string description, ref DateTime createdDate)
        {
            bool isArchiveFound = false;
            
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = "Select * FROM Departments WHERE ID = @DepartmentID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@DepartmentID", departmentID);
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {        
                            name = Convert.ToString(reader["Name"]);
                            description = Convert.ToString(reader["Description"]);
                            createdDate = Convert.ToDateTime(reader["CreatedDate"]);
                            isArchiveFound = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                isArchiveFound = false;
                clsEventLogger.LogError(ex.ToString());
            }


            return isArchiveFound;
        }

        public static DataTable GetDepartmentsList()
        {
            DataTable table = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Departments;";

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

        public static bool DeletetDepartmentByID(int departmentID)
        {
            int affectedRows = 0;


            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = @"DELETE FROM Departments WHERE ID = @DepartmentID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@DepartmentID", departmentID);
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

        public static int GetTotalDepartmentsCount()
        {
            int totalCounts = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"SELECT COUNT(ID) FROM Departments;";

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
