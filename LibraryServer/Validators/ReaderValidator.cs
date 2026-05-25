using System.Text.RegularExpressions;

namespace LibraryServer.Validators
{
    public static class ReaderValidator
    {
        public static string Validate(string readerName, string address, string phone)
        {
            if (string.IsNullOrWhiteSpace(readerName))
                return "Ім'я читача не може бути порожнім.";

            if (!Regex.IsMatch(readerName, @"^[a-zA-Zа-яА-ЯіІїЇєЄґҐ\s]+$"))
                return "Ім'я може містити тільки літери та пробіли.";

            if (string.IsNullOrWhiteSpace(address))
                return "Адреса не може бути порожньою.";

            if (!Regex.IsMatch(phone, @"^\d{9}$"))
                return "Будь ласка, введіть номер телефону, що складається з рівно 9 цифр.";

            return null;
        }
    }
}