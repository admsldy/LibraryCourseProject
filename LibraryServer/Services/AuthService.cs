using System.Data.SqlClient;
using LibraryServer.Configuration;

namespace LibraryServer.Services
{
    public class AuthService
    {
        private readonly string connectionString = DbConfig.ConnectionString;

        public bool ValidateUser(string tableName, string username, string password)
        {
            string query = $"SELECT COUNT(*) FROM {tableName} WHERE Username = @Username AND Password = @Password";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    int result = (int)cmd.ExecuteScalar();
                    return result > 0;
                }
            }
        }
    }
}