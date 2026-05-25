using System.Data;
using System.Data.SqlClient;
using LibraryServer.Configuration;

namespace LibraryServer.Repositories
{
    public class AuthorRepository
    {
        private readonly string connectionString = DbConfig.ConnectionString;

        public DataTable GetAllAuthors()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT AuthorName FROM Author ORDER BY AuthorName";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable authorsTable = new DataTable();
                adapter.Fill(authorsTable);
                return authorsTable;
            }
        }

        public bool ExistsAuthor(string authorName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Author WHERE AuthorName = @AuthorName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AuthorName", authorName);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        public void AddAuthor(string authorName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Author (AuthorName) VALUES (@AuthorName)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AuthorName", authorName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateAuthor(string oldAuthorName, string newAuthorName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Author SET AuthorName = @NewAuthorName WHERE AuthorName = @OldAuthorName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NewAuthorName", newAuthorName);
                    cmd.Parameters.AddWithValue("@OldAuthorName", oldAuthorName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int GetLinkedBooksCount(string authorName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Authors WHERE AuthorName = @AuthorName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AuthorName", authorName);
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public void DeleteAuthor(string authorName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Author WHERE AuthorName = @AuthorName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AuthorName", authorName);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}