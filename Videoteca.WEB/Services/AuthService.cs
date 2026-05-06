using System.Net.Http.Json;
using System.Text.Json;

namespace Videoteca.Web.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;
        public string? Token { get; private set; }
        public string? UserRole { get; private set; }
        public bool IsLoggedIn => Token != null;

        public AuthService(HttpClient http)
        {
            _http = http;
        }

        public async Task<bool> LoginAsync(string email, string password)
        {
            var response = await _http.PostAsJsonAsync("api/auth/login", new
            {
                Email = email,
                Password = password
            });

            if (!response.IsSuccessStatusCode) return false;

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            Token = result.GetProperty("token").GetString();
            UserRole = result.GetProperty("role").GetString();

            _http.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Token);

            return true;
        }

        public void Logout()
        {
            Token = null;
            UserRole = null;
            _http.DefaultRequestHeaders.Authorization = null;
        }
    }
}
