using System.Text.Json;
using System.Xml.Serialization;
using Microsoft.AspNetCore.Mvc;
using BooksApi.Models;

namespace BooksApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SerializationController : ControllerBase
{
    // JSON Serialization demo
    [HttpPost("to-json")]
    public IActionResult SerializeToJson([FromBody] Book book)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(book, options);
        return Ok(new { format = "JSON", data = json });
    }

    // JSON Deserialization demo
    [HttpPost("from-json")]
    public IActionResult DeserializeFromJson([FromBody] JsonElement raw)
    {
        var book = JsonSerializer.Deserialize<Book>(raw.GetRawText());
        return Ok(book);
    }

    // XML Serialization demo
    [HttpPost("to-xml")]
    public IActionResult SerializeToXml([FromBody] Book book)
    {
        var serializer = new XmlSerializer(typeof(Book));
        using var writer = new StringWriter();
        serializer.Serialize(writer, book);
        return Ok(new { format = "XML", data = writer.ToString() });
    }
}
