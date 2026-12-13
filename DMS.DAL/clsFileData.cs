using System;
using Microsoft.Data.SqlClient;
using System.Data;


namespace DMS.DAL
{
    public class clsFileData
    {

        public static int? AddNewFile(string name, string extension, int size, int additionProcessID)
        {
            int? fileID = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"INSERT INTO Files 
                                     VALUES (@Name, @Extension, @Size, @AdditionProcessID);
                                     SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", name);
                        command.Parameters.AddWithValue("@Extension", extension);
                        command.Parameters.AddWithValue("@Size", size);
                        command.Parameters.AddWithValue("@AdditionProcessID", additionProcessID);

                        object result = command.ExecuteScalar();
                        if (result != null)
                            fileID = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                fileID = null;
                clsEventLogger.LogError(ex.ToString());
            }

            return fileID;
        }

        public static bool GetFileByID(int? fileID, ref string name, ref string extension, ref int size, ref int additionProcessID)
        {
            bool isArchiveFound = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = "Select * FROM Files WHERE ID = @FileID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FileID", fileID);
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            name = Convert.ToString(reader["Name"]);
                            extension = Convert.ToString(reader["Extension"]);
                            size = Convert.ToInt32(reader["size"]);
                            additionProcessID = Convert.ToInt32(reader["AdditionProcessID"]);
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

        public static DataTable GetFilesList()
        {
            DataTable table = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Files;";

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

        public static DataTable GetFilesList(int additionProcessID)
        {
            DataTable table = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = @"SELECT ID, Name, Extension
                                     FROM Files
                                     WHERE AdditionProcessID = @AdditionProcessID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@AdditionProcessID", additionProcessID);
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


        public static bool DeleteFileByID(int fileID)
        {
            int affectedRows = 0;


            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = @"DELETE FROM Files WHERE ID = @FileID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FileID", fileID);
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

        public static int GetTotalFilesCount()
        {
            int totalCounts = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"SELECT COUNT(ID) FROM Files;";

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

        public static float GetTotalFilesSizeInMB()
        {
            float totalFilesSize = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"SELECT ROUND(CAST(SUM(Files.Size) AS FLOAT) / (1024 * 1024), 2) AS TotalSizeInGB
                                     FROM  Files;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        object result = command.ExecuteScalar();
                        if (result != null)
                            totalFilesSize = Convert.ToSingle(result);
                    }
                }
            }
            catch (Exception ex)
            {
                totalFilesSize = 0;
                clsEventLogger.LogError(ex.ToString());
            }

            return totalFilesSize;
        }



    }
}
