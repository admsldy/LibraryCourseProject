using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Library.Dtos;
using Newtonsoft.Json;

namespace Library.ApiClients
{
    public class AuthApiClient
    {
        private static readonly HttpClient httpClient = new HttpClient();

        public async Task<LoginResponseDto> LoginAsync(string role, string username, string password)
        {
            string url = $"{ApiConfig.BaseUrl}/api/auth/login";

            LoginRequestDto request = new LoginRequestDto
            {
                Role = role,
                Username = username,
                Password = password
            };

            string json = JsonConvert.SerializeObject(request);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PostAsync(url, content);
            string responseText = await response.Content.ReadAsStringAsync();

            LoginResponseDto result = JsonConvert.DeserializeObject<LoginResponseDto>(responseText);

            if (result == null)
            {
                return new LoginResponseDto
                {
                    Success = false,
                    Message = "Сервер повернув некоректну відповідь.",
                    Role = role
                };
            }

            return result;
        }
    }
}