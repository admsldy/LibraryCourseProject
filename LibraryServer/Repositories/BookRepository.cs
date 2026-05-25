using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibraryServer.Configuration;
using LibraryServer.Models;

namespace LibraryServer.Repositories
{
    public class BookRepository
    {
        private readonly string connectionString = DbConfig.ConnectionString;

        public DataTable GetAllBooks()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT C.IdLibraryBook AS ID, BookName AS [Назва книги], NamePublisher AS Видавництво, 
                    PublicationYear AS [Рік видання], Pages AS Сторінки, Price AS Ціна, 
                    (SELECT COUNT(*) FROM BookFund WHERE IdLibraryBook = C.IdLibraryBook AND Status != 'Втрачено') AS [Загальна кількість копій], 
                    CopiesNumber AS [Доступні Копії], 
                    STUFF((SELECT ', ' + A.AuthorName 
                           FROM Authors Au 
                           INNER JOIN Author A ON Au.AuthorName = A.AuthorName 
                           WHERE Au.IdLibraryBook = C.IdLibraryBook 
                           FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Автори, 
                    STUFF((SELECT ', ' + Bg.GenreName 
                           FROM BookGenres Bg 
                           WHERE Bg.IdLibraryBook = C.IdLibraryBook 
                           FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Жанри
                    FROM Catalog C
                    ORDER BY BookName;";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable booksTable = new DataTable();
                adapter.Fill(booksTable);
                return booksTable;
            }
        }

        public BookModel GetBookById(int bookId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT BookName, NamePublisher, PublicationYear, Pages, Price, CopiesNumber
            FROM Catalog
            WHERE IdLibraryBook = @IdLibraryBook";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdLibraryBook", bookId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new BookModel
                        {
                            IdLibraryBook = bookId,
                            BookName = reader["BookName"].ToString(),
                            NamePublisher = reader["NamePublisher"].ToString(),
                            PublicationYear = Convert.ToInt32(reader["PublicationYear"]),
                            Pages = Convert.ToInt32(reader["Pages"]),
                            Price = Convert.ToDecimal(reader["Price"]),
                            CopiesNumber = Convert.ToInt32(reader["CopiesNumber"])
                        };
                    }
                }

                return null;
            }
        }

        public bool ExistsBook(string bookName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Catalog WHERE BookName = @BookName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BookName", bookName);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        public int AddBook(BookModel book)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    INSERT INTO Catalog (BookName, NamePublisher, PublicationYear, Pages, Price, CopiesNumber)
                    VALUES (@BookName, @NamePublisher, @PublicationYear, @Pages, @Price, @CopiesNumber);
                    SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookName", book.BookName);
                cmd.Parameters.AddWithValue("@NamePublisher", book.NamePublisher);
                cmd.Parameters.AddWithValue("@PublicationYear", book.PublicationYear);
                cmd.Parameters.AddWithValue("@Pages", book.Pages);
                cmd.Parameters.AddWithValue("@Price", book.Price);
                cmd.Parameters.AddWithValue("@CopiesNumber", book.CopiesNumber);

                return System.Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void UpdateBook(BookModel book)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            UPDATE Catalog
            SET BookName = @BookName,
                NamePublisher = @NamePublisher,
                PublicationYear = @PublicationYear,
                Pages = @Pages,
                Price = @Price,
                CopiesNumber = @CopiesNumber
            WHERE IdLibraryBook = @IdLibraryBook";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookName", book.BookName);
                cmd.Parameters.AddWithValue("@NamePublisher", book.NamePublisher);
                cmd.Parameters.AddWithValue("@PublicationYear", book.PublicationYear);
                cmd.Parameters.AddWithValue("@Pages", book.Pages);
                cmd.Parameters.AddWithValue("@Price", book.Price);
                cmd.Parameters.AddWithValue("@CopiesNumber", book.CopiesNumber);
                cmd.Parameters.AddWithValue("@IdLibraryBook", book.IdLibraryBook);

                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteBook(int bookId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Catalog WHERE IdLibraryBook = @IdLibraryBook";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdLibraryBook", bookId);
                cmd.ExecuteNonQuery();
            }
        }

    }
}