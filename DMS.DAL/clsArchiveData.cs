using System.Data;
using Microsoft.Data.SqlClient;

namespace DMS.DAL
{
    public class clsArchiveData
    {

        public static int? AddNewArchive(string title, string description, byte Color, int departmentID)
        {
            int? archiveID = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"INSERT INTO Archive (Title, Description, Color, DepartmentID)  VALUES (@Title, @Description, @Color, @DepartmentID);
                             SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Title", title);
                        command.Parameters.AddWithValue("@Description", description ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Color", Color);
                        command.Parameters.AddWithValue("@DepartmentID", departmentID);

                        object result = command.ExecuteScalar();
                        if (result != null)
                            archiveID = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                archiveID = null;
                clsEventLogger.LogError(ex.ToString());
            }

            return archiveID;
        }

        public static bool UpdateArchive(int? archiveID, string title, string description, byte color)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"UPDATE Archive
                                     SET Title= @Title,
                                     Description=@Description,
                                     Color = @Color
                                     WHERE ID = @ArchiveID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Title", title);
                        command.Parameters.AddWithValue("@Description", description ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Color", color);
                        command.Parameters.AddWithValue("@ArchiveID", archiveID);

                        affectedRows = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                affectedRows = 0;
                clsEventLogger.LogError(ex.ToString());
            }

            return affectedRows > 0;
        }

        public static bool GetArchiveByID(int archiveID, ref string title, ref string description, ref DateTime createdDate, ref byte color, ref int departmentID)
        {
            bool isArchiveFound = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = "Select * FROM Archive WHERE ID = @ArchiveID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ArchiveID", archiveID);
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            title = Convert.ToString(reader["Title"]);
                            description = Convert.ToString(reader["Description"]);
                            createdDate = Convert.ToDateTime(reader["CreatedDate"]);
                            color = Convert.ToByte(reader["Color"]);
                            departmentID = Convert.ToInt32(reader["DepartmentID"]);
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

        public static DataTable GetArchiveList(int departmentID)
        {
            DataTable table = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Archive WHERE DepartmentID = @DepartmentID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@DepartmentID", departmentID);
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

        
        public static bool DeletetArchiveByID(int archiveID)
        {
            int affectedRows = 0;


            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = @"DELETE FROM Archive WHERE ID = @ArchiveID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ArchiveID", archiveID);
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

        public static int GetTotalArchivesCount()
        {
            int totalCounts = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"SELECT COUNT(ID) FROM Archive;";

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
