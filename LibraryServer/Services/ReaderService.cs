using System.Data;
using LibraryServer.Models;
using LibraryServer.Repositories;
using LibraryServer.Validators;

namespace LibraryServer.Services
{
    public class ReaderService
    {
        private readonly ReaderRepository readerRepository = new ReaderRepository();

        public DataTable GetAllReaders()
        {
            return readerRepository.GetAllReaders();
        }

        public string AddReader(string readerName, string address, string phone)
        {
            string validationError = ReaderValidator.Validate(readerName, address, phone);
            if (validationError != null)
                return validationError;

            ReaderModel reader = new ReaderModel
            {
                ReaderName = readerName,
                Address = address,
                Phone = phone
            };

            readerRepository.AddReader(reader);
            return null;
        }

        public string UpdateReader(int readerId, string readerName, string address, string phone)
        {
            string validationError = ReaderValidator.Validate(readerName, address, phone);
            if (validationError != null)
                return validationError;

            ReaderModel reader = new ReaderModel
            {
                IdReaderCard = readerId,
                ReaderName = readerName,
                Address = address,
                Phone = phone
            };

            readerRepository.UpdateReader(reader);
            return null;
        }

        public void DeleteReader(int readerId)
        {
            readerRepository.DeleteReader(readerId);
        }

        public ReaderModel GetReaderById(int readerId)
        {
            return readerRepository.GetReaderById(readerId);
        }

        public DataTable GetReadersForSelection()
        {
            return readerRepository.GetReadersForSelection();
        }

        public DataTable GetReaderBooks(int readerId)
        {
            return readerRepository.GetReaderBooks(readerId);
        }

        public ReaderModel GetReaderByPhone(string phone)
        {
            return readerRepository.GetReaderByPhone(phone);
        }
    }
}