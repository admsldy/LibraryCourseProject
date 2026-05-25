using System.Data;
using System.Data.SqlClient;
using LibraryServer.Configuration;

namespace LibraryServer.Repositories
{
    public class GenreRepository
    {
        private readonly string connectionString = DbConfig.ConnectionString;

        public DataTable GetAllGenres()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT GenreName FROM Genres ORDER BY GenreName";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable genresTable = new DataTable();
                adapter.Fill(genresTable);
                return genresTable;
            }
        }

        public bool ExistsGenre(string genreName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Genres WHERE GenreName = @GenreName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@GenreName", genreName);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        public void AddGenre(string genreName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Genres (GenreName) VALUES (@GenreName)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@GenreName", genreName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateGenre(string oldGenreName, string newGenreName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Genres SET GenreName = @NewGenreName WHERE GenreName = @OldGenreName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NewGenreName", newGenreName);
                    cmd.Parameters.AddWithValue("@OldGenreName", oldGenreName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int GetLinkedBooksCount(string genreName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM BookGenres WHERE GenreName = @GenreName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@GenreName", genreName);
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public void DeleteGenre(string genreName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Genres WHERE GenreName = @GenreName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@GenreName", genreName);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}