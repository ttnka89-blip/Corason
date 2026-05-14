using System.Text.Json;
using Corason.Models;

namespace Corason.Logic;

public class ValidationService
{
    public string? ValidateDocument(JsonDocument document)
    {
        if (string.IsNullOrWhiteSpace(document.Name)) return "Name cannot be empty.";
        if (document.Name.Length < 2) return "Name must contain at least 2 characters.";
        if (string.IsNullOrWhiteSpace(document.Category)) return "Category cannot be empty.";
        if (document.Priority < 0 || document.Priority > 100) return "Priority must be between 0 and 100.";
        if (!IsValidJson(document.Content)) return "JSON content is invalid.";
        return null;
    }

    public bool IsValidJson(string json)
    {
        try
        {
            using var _ = JsonDocument.Parse(json);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
