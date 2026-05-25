using System.Data;
using System.Data.SqlClient;
using LibraryServer.Configuration;
using LibraryServer.Models;

namespace LibraryServer.Repositories
{
    public class ReaderRepository
    {
        private readonly string connectionString = DbConfig.ConnectionString;

        public DataTable GetAllReaders()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT IdReaderCard AS ID, ReaderName AS [Ім'я Читача], Address AS Адреса, Phone AS Телефон
                    FROM Reader
                    ORDER BY ReaderName";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable readersTable = new DataTable();
                adapter.Fill(readersTable);

                return readersTable;
            }
        }

        public void AddReader(ReaderModel reader)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO Reader (ReaderName, Address, Phone) VALUES (@ReaderName, @Address, @Phone)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ReaderName", reader.ReaderName);
                    cmd.Parameters.AddWithValue("@Address", reader.Address);
                    cmd.Parameters.AddWithValue("@Phone", reader.Phone);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteReader(int readerId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM Reader WHERE IdReaderCard = @IdReaderCard";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@IdReaderCard", readerId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public ReaderModel GetReaderById(int readerId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT IdReaderCard, ReaderName, Address, Phone
                    FROM Reader
                    WHERE IdReaderCard = @IdReaderCard";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdReaderCard", readerId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new ReaderModel
                        {
                            IdReaderCard = (int)reader["IdReaderCard"],
                            ReaderName = reader["ReaderName"].ToString(),
                            Address = reader["Address"].ToString(),
                            Phone = reader["Phone"].ToString()
                        };
                    }
                }

                return null;
            }
        }

        public ReaderModel GetReaderByPhone(string phone)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT IdReaderCard, ReaderName, Address, Phone
            FROM Reader
            WHERE Phone = @Phone";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Phone", phone);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new ReaderModel
                        {
                            IdReaderCard = (int)reader["IdReaderCard"],
                            ReaderName = reader["ReaderName"].ToString(),
                            Address = reader["Address"].ToString(),
                            Phone = reader["Phone"].ToString()
                        };
                    }
                }

                return null;
            }
        }

        public void UpdateReader(ReaderModel reader)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    UPDATE Reader 
                    SET ReaderName = @ReaderName, Address = @Address, Phone = @Phone
                    WHERE IdReaderCard = @IdReaderCard";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ReaderName", reader.ReaderName);
                    cmd.Parameters.AddWithValue("@Address", reader.Address);
                    cmd.Parameters.AddWithValue("@Phone", reader.Phone);
                    cmd.Parameters.AddWithValue("@IdReaderCard", reader.IdReaderCard);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetReadersForSelection()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT IdReaderCard, ReaderName FROM Reader ORDER BY ReaderName";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable readersTable = new DataTable();
                adapter.Fill(readersTable);

                return readersTable;
            }
        }

        public DataTable GetReaderBooks(int readerId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT 
                (SELECT COUNT(*) 
                 FROM BookFund Bf2 
                 WHERE Bf2.IdLibraryBook = Bf.IdLibraryBook 
                   AND Bf2.IdInventory <= Bf.IdInventory) AS [Номер примірника],
                BookName AS [Назва книги],
                FORMAT(IssueDate, 'dd.MM.yyyy HH:mm:ss') AS [Дата видачі],
                ISNULL(FORMAT(ReturnDate, 'dd.MM.yyyy HH:mm:ss'), 'Не повернуто') AS [Дата повернення]
            FROM LibraryCard Lc
            INNER JOIN BookFund Bf ON Lc.IdInventory = Bf.IdInventory
            INNER JOIN Catalog C ON Bf.IdLibraryBook = C.IdLibraryBook
            WHERE Lc.IdReaderCard = @IdReaderCard
            ORDER BY IssueDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdReaderCard", readerId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable booksTable = new DataTable();
                adapter.Fill(booksTable);

                return booksTable;
            }
        }
    }
}