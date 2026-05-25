using System.Data;
using System.Data.SqlClient;
using LibraryServer.Configuration;

namespace LibraryServer.Repositories
{
    public class PublisherRepository
    {
        private readonly string connectionString = DbConfig.ConnectionString;

        public DataTable GetAllPublishers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT NamePublisher FROM Publisher ORDER BY NamePublisher";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable publishersTable = new DataTable();
                adapter.Fill(publishersTable);
                return publishersTable;
            }
        }

        public bool ExistsPublisher(string publisherName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Publisher WHERE NamePublisher = @NamePublisher";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NamePublisher", publisherName);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        public void AddPublisher(string publisherName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Publisher (NamePublisher) VALUES (@NamePublisher)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NamePublisher", publisherName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdatePublisher(string oldPublisherName, string newPublisherName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Publisher SET NamePublisher = @NewNamePublisher WHERE NamePublisher = @OldNamePublisher";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NewNamePublisher", newPublisherName);
                    cmd.Parameters.AddWithValue("@OldNamePublisher", oldPublisherName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int GetLinkedBooksCount(string publisherName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Catalog WHERE NamePublisher = @NamePublisher";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NamePublisher", publisherName);
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public void DeletePublisher(string publisherName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Publisher WHERE NamePublisher = @NamePublisher";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NamePublisher", publisherName);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}