using System;
using Microsoft.Data.SqlClient;

namespace DMS.DAL
{
    public static class clsBackupManagerData
    {
        public static bool FullBackup(string fullBackupPath)
        {

            string query = $"BACKUP DATABASE Archive TO DISK = '{fullBackupPath}'";

            try
            {
                using (SqlConnection conn = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                clsEventLogger.LogError(ex.ToString());
            }

            return false;
        }
    }
}
