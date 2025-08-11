using System.Net.Http.Json;
using YourApp.Entities;


namespace YourApp.Services
{
    public class GutendexService
    {
        private readonly HttpClient _http;

        public GutendexService(HttpClient http)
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
