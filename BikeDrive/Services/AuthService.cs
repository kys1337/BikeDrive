using BikeDrive.WPF.Data;
using BikeDrive.WPF.Models;
using System.Data.SqlClient;

namespace BikeDrive.WPF.Services
{
    public static class AuthService
    {
        public static User Authenticate(string login, string password)
        {
            using (var conn = Db.Open())
            using (var cmd = new SqlCommand(
                @"SELECT u.id, u.full_name, r.name
                  FROM app_user u JOIN role r ON r.id = u.role_id
                  WHERE u.login = @l AND u.password = @p", conn))
            {
                cmd.Parameters.AddWithValue("@l", login);
                cmd.Parameters.AddWithValue("@p", password);
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    return new User
                    {
                        Id = r.GetInt32(0),
                        FullName = r.GetString(1),
                        Role = r.GetString(2)
                    };
                }
            }
        }
    }
}