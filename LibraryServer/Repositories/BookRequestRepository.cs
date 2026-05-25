using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryServer.Configuration;
using LibraryServer.Dtos;
using LibraryServer.Models;

namespace LibraryServer.Repositories
{
    public class BookRequestRepository
    {
        private readonly string connectionString = DbConfig.ConnectionString;

        public BookRequestModel CreateBookRequest(CreateBookRequestDto dto)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string insertRequestQuery = @"
                        INSERT INTO BookRequests (ReaderName, Phone, Address, RequestDate, Status)
                        OUTPUT INSERTED.IdBookRequest
                        VALUES (@ReaderName, @Phone, @Address, @RequestDate, @Status)";

                    SqlCommand requestCmd = new SqlCommand(insertRequestQuery, conn, transaction);
                    requestCmd.Parameters.AddWithValue("@ReaderName", dto.ReaderName);
                    requestCmd.Parameters.AddWithValue("@Phone", dto.Phone);
                    requestCmd.Parameters.AddWithValue("@Address", dto.Address);
                    requestCmd.Parameters.AddWithValue("@RequestDate", DateTime.Now);
                    requestCmd.Parameters.AddWithValue("@Status", "Нова");

                    int requestId = Convert.ToInt32(requestCmd.ExecuteScalar());

                    foreach (var book in dto.Books)
                    {
                        string insertBookQuery = @"
                            INSERT INTO BookRequestBooks (IdBookRequest, IdLibraryBook, BookName)
                            VALUES (@IdBookRequest, @IdLibraryBook, @BookName)";

                        SqlCommand bookCmd = new SqlCommand(insertBookQuery, conn, transaction);
                        bookCmd.Parameters.AddWithValue("@IdBookRequest", requestId);
                        bookCmd.Parameters.AddWithValue("@IdLibraryBook", book.BookId);
                        bookCmd.Parameters.AddWithValue("@BookName", book.BookName);
                        bookCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    return GetBookRequestById(requestId);
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public List<BookRequestModel> GetAllBookRequests()
        {
            List<BookRequestModel> requests = new List<BookRequestModel>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT IdBookRequest, ReaderName, Phone, Address, RequestDate, Status
                    FROM BookRequests
                    ORDER BY RequestDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    BookRequestModel request = new BookRequestModel
                    {
                        Id = Convert.ToInt32(reader["IdBookRequest"]),
                        ReaderName = reader["ReaderName"].ToString(),
                        Phone = reader["Phone"].ToString(),
                        Address = reader["Address"].ToString(),
                        RequestDate = Convert.ToDateTime(reader["RequestDate"]),
                        Status = reader["Status"].ToString(),
                        Books = new List<BookRequestBookModel>()
                    };

                    requests.Add(request);
                }

                reader.Close();

                foreach (var request in requests)
                {
                    request.Books = GetBooksForRequest(request.Id);
                }
            }

            return requests;
        }

        public BookRequestModel GetBookRequestById(int requestId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT IdBookRequest, ReaderName, Phone, Address, RequestDate, Status
                    FROM BookRequests
                    WHERE IdBookRequest = @IdBookRequest";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdBookRequest", requestId);

                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                    return null;

                BookRequestModel request = new BookRequestModel
                {
                    Id = Convert.ToInt32(reader["IdBookRequest"]),
                    ReaderName = reader["ReaderName"].ToString(),
                    Phone = reader["Phone"].ToString(),
                    Address = reader["Address"].ToString(),
                    RequestDate = Convert.ToDateTime(reader["RequestDate"]),
                    Status = reader["Status"].ToString(),
                    Books = new List<BookRequestBookModel>()
                };

                reader.Close();

                request.Books = GetBooksForRequest(request.Id);

                return request;
            }
        }

        public void UpdateRequestStatus(int requestId, string status)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    UPDATE BookRequests
                    SET Status = @Status
                    WHERE IdBookRequest = @IdBookRequest";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@IdBookRequest", requestId);

                cmd.ExecuteNonQuery();
            }
        }

        private List<BookRequestBookModel> GetBooksForRequest(int requestId)
        {
            List<BookRequestBookModel> books = new List<BookRequestBookModel>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT IdLibraryBook, BookName
            FROM BookRequestBooks
            WHERE IdBookRequest = @IdBookRequest";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdBookRequest", requestId);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    books.Add(new BookRequestBookModel
                    {
                        BookId = Convert.ToInt32(reader["IdLibraryBook"]),
                        BookName = reader["BookName"].ToString()
                    });
                }
            }

            return books;
        }
    }
}