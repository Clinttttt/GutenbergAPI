using GutenbergAPI.Domain.Entities;
using GutenbergAPI.Domain.Model;
using System.Net.Http.Json;


namespace YourApp.Services
{
    public class GutendexApiService
    {
        private readonly HttpClient _http;

        public GutendexApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<GutendexBook>> AllBookAsync()
        {
            var response = await _http.GetFromJsonAsync<GutendexBookResponse>("https://gutendex.com/books");
            return response?.Results ?? new List<GutendexBook>();
        }

        public async Task<GutendexBook?> GetBookAsync(int bookId)
        {
            return await _http.GetFromJsonAsync<GutendexBook>($"https://gutendex.com/books/{bookId}");
        }
        
    }
}
