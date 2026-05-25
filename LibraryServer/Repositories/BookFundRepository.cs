using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibraryServer.Configuration;

namespace LibraryServer.Repositories
{
    public class BookFundRepository
    {
        private readonly string connectionString = DbConfig.ConnectionString;


        public int GetCurrentCopiesCount(int bookId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT COUNT(*) FROM BookFund WHERE IdLibraryBook = @IdLibraryBook";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdLibraryBook", bookId);

                return (int)cmd.ExecuteScalar();
            }
        }

        public DataTable GetBookCopiesForDiscard(int bookId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT ROW_NUMBER() OVER (PARTITION BY Bf.IdLibraryBook ORDER BY Bf.IdInventory) AS [Номер примірника], 
                   Bf.IdInventory AS [Інвентарний номер], 
                   Bf.Status AS Статус,
                   CASE 
                       WHEN Status = 'Видано' THEN ReaderName
                       ELSE NULL
                   END AS [Видано читачу]
            FROM BookFund Bf
            LEFT JOIN LibraryCard Lc ON Bf.IdInventory = Lc.IdInventory AND Lc.ReturnDate IS NULL
            LEFT JOIN Reader R ON Lc.IdReaderCard = R.IdReaderCard
            WHERE Bf.IdLibraryBook = @IdLibraryBook
            ORDER BY CASE 
                       WHEN Status = 'Доступно' THEN 1
                       WHEN Status = 'Видано' THEN 2
                       WHEN Status = 'Втрачено' THEN 3
                     END";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdLibraryBook", bookId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public void AddBookFundCopies(int bookId, int copiesNumber)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                for (int i = 0; i < copiesNumber; i++)
                {
                    string query = "INSERT INTO BookFund (IdLibraryBook, Status) VALUES (@IdLibraryBook, @Status)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@IdLibraryBook", bookId);
                    cmd.Parameters.AddWithValue("@Status", "Доступно");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void AddAvailableCopies(int bookId, int count)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                for (int i = 0; i < count; i++)
                {
                    string query = "INSERT INTO BookFund (IdLibraryBook, Status) VALUES (@IdLibraryBook, @Status)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@IdLibraryBook", bookId);
                    cmd.Parameters.AddWithValue("@Status", "Доступно");
                    cmd.ExecuteNonQuery();
                }
            }
        }


        public DataTable GetBooksForDiscard()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT IdLibraryBook, BookName FROM Catalog ORDER BY BookName";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public void DeleteBookFund(int bookId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM BookFund WHERE IdLibraryBook = @IdLibraryBook";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdLibraryBook", bookId);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteAvailableCopies(int bookId, int count)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            DELETE TOP (@Count)
            FROM BookFund
            WHERE IdLibraryBook = @IdLibraryBook AND Status = 'Доступно'";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdLibraryBook", bookId);
                cmd.Parameters.AddWithValue("@Count", count);
                cmd.ExecuteNonQuery();
            }
        }

        public void DiscardBookCopy(int inventoryId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE BookFund SET Status = 'Втрачено' WHERE IdInventory = @IdInventory";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdInventory", inventoryId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}



