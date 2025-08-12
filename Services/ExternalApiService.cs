using System.Text.Json;

namespace MiPrimerAPI.Services
{
    public class ExternalApiService
    {
        private readonly HttpClient _httpClient;
        public ExternalApiService(HttpClient httpClient) => _httpClient = httpClient;

        public async Task<string> GetUsersRawAsync()
        {
            var res = await _httpClient.GetAsync("https://reqres.in/api/users?page=1");
            if (!res.IsSuccessStatusCode) throw new Exception("Error al consumir la API externa de usuarios");
            return await res.Content.ReadAsStringAsync(); 
        }
    }
}
