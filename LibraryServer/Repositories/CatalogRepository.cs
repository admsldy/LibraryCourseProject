using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibraryServer.Configuration;

namespace LibraryServer.Repositories
{
    public class CatalogRepository
    {
        private readonly string connectionString = DbConfig.ConnectionString;

        public DataTable SearchCatalog(string searchText)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT  C.IdLibraryBook AS ID, BookName AS [Назва книги], NamePublisher AS Видавництво, PublicationYear AS [Рік видання],
                   Pages AS [Кількість сторінок], Price AS Ціна,
                   STUFF((SELECT ', ' + A.AuthorName
                          FROM Authors Au INNER JOIN Author A ON Au.AuthorName = A.AuthorName
                          WHERE Au.IdLibraryBook = C.IdLibraryBook
                          FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Автори,
                   STUFF((SELECT ', ' + Bg.GenreName
                          FROM BookGenres Bg
                          WHERE Bg.IdLibraryBook = C.IdLibraryBook
                          FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Жанри
            FROM Catalog C
            WHERE BookName LIKE '%' + @SearchText + '%'
               OR EXISTS (SELECT 1
                          FROM Authors Au INNER JOIN Author A ON Au.AuthorName = A.AuthorName
                          WHERE Au.IdLibraryBook = C.IdLibraryBook AND A.AuthorName LIKE '%' + @SearchText + '%')
            ORDER BY BookName;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SearchText", searchText);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataTable GetCatalogSortedByAuthor()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT  C.IdLibraryBook AS ID, BookName AS [Назва книги], NamePublisher AS Видавництво, PublicationYear AS [Рік видання], 
                   Pages AS [Кількість сторінок], Price AS Ціна, 
                   STUFF((SELECT ', ' + A.AuthorName
                          FROM Authors Au INNER JOIN Author A ON Au.AuthorName = A.AuthorName 
                          WHERE Au.IdLibraryBook = C.IdLibraryBook
                          FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Автори, 
                   STUFF((SELECT ', ' + Bg.GenreName
                          FROM BookGenres Bg
                          WHERE Bg.IdLibraryBook = C.IdLibraryBook 
                          FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Жанри
            FROM Catalog C
            ORDER BY Автори;";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataTable GetCatalogSortedByGenre()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT C.IdLibraryBook AS ID, BookName AS [Назва книги], NamePublisher AS Видавництво, PublicationYear AS [Рік видання], 
                   Pages AS [Кількість сторінок], Price AS Ціна, 
                   STUFF((SELECT ', ' + A.AuthorName
                          FROM Authors Au INNER JOIN Author A ON Au.AuthorName = A.AuthorName 
                          WHERE Au.IdLibraryBook = C.IdLibraryBook
                          FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Автори, 
                   STUFF((SELECT ', ' + Bg.GenreName
                          FROM BookGenres Bg
                          WHERE Bg.IdLibraryBook = C.IdLibraryBook 
                          FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Жанри
            FROM Catalog C
            ORDER BY Жанри;";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataTable GetGenresForAvailability()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT DISTINCT GenreName FROM Genres ORDER BY GenreName";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataTable GetPublishersForAvailability()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT NamePublisher FROM Publisher ORDER BY NamePublisher";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataTable GetAuthorsForAvailability()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT DISTINCT AuthorName FROM Author ORDER BY AuthorName";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataTable GetFilteredBooks(string filterType, string filterValue)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT DISTINCT BookName AS [Назва книги], NamePublisher AS Видавництво, PublicationYear AS [Рік видання],
                   (SELECT COUNT(*) 
                    FROM BookFund Bf 
                    WHERE Bf.IdLibraryBook = C.IdLibraryBook AND Bf.Status = 'Доступно') AS [Доступні примірники]
            FROM Catalog C
            LEFT JOIN BookGenres Bg ON C.IdLibraryBook = Bg.IdLibraryBook
            LEFT JOIN Authors A ON C.IdLibraryBook = A.IdLibraryBook
            WHERE ";

                if (filterType == "Genre")
                    query += "GenreName = @FilterValue";
                else if (filterType == "Publisher")
                    query += "NamePublisher = @FilterValue";
                else if (filterType == "Author")
                    query += "AuthorName = @FilterValue";

                query += " ORDER BY BookName";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FilterValue", filterValue);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

    }
}
