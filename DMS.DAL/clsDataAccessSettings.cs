using System;
using System.Configuration;

using System.IO;

namespace DMS.DAL
{
    internal class clsDataAccessSettings
    {
        public static string ConnectionString = ConfigurationManager.ConnectionStrings["Archive"].ConnectionString;
    }
}
