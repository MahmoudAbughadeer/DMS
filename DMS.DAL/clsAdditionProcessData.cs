using Microsoft.Data.SqlClient;
using System.Data;


namespace DMS.DAL
{
    public class clsAdditionProcessData
    {

        public static int? AddNewAdditionProcess(string title, string number, string details, int archiveID)
        {
            int? additionProcessID = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"INSERT INTO AdditionProcesses (Title, Number, Details, ArchiveID)
                                     VALUES (@Title, @Number, @Details, @ArchiveID);
                                     SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Title", title);
                        command.Parameters.AddWithValue("@Number", number ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Details", details ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@ArchiveID", archiveID);

                        object result = command.ExecuteScalar();
                        if (result != null)
                            additionProcessID = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                additionProcessID = null;
                clsEventLogger.LogError(ex.ToString());
            }

            return additionProcessID;
        }
      
        public static bool UpdateAdditionProcess(int? additionProcessID, string title, string number, string details, int archiveID)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"UPDATE AdditionProcesses
                                     SET Title = @Title,
                                     Number = @Number,
                                     Details = @Details,
                                     ArchiveID = @ArchiveID
                                     WHERE ID = @ID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Title", title);
                        command.Parameters.AddWithValue("@Number", number ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Details", details ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@ArchiveID", archiveID);
                        command.Parameters.AddWithValue("@ID", additionProcessID);
                        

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

        public static bool GetAdditionProcessByID(int? iD, ref string title, ref string number,
            ref string details, ref DateTime createdDate, ref int archiveID)
        {
            bool isArchiveFound = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = "Select * FROM AdditionProcesses WHERE ID = @AdditionProcessID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@AdditionProcessID", iD);
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            title = Convert.ToString(reader["Title"]);
                            number = Convert.ToString(reader["Number"]);
                            details = Convert.ToString(reader["Details"]);
                            createdDate = Convert.ToDateTime(reader["CreatedDate"]);
                            archiveID = Convert.ToInt32(reader["ArchiveID"]);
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



        public static DataTable GetAdditionProcessesList(string title, string number, int? year, int? month, int? day, int archiveID)
        {
            DataTable table = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = @"SELECT 
                                           ap.ID, 
                                           ap.Title,
                                           ap.Number,
                                           ap.Details, 
                                           ap.CreatedDate,
                                           a.Title AS Archive,
                                           d.Name AS Department
                                       FROM AdditionProcesses AS ap
                                       JOIN Archive AS a
                                       ON ap.ArchiveID = a.ID
                                       JOIN Departments AS d
                                       ON a.DepartmentID = d.ID    
                                      WHERE
                                         (@Title IS NULL OR ap.Title LIKE '%' + @Title + '%')
                                         AND (@Number IS NULL OR ap.Number LIKE '%' + @Number + '%')
                                         AND (@Year IS NULL OR YEAR(ap.CreatedDate) = @Year)
                                         AND (@Month IS NULL OR MONTH(ap.CreatedDate) = @Month)
                                         AND (@Day IS NULL OR DAY(ap.CreatedDate) = @Day)
                                         AND ap.ArchiveID = @ArchiveID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Title", (object)title ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Number", (object)number ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Year", (object)year ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Month", (object)month ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Day", (object)day ?? DBNull.Value);
                        command.Parameters.AddWithValue("@ArchiveID", archiveID);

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

        public static DataTable GetAdditionProcessesList(string titleOrNumber, int? departmentID)
        {
            DataTable table = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = @"SELECT 
                                           ap.ID, 
                                           ap.Title,
                                           ap.Number,
                                           ap.Details, 
                                           ap.CreatedDate,
                                           a.Title AS Archive,
                                           d.Name AS Department
                                      FROM AdditionProcesses AS ap
                                      JOIN Archive AS a
                                      ON ap.ArchiveID = a.ID
                                      JOIN Departments AS d
                                      ON a.DepartmentID = d.ID
                                      WHERE(ap.Title LIKE '%' + @Title + '%' OR ap.Number LIKE '%' + @Number + '%')
                                      AND(@DepartmentID IS NULL OR ap.ArchiveID IN((SELECT ID FROM Archive
                                      WHERE DepartmentID = @DepartmentID)));";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Title", (object)titleOrNumber ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Number", (object)titleOrNumber ?? DBNull.Value);
                        command.Parameters.AddWithValue("@DepartmentID", (object)departmentID?? DBNull.Value);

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


        public static DataTable GetAdditionProcessesList(int archiveID)
        {
            DataTable table = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = @"SELECT 
                                           ap.ID, 
                                           ap.Title,
                                           ap.Number,
                                           ap.Details, 
                                           ap.CreatedDate,
                                           a.Title AS Archive,
                                           d.Name AS Department
                                      FROM AdditionProcesses AS ap
                                      JOIN Archive AS a
                                      ON ap.ArchiveID = a.ID
                                      JOIN Departments AS d
                                      ON a.DepartmentID = d.ID
                                      WHERE 
                                          ap.ArchiveID = @ArchiveID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ArchiveID", archiveID);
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


        public static bool DeletetAdditionProcessByID(int additionProcessID)
        {
            int affectedRows = 0;


            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();
                    string query = @"DELETE FROM AdditionProcesses WHERE ID = @AdditionProcessID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@AdditionProcessID", additionProcessID);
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

    }
}
