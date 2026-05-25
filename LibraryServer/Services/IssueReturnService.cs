using System;
using System.Data;
using System.Data.SqlClient;
using LibraryServer.Repositories;

namespace LibraryServer.Services
{
    public class IssueReturnService
    {
        private readonly IssueReturnRepository repository = new IssueReturnRepository();

        public DataTable GetReadersForIssue()
        {
            return repository.GetReadersForIssue();
        }

        public DataTable GetBooksForIssue()
        {
            return repository.GetBooksForIssue();
        }

        public DataTable GetReadersForReturn()
        {
            return repository.GetReadersForReturn();
        }

        public DataTable GetBooksForReturn(int readerId)
        {
            return repository.GetBooksForReturn(readerId);
        }

        public string IssueBook(int readerId, int libraryBookId, DateTime issueDate)
        {
            if (issueDate > DateTime.Now)
                return "Дата видачі не може бути в майбутньому.";

            using (SqlConnection conn = repository.CreateConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    if (repository.ReaderAlreadyHasBook(conn, transaction, readerId, libraryBookId))
                    {
                        transaction.Rollback();
                        return "Читач уже має цю книгу. Він не може взяти її ще раз одночасно.";
                    }

                    object inventoryIdObj = repository.GetAvailableInventoryId(conn, transaction, libraryBookId);

                    if (inventoryIdObj == null)
                    {
                        transaction.Rollback();
                        return "Немає доступних екземплярів цієї книги.";
                    }

                    int inventoryId = (int)inventoryIdObj;

                    repository.MarkBookAsIssued(conn, transaction, inventoryId);
                    repository.InsertLibraryCard(conn, transaction, inventoryId, readerId, issueDate);

                    transaction.Commit();
                    return null;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public string ReturnBook(int readerId, int inventoryId, DateTime returnDate)
        {
            if (returnDate > DateTime.Now)
                return "Дата повернення не може бути в майбутньому.";

            using (SqlConnection conn = repository.CreateConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    if (!repository.ReaderHasUnreturnedBook(conn, transaction, readerId, inventoryId))
                    {
                        transaction.Rollback();
                        return "Ця книга вже була повернена або не видана цьому читачу.";
                    }

                    object issueDateObj = repository.GetIssueDateForOpenLoan(conn, transaction, readerId, inventoryId);

                    if (issueDateObj == null)
                    {
                        transaction.Rollback();
                        return "Не знайдено активну видачу для цієї книги.";
                    }

                    DateTime issueDate = Convert.ToDateTime(issueDateObj);

                    if (returnDate < issueDate)
                    {
                        transaction.Rollback();
                        return "Дата повернення не може бути раніше дати видачі.";
                    }

                    repository.MarkBookAsAvailable(conn, transaction, inventoryId);
                    repository.SetReturnDate(conn, transaction, inventoryId, readerId, returnDate);

                    transaction.Commit();
                    return null;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}