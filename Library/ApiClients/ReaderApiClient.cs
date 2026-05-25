using System;
using System.Data;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Library.Dtos;
using Newtonsoft.Json;

namespace Library.ApiClients
{
    public class ReaderApiClient
    {
        private static readonly HttpClient httpClient = new HttpClient();

        public async Task<DataTable> GetCatalogAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/reader/catalog";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<DataTable> SearchCatalogAsync(string searchText)
        {
            string url = $"{ApiConfig.BaseUrl}/api/reader/catalog/search?searchText={Uri.EscapeDataString(searchText ?? "")}";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<DataTable> GetCatalogSortedByAuthorAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/reader/catalog/sort-by-author";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<DataTable> GetCatalogSortedByGenreAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/reader/catalog/sort-by-genre";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task CreateBookRequestAsync(CreateBookRequestDto request)
        {
            string url = $"{ApiConfig.BaseUrl}/api/reader/bookrequests";

            string json = JsonConvert.SerializeObject(request);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PostAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(responseText);
        }

        public async Task<DataTable> GetBookAvailabilityAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/reader/statistics/book-availability";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<DataTable> GetBookPopularityAsync(DateTime? startDate, DateTime? endDate)
        {
            string url = $"{ApiConfig.BaseUrl}/api/reader/statistics/book-popularity";

            if (startDate.HasValue || endDate.HasValue)
            {
                string query = "?";

                if (startDate.HasValue)
                    query += $"startDate={startDate.Value:yyyy-MM-dd}";

                if (endDate.HasValue)
                {
                    if (query.Length > 1)
                        query += "&";

                    query += $"endDate={endDate.Value:yyyy-MM-dd}";
                }

                url += query;
            }

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<DataTable> GetGenresForAvailabilityAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/reader/availability/genres";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<DataTable> GetPublishersForAvailabilityAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/reader/availability/publishers";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<DataTable> GetAuthorsForAvailabilityAsync()
        {
            string url = $"{ApiConfig.BaseUrl}/api/reader/availability/authors";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }

        public async Task<DataTable> GetFilteredBooksAsync(string filterType, string filterValue)
        {
            string url = $"{ApiConfig.BaseUrl}/api/reader/availability/books" +
                         $"?filterType={Uri.EscapeDataString(filterType)}" +
                         $"&filterValue={Uri.EscapeDataString(filterValue)}";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(json);

            return JsonConvert.DeserializeObject<DataTable>(json);
        }
    }
}