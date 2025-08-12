using System.Text.Json.Serialization;

namespace GutenbergAPI.Domain.Model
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

        
    }

  
}




