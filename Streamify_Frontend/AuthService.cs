using System.Net.Http;
using System.Text;
using Newtonsoft.Json;

namespace Streamify_Frontend
{
    public class AuthService
    {
        // ✅ AuthService is responsible for making API calls for authentication
        //    It sends Username, Password, and Role to the API and returns the JSON response.
        private readonly HttpClient _httpClient;
        public AuthService(IHttpClientFactory httpClientFactory)
        {
            // ✅ Use IHttpClientFactory to create HttpClient instance
            _httpClient = httpClientFactory.CreateClient();
        }
        public async Task<string?> AuthenticateUserAsync(string username, string password,string email, string? role = null)
        {
            // ✅ Prepare request body
            var requestData = new
            {
                UserName = username,
                Password = password,
                Email = email,
                Role = role // ✅ Sending role if required
            };

            // ✅ Convert request data to JSON
            var content = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");

            // ✅ Call API endpoint
            HttpResponseMessage response = await _httpClient.PostAsync("https://localhost:7073/api/User/login", content);

            // ✅ If success, return JSON response
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            // ❌ Return null if login fails
            return null;
        }
    }
}
