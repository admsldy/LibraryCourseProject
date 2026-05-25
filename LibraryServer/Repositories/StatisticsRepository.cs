using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibraryServer.Configuration;

namespace LibraryServer.Repositories
{
    public class StatisticsRepository
    {
        private readonly string connectionString = DbConfig.ConnectionString;

        public DataTable GetTopReaders()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT TOP 3 ReaderName AS Читач, COUNT(Lc.IdLibraryCard) AS [Кількість книг]
                    FROM LibraryCard Lc
                    JOIN Reader R ON Lc.IdReaderCard = R.IdReaderCard
                    GROUP BY ReaderName
                    ORDER BY [Кількість книг] DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataTable GetBookStatusData(int bookId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT Status AS Статус, COUNT(*) AS Кількість
                    FROM BookFund
                    WHERE IdLibraryBook = @BookId
                    GROUP BY Status";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookId", bookId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataTable GetBooksTakenStatistics(List<int> bookIds, List<string> bookNames)
        {
            DataTable statisticsTable = new DataTable();
            statisticsTable.Columns.Add("Назва книги", typeof(string));
            statisticsTable.Columns.Add("Кількість взяттів", typeof(int));

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                for (int i = 0; i < bookIds.Count; i++)
                {
                    string query = @"
                        SELECT COUNT(*) AS UsageCount
                        FROM LibraryCard
                        WHERE IdInventory IN (
                            SELECT IdInventory
                            FROM BookFund
                            WHERE IdLibraryBook = @IdLibraryBook
                        )";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@IdLibraryBook", bookIds[i]);

                    int usageCount = (int)cmd.ExecuteScalar();
                    statisticsTable.Rows.Add(bookNames[i], usageCount);
                }
            }

            return statisticsTable;
        }

        public DataTable GetAuthorStatistics(List<string> authorNames)
        {
            DataTable statisticsTable = new DataTable();
            statisticsTable.Columns.Add("Автор", typeof(string));
            statisticsTable.Columns.Add("Кількість книг", typeof(int));

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                foreach (string authorName in authorNames)
                {
                    string query = @"
                        SELECT COUNT(DISTINCT C.IdLibraryBook) AS BookCount
                        FROM Catalog C
                        INNER JOIN Authors A ON C.IdLibraryBook = A.IdLibraryBook
                        WHERE A.AuthorName = @AuthorName";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@AuthorName", authorName);

                    int bookCount = (int)cmd.ExecuteScalar();
                    statisticsTable.Rows.Add(authorName, bookCount);
                }
            }

            return statisticsTable;
        }

        public DataTable GetBookPopularity(DateTime? startDate, DateTime? endDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT BookName AS [Назва книги], COUNT(Lc.IdLibraryCard) AS [Кількість видач]
                    FROM (LibraryCard Lc INNER JOIN BookFund Bf ON Lc.IdInventory = Bf.IdInventory)
                    INNER JOIN Catalog C ON Bf.IdLibraryBook = C.IdLibraryBook
                    WHERE (@StartDate IS NULL OR IssueDate >= @StartDate)
                      AND (@EndDate IS NULL OR IssueDate <= @EndDate)
                    GROUP BY BookName
                    ORDER BY [Кількість видач] DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StartDate", (object)startDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EndDate", (object)endDate ?? DBNull.Value);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}