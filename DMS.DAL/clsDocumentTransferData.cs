using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.DAL
{
    public class clsDocumentTransferData
    {
        public static int? AddNewTransfer(
            int additionalProcessID,
            int fromDepartmentID,
            int toDepartmentID,
            int sentBy,
            string Note)
        {
            int? transferID = null;

            try
            {
                using (SqlConnection connection =
                    new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO DocumentTransfers
                        (
                            AdditionalProcessID,
                            FromDepartmentID,
                            ToDepartmentID,
                            SentBy,
                            Note
                        )
                        VALUES
                        (
                            @AdditionalProcessID,
                            @FromDepartmentID,
                            @ToDepartmentID,
                            @SentBy,
                            @Note
                        );

                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@AdditionalProcessID", additionalProcessID);

                        command.Parameters.AddWithValue(
                            "@FromDepartmentID", fromDepartmentID);

                        command.Parameters.AddWithValue(
                            "@ToDepartmentID", toDepartmentID);

                        command.Parameters.AddWithValue(
                            "@SentBy", sentBy);


                        command.Parameters.AddWithValue(
                            "@Note", (object)Note?? DBNull.Value);

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                            transferID = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                transferID = null;
                clsEventLogger.LogError(ex.ToString());
            }

            return transferID;
        }


        public static DataTable GetIncomingTransfers(int departmentID)
        {
            DataTable table = new DataTable();

            try
            {
                using (SqlConnection connection =
                    new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            dt.TransferID,
                            dt.AdditionalProcessID,
                            ap.Title AS Title,
                            d1.Name AS [From],
                            d2.Name AS [To],
                            u.Username AS Sender,
                            dt.SentAt AS [Sent Date],
                            dt.Note
                        FROM DocumentTransfers DT
                        JOIN Departments AS d1
                        ON dt.FromDepartmentID = d1.ID
                        JOIN Departments AS d2
                        ON dt.ToDepartmentID = d2.ID
                        JOIN Users AS u
                        ON u.ID = dt.SentBy
                        JOIN AdditionProcesses AS ap
                        ON ap.ID = dt.AdditionalProcessID
                        WHERE DT.ToDepartmentID = @DepartmentID
                        ORDER BY DT.SentAt DESC;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@DepartmentID", departmentID);

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            table.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex.ToString());
            }

            return table;
        }


        public static DataTable GetOutgoingTransfers(int departmentID)
        {
            DataTable table = new DataTable();

            try
            {
                using (SqlConnection connection =
                    new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            dt.TransferID,
                            dt.AdditionalProcessID,
                            ap.Title AS Title,
                            d1.Name AS [From],
                            d2.Name AS [To],
                            u.Username AS Sender,
                            dt.SentAt AS [Sent Date],
                            dt.Note
                        FROM DocumentTransfers AS dt
                        JOIN Departments AS d1
                        ON dt.FromDepartmentID = d1.ID
                        JOIN Departments AS d2
                        ON dt.ToDepartmentID = d2.ID
                        JOIN Users AS u
                        ON u.ID = dt.SentBy
                        JOIN AdditionProcesses AS ap
                        ON ap.ID = dt.AdditionalProcessID
                        WHERE FromDepartmentID = @DepartmentID
                        ORDER BY SentAt DESC;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@DepartmentID", departmentID);

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            table.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex.ToString());
            }

            return table;
        }


        public static bool MarkAsViewed(
            int transferID,
            int userID,
            int departmentID)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection =
                    new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO DocumentTransferViews
                        (
                            TransferID,
                            UserID
                        )
                        SELECT
                            @TransferID,
                            @UserID

                        WHERE EXISTS
                        (
                            SELECT 1
                            FROM DocumentTransfers
                            WHERE TransferID = @TransferID
                              AND ToDepartmentID = @DepartmentID
                        )

                        AND NOT EXISTS
                        (
                            SELECT 1
                            FROM DocumentTransferViews
                                WITH (UPDLOCK, HOLDLOCK)
                            WHERE TransferID = @TransferID
                              AND UserID = @UserID
                        );";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@TransferID", transferID);

                        command.Parameters.AddWithValue(
                            "@UserID", userID);

                        command.Parameters.AddWithValue(
                            "@DepartmentID", departmentID);

                        affectedRows = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex.ToString());
            }

            // false also means it was already viewed,
            // or the transfer was not available to this department.
            return affectedRows > 0;
        }



        public static int GetUnreadTransfersCount(int departmentID, int userID)
        {
            int count = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT COUNT(*)
                        FROM DocumentTransfers DT
                        WHERE DT.ToDepartmentID = @DepartmentID
                        AND NOT EXISTS
                        (
                            SELECT 1
                            FROM DocumentTransferViews DTV
                            WHERE DTV.TransferID = DT.TransferID
                            AND DTV.UserID = @UserID
                        );";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@DepartmentID", departmentID);
                        command.Parameters.AddWithValue("@UserID", userID);

                        count = Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex.ToString());
            }

            return count;
        }








    }
}
