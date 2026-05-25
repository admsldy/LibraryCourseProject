using System.Data;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Text;
using Library.Dtos;
using System;

namespace Library.ApiClients
{
    public class AdminApiClient
    {
        private static readonly HttpClient httpClient = new HttpClient();

        public async Task<DataTable> GetBooksAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/books";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<DataTable> GetAuthorsAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/authors";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task AddAuthorAsync(string authorName)
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/authors";

            AuthorDto dto = new AuthorDto
            {
                AuthorName = authorName
            };

            string json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PostAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task UpdateAuthorAsync(string oldAuthorName, string newAuthorName)
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/authors";

            UpdateAuthorDto dto = new UpdateAuthorDto
            {
                OldAuthorName = oldAuthorName,
                NewAuthorName = newAuthorName
            };

            string json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PutAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task DeleteAuthorAsync(string authorName)
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/authors/{Uri.EscapeDataString(authorName)}";

            HttpResponseMessage response = await httpClient.DeleteAsync(url);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task<DataTable> GetGenresAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/genres";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task AddGenreAsync(string genreName)
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/genres";

            GenreDto dto = new GenreDto
            {
                GenreName = genreName
            };

            string json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PostAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task UpdateGenreAsync(string oldGenreName, string newGenreName)
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/genres";

            UpdateGenreDto dto = new UpdateGenreDto
            {
                OldGenreName = oldGenreName,
                NewGenreName = newGenreName
            };

            string json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PutAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task DeleteGenreAsync(string genreName)
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/genres/{Uri.EscapeDataString(genreName)}";

            HttpResponseMessage response = await httpClient.DeleteAsync(url);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task<DataTable> GetPublishersAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/publishers";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task AddPublisherAsync(string publisherName)
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/publishers";

            PublisherDto dto = new PublisherDto
            {
                PublisherName = publisherName
            };

            string json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PostAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task UpdatePublisherAsync(string oldPublisherName, string newPublisherName)
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/publishers";

            UpdatePublisherDto dto = new UpdatePublisherDto
            {
                OldPublisherName = oldPublisherName,
                NewPublisherName = newPublisherName
            };

            string json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PutAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task DeletePublisherAsync(string publisherName)
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/publishers/{Uri.EscapeDataString(publisherName)}";

            HttpResponseMessage response = await httpClient.DeleteAsync(url);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task<DataTable> GetBooksForViewAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/books/view";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<BookDetailsDto> GetBookDetailsAsync(int bookId)
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/books/{bookId}";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<BookDetailsDto>(json);
        }

        public async Task AddBookAsync(BookDto dto)
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/books";

            string json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PostAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task UpdateBookAsync(int bookId, BookDto dto)
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/books/{bookId}";

            string json = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PutAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task DeleteBookAsync(int bookId)
        {
            string url = $"{ApiConfig.BaseUrl}/api/admin/books/{bookId}";

            HttpResponseMessage response = await httpClient.DeleteAsync(url);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }
    }
}