using System.Configuration;
using System.Data.SqlClient;

namespace BikeDrive.WPF.Data
{
    public static class Db
    {
        private static readonly string ConnStr = ConfigurationManager.ConnectionStrings["BikeDrive"].ConnectionString;

        public static SqlConnection Open()
        {
            var conn = new SqlConnection(ConnStr);
            conn.Open();
            return conn;
        }
    }
}