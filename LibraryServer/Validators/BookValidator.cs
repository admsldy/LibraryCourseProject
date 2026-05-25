using System;
using System.Collections.Generic;

namespace LibraryServer.Validators
{
    public static class BookValidator
    {
        public static string Validate(string bookName, string publisherName, string yearText, string pagesText, string priceText, string copiesText, List<string> genres, List<string> authors)
        {
            if (string.IsNullOrWhiteSpace(bookName))
                return "Назва книги не може бути порожньою.";

            if (string.IsNullOrWhiteSpace(publisherName))
                return "Будь ласка, оберіть видавництво.";

            if (!int.TryParse(yearText, out int publicationYear) || publicationYear <= 0 || publicationYear > DateTime.Now.Year)
                return "Будь ласка, введіть коректний рік публікації.";

            if (!int.TryParse(pagesText, out int pages) || pages <= 0 || pages > 9999)
                return "Кількість сторінок повинна бути додатним числом, не більше 9999.";

            if (!decimal.TryParse(priceText, out decimal price) || price < 0)
                return "Ціна повинна бути невід'ємним числом.";

            if (!int.TryParse(copiesText, out int copies) || copies <= 0)
                return "Кількість примірників повинна бути додатним числом.";

            if (genres == null || genres.Count == 0)
                return "Будь ласка, оберіть хоча б один жанр.";

            if (authors == null || authors.Count == 0)
                return "Будь ласка, додайте хоча б одного автора.";

            return null;
        }
    }
}