using System.Text.Json.Serialization;

namespace BooksApi.Models;

public class Book
{
    public int Id { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("author")]
    public string Author { get; set; } = string.Empty;

    [JsonPropertyName("year")]
    public int Year { get; set; }
}
