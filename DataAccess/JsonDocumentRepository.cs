using System.Text.Json;
using Corason.Models;

namespace Corason.DataAccess;

public class JsonDocumentRepository
{
    private readonly string _filePath;

    public JsonDocumentRepository(string filePath) => _filePath = filePath;

    public List<JsonDocument> GetAll()
    {
        try
        {
            if (!File.Exists(_filePath)) return new List<JsonDocument>();
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<JsonDocument>>(json) ?? new List<JsonDocument>();
        }
        catch
        {
            return new List<JsonDocument>();
        }
    }

    public void SaveAll(List<JsonDocument> documents)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        var json = JsonSerializer.Serialize(documents, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }

    public void Add(JsonDocument document)
    {
        var documents = GetAll();
        document.Id = documents.Count == 0 ? 1 : documents.Max(d => d.Id) + 1;
        document.CreatedAt = DateTime.Now;
        document.UpdatedAt = DateTime.Now;
        documents.Add(document);
        SaveAll(documents);
    }

    public void Update(JsonDocument document)
    {
        var documents = GetAll();
        var index = documents.FindIndex(d => d.Id == document.Id);
        if (index < 0) return;
        document.UpdatedAt = DateTime.Now;
        documents[index] = document;
        SaveAll(documents);
    }

    public void Delete(int id)
    {
        var documents = GetAll();
        documents.RemoveAll(d => d.Id == id);
        SaveAll(documents);
    }

    public void EnsureDefaultData()
    {
        if (File.Exists(_filePath)) return;
        SaveAll(new List<JsonDocument>
        {
            new() { Id = 1, Name = "Config", Category = "System", Priority = 1, Content = "{\"app\":\"Corason\",\"version\":1}" },
            new() { Id = 2, Name = "UserProfile", Category = "Users", Priority = 2, Content = "{\"name\":\"Nazar\",\"role\":\"student\"}" }
        });
    }
}
