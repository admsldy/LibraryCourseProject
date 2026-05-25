using System;
using System.Data;
using System.Data.SqlClient;
using LibraryServer.Configuration;

namespace LibraryServer.Repositories
{
    public class IssueReturnRepository
    {
        private readonly string connectionString = DbConfig.ConnectionString;

        public DataTable GetReadersForIssue()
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

        public DataTable GetBooksForIssue()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT C.IdLibraryBook, BookName 
                    FROM Catalog C
                    JOIN BookFund Bf ON C.IdLibraryBook = Bf.IdLibraryBook
                    WHERE Status = 'Доступно'
                    GROUP BY C.IdLibraryBook, BookName
                    ORDER BY BookName";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable booksTable = new DataTable();
                adapter.Fill(booksTable);
                return booksTable;
            }
        }

        public DataTable GetReadersForReturn()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT DISTINCT R.IdReaderCard, ReaderName
                    FROM (Reader R INNER JOIN LibraryCard Lc ON R.IdReaderCard = Lc.IdReaderCard)
                    INNER JOIN BookFund Bf ON Lc.IdInventory = Bf.IdInventory
                    WHERE Bf.Status = 'Видано'
                    ORDER BY ReaderName";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable readersTable = new DataTable();
                adapter.Fill(readersTable);
                return readersTable;
            }
        }

        public DataTable GetBooksForReturn(int readerId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT DISTINCT Bf.IdInventory, BookName AS BookDisplay
                    FROM Catalog C
                    INNER JOIN BookFund Bf ON C.IdLibraryBook = Bf.IdLibraryBook
                    INNER JOIN LibraryCard Lc ON Bf.IdInventory = Lc.IdInventory
                    WHERE Lc.IdReaderCard = @IdReaderCard
                    AND Status = 'Видано'
                    AND ReturnDate IS NULL";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdReaderCard", readerId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable booksTable = new DataTable();
                adapter.Fill(booksTable);
                return booksTable;
            }
        }

        public bool ReaderAlreadyHasBook(SqlConnection conn, SqlTransaction transaction, int readerId, int libraryBookId)
        {
            string query = @"
                SELECT COUNT(*) 
                FROM LibraryCard Lc
                INNER JOIN BookFund Bf ON Lc.IdInventory = Bf.IdInventory
                WHERE Lc.IdReaderCard = @IdReaderCard
                  AND Bf.IdLibraryBook = @IdLibraryBook
                  AND Bf.Status = 'Видано'";

            SqlCommand cmd = new SqlCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@IdReaderCard", readerId);
            cmd.Parameters.AddWithValue("@IdLibraryBook", libraryBookId);

            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }

        public object GetAvailableInventoryId(SqlConnection conn, SqlTransaction transaction, int libraryBookId)
        {
            string query = @"
                SELECT TOP 1 IdInventory 
                FROM BookFund
                WHERE IdLibraryBook = @IdLibraryBook AND Status = 'Доступно'";

            SqlCommand cmd = new SqlCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@IdLibraryBook", libraryBookId);

            return cmd.ExecuteScalar();
        }

        public void MarkBookAsIssued(SqlConnection conn, SqlTransaction transaction, int inventoryId)
        {
            string query = "UPDATE BookFund SET Status = 'Видано' WHERE IdInventory = @IdInventory";
            SqlCommand cmd = new SqlCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@IdInventory", inventoryId);
            cmd.ExecuteNonQuery();
        }

        public void InsertLibraryCard(SqlConnection conn, SqlTransaction transaction, int inventoryId, int readerId, DateTime issueDate)
        {
            string query = @"
                INSERT INTO LibraryCard (IdInventory, IdReaderCard, IssueDate)
                VALUES (@IdInventory, @IdReaderCard, @IssueDate)";

            SqlCommand cmd = new SqlCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@IdInventory", inventoryId);
            cmd.Parameters.AddWithValue("@IdReaderCard", readerId);
            cmd.Parameters.AddWithValue("@IssueDate", issueDate);
            cmd.ExecuteNonQuery();
        }

        public bool ReaderHasUnreturnedBook(SqlConnection conn, SqlTransaction transaction, int readerId, int inventoryId)
        {
            string query = @"
                SELECT COUNT(*) 
                FROM LibraryCard 
                WHERE IdReaderCard = @IdReaderCard
                  AND IdInventory = @IdInventory
                  AND ReturnDate IS NULL";

            SqlCommand cmd = new SqlCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@IdReaderCard", readerId);
            cmd.Parameters.AddWithValue("@IdInventory", inventoryId);

            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }

        public void MarkBookAsAvailable(SqlConnection conn, SqlTransaction transaction, int inventoryId)
        {
            string query = "UPDATE BookFund SET Status = 'Доступно' WHERE IdInventory = @IdInventory";
            SqlCommand cmd = new SqlCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@IdInventory", inventoryId);
            cmd.ExecuteNonQuery();
        }

        public void SetReturnDate(SqlConnection conn, SqlTransaction transaction, int inventoryId, int readerId, DateTime returnDate)
        {
            string query = @"
                UPDATE LibraryCard
                SET ReturnDate = @ReturnDate
                WHERE IdInventory = @IdInventory
                  AND IdReaderCard = @IdReaderCard
                  AND ReturnDate IS NULL";

            SqlCommand cmd = new SqlCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@IdInventory", inventoryId);
            cmd.Parameters.AddWithValue("@IdReaderCard", readerId);
            cmd.Parameters.AddWithValue("@ReturnDate", returnDate);
            cmd.ExecuteNonQuery();
        }

        public object GetIssueDateForOpenLoan(SqlConnection conn, SqlTransaction transaction, int readerId, int inventoryId)
        {
            string query = @"
        SELECT IssueDate
        FROM LibraryCard
        WHERE IdReaderCard = @IdReaderCard
          AND IdInventory = @IdInventory
          AND ReturnDate IS NULL";

            SqlCommand cmd = new SqlCommand(query, conn, transaction);
            cmd.Parameters.AddWithValue("@IdReaderCard", readerId);
            cmd.Parameters.AddWithValue("@IdInventory", inventoryId);

            return cmd.ExecuteScalar();
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}