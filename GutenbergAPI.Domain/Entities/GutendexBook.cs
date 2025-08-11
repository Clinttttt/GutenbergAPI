using System.Text.Json.Serialization;
using YourApp.Entities;

namespace YourApp.Entities
{
    public class GutendexBook
    {
        public int Id { get; set; }
        public string? Title { get; set; }

        [JsonPropertyName("authors")]
        public List<Author>? Authors { get; set; }

        [JsonPropertyName("languages")]
        public List<string>? Languages { get; set; }
        public Dictionary<string, string>? Formats { get; set; }
    }

    public class Author
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("birth_year")]
        public int? BirthYear { get; set; }

        [JsonPropertyName("death_year")]
        public int? DeathYear { get; set; }
    }

    public class GutendexBookResponse
    {
        [JsonPropertyName("results")]
        public List<GutendexBook>? Results { get; set; }
    }
}

public class GutendexBookResponse
{
    public List<GutendexBook>? Results { get; set; }
}


