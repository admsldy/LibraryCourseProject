using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Library.Dtos;
using Newtonsoft.Json;

namespace Library.ApiClients
{
    public class LibrarianApiClient
    {
        private static readonly HttpClient httpClient = new HttpClient();

        public async Task<DataTable> GetActiveBookRequestsAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/bookrequests/active";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task UpdateBookRequestStatusAsync(int requestId, string status)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/bookrequests/{requestId}/status";

            var dto = new UpdateBookRequestStatusDto
            {
                Status = status
            };

            string json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PutAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task<DataTable> GetBooksForDiscardAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/discard/books";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<DataTable> GetBookCopiesForDiscardAsync(int bookId)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/discard/books/{bookId}/copies";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task DiscardBookCopyAsync(int inventoryId)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/discard/copies/{inventoryId}";

            HttpResponseMessage response = await httpClient.PutAsync(url, null);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task<DataTable> GetAllReadersAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/readers";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task AddReaderAsync(string readerName, string address, string phone)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/readers";

            ReaderDto dto = new ReaderDto
            {
                ReaderName = readerName,
                Address = address,
                Phone = phone
            };

            string json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PostAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task UpdateReaderAsync(int readerId, string readerName, string address, string phone)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/readers/{readerId}";

            ReaderDto dto = new ReaderDto
            {
                IdReaderCard = readerId,
                ReaderName = readerName,
                Address = address,
                Phone = phone
            };

            string json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PutAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task DeleteReaderAsync(int readerId)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/readers/{readerId}";

            HttpResponseMessage response = await httpClient.DeleteAsync(url);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task<ReaderCheckResultDto> CheckReaderByPhoneAsync(string phone)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/readers/exists-by-phone/{phone}";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<ReaderCheckResultDto>(json);
        }

        public async Task CreateReaderFromRequestAsync(int requestId)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/bookrequests/{requestId}/create-reader";

            HttpResponseMessage response = await httpClient.PostAsync(url, null);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task<DataTable> GetReadersForIssueAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/issue/readers";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<DataTable> GetBooksForIssueAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/issue/books";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task IssueBookAsync(int readerId, int libraryBookId, DateTime issueDate)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/issue";

            IssueBookDto dto = new IssueBookDto
            {
                ReaderId = readerId,
                LibraryBookId = libraryBookId,
                IssueDate = issueDate
            };

            string json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PostAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task<DataTable> GetReadersForReturnAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/return/readers";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<DataTable> GetBooksForReturnAsync(int readerId)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/return/books/{readerId}";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task ReturnBookAsync(int readerId, int inventoryId, DateTime returnDate)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/return";

            ReturnBookDto dto = new ReturnBookDto
            {
                ReaderId = readerId,
                InventoryId = inventoryId,
                ReturnDate = returnDate
            };

            string json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PostAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }
        public async Task<DataTable> GetTopReadersAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/statistics/top-readers";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<DataTable> GetBookStatusDataAsync(int bookId)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/statistics/book-status/{bookId}";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<DataTable> GetBooksTakenStatisticsAsync(List<int> bookIds, List<string> bookNames)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/statistics/books-taken";

            BooksTakenStatisticsRequestDto dto = new BooksTakenStatisticsRequestDto
            {
                BookIds = bookIds,
                BookNames = bookNames
            };

            string json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PostAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);

            return JsonConvert.DeserializeObject<DataTable>(responseText);
        }

        public async Task<DataTable> GetAuthorStatisticsAsync(List<string> authorNames)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/statistics/authors";

            AuthorStatisticsRequestDto dto = new AuthorStatisticsRequestDto
            {
                AuthorNames = authorNames
            };

            string json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PostAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);

            return JsonConvert.DeserializeObject<DataTable>(responseText);
        }

        public async Task<DataTable> GetAuthorsForStatisticsAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/statistics/authors-list";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<DataTable> GetReadersForSelectionAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/reader-card/readers";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<ReaderDto> GetReaderCardInfoAsync(int readerId)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/reader-card/readers/{readerId}";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<ReaderDto>(json);
        }

        public async Task<DataTable> GetReaderBooksAsync(int readerId)
        {
            string url = $"{ApiConfig.BaseUrl}/api/librarian/reader-card/readers/{readerId}/books";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }
    }
}