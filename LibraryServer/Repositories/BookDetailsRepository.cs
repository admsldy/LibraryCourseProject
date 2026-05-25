using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibraryServer.Configuration;

namespace LibraryServer.Repositories
{
    public class BookDetailsRepository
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


        public List<string> GetBookGenres(int bookId)
        {
            List<string> genres = new List<string>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT GenreName FROM BookGenres WHERE IdLibraryBook = @IdLibraryBook";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdLibraryBook", bookId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        genres.Add(reader["GenreName"].ToString());
                    }
                }
            }

            return genres;
        }

        public List<string> GetBookAuthors(int bookId)
        {
            List<string> authors = new List<string>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT AuthorName FROM Authors WHERE IdLibraryBook = @IdLibraryBook";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdLibraryBook", bookId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        authors.Add(reader["AuthorName"].ToString());
                    }
                }
            }

            return authors;
        }

        public void AddBookGenre(int bookId, string genreName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO BookGenres (IdLibraryBook, GenreName) VALUES (@IdLibraryBook, @GenreName)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdLibraryBook", bookId);
                cmd.Parameters.AddWithValue("@GenreName", genreName);
                cmd.ExecuteNonQuery();
            }
        }

        public bool AuthorExists(string authorName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Author WHERE AuthorName = @AuthorName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@AuthorName", authorName);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public void AddAuthor(string authorName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Author (AuthorName) VALUES (@AuthorName)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@AuthorName", authorName);
                cmd.ExecuteNonQuery();
            }
        }

        public void AddBookAuthor(int bookId, string authorName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Authors (IdLibraryBook, AuthorName) VALUES (@IdLibraryBook, @AuthorName)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdLibraryBook", bookId);
                cmd.Parameters.AddWithValue("@AuthorName", authorName);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteBookAuthors(int bookId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Authors WHERE IdLibraryBook = @IdLibraryBook";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdLibraryBook", bookId);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteBookGenres(int bookId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM BookGenres WHERE IdLibraryBook = @IdLibraryBook";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdLibraryBook", bookId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}