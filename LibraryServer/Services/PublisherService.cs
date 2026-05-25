using System.Data;
using LibraryServer.Repositories;
using LibraryServer.Validators;

namespace LibraryServer.Services
{
    public class PublisherService
    {
        private readonly PublisherRepository publisherRepository = new PublisherRepository();

        public DataTable GetAllPublishers()
        {
            return publisherRepository.GetAllPublishers();
        }

        public string AddPublisher(string publisherName)
        {
            string validationError = PublisherValidator.Validate(publisherName);
            if (validationError != null)
                return validationError;

            if (publisherRepository.ExistsPublisher(publisherName))
                return "Таке видавництво вже існує.";

            publisherRepository.AddPublisher(publisherName);
            return null;
        }

        public string UpdatePublisher(string oldPublisherName, string newPublisherName)
        {
            string validationError = PublisherValidator.Validate(newPublisherName);
            if (validationError != null)
                return validationError;

            if (oldPublisherName != newPublisherName && publisherRepository.ExistsPublisher(newPublisherName))
                return "Таке видавництво вже існує.";

            publisherRepository.UpdatePublisher(oldPublisherName, newPublisherName);
            return null;
        }

        public string DeletePublisher(string publisherName)
        {
            int linkedBooksCount = publisherRepository.GetLinkedBooksCount(publisherName);

            if (linkedBooksCount > 0)
                return "Неможливо видалити видавництво, оскільки до нього прив'язані книги.";

            publisherRepository.DeletePublisher(publisherName);
            return null;
        }
    }
}