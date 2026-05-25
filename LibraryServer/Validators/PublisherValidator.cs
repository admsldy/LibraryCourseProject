namespace LibraryServer.Validators
{
    public static class PublisherValidator
    {
        public static string Validate(string publisherName)
        {
            if (string.IsNullOrWhiteSpace(publisherName))
                return "Будь ласка, введіть назву видавництва.";

            return null;
        }
    }
}