using DMS.DAL;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.BL
{
    public static class clsBackupManager
    {
        //Public Methods
        public static bool TakeFullBackup(string backupPath)
        {
            return clsBackupManagerData.FullBackup(backupPath);
        }
    }
}
