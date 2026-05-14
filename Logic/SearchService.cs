using Corason.Models;

namespace Corason.Logic;

public class SearchService
{
    public JsonDocument? BinarySearchById(List<JsonDocument> documents, int id)
    {
        documents.Sort((a, b) => a.Id.CompareTo(b.Id)); // Only preparation for binary search by ID.
        var left = 0;
        var right = documents.Count - 1;

        while (left <= right)
        {
            var middle = (left + right) / 2;
            if (documents[middle].Id == id) return documents[middle];
            if (documents[middle].Id < id) left = middle + 1;
            else right = middle - 1;
        }
        return null;
    }

    public List<JsonDocument> FuzzySearchByName(List<JsonDocument> documents, string query, int maxDistance = 3)
    {
        var result = new List<JsonDocument>();
        foreach (var document in documents)
        {
            var distance = LevenshteinDistance(document.Name.ToLower(), query.ToLower());
            if (document.Name.Contains(query, StringComparison.OrdinalIgnoreCase) || distance <= maxDistance)
            {
                result.Add(document);
            }
        }
        return result;
    }

    public int LevenshteinDistance(string source, string target)
    {
        var matrix = new int[source.Length + 1, target.Length + 1];

        for (var i = 0; i <= source.Length; i++) matrix[i, 0] = i;
        for (var j = 0; j <= target.Length; j++) matrix[0, j] = j;

        for (var i = 1; i <= source.Length; i++)
        {
            for (var j = 1; j <= target.Length; j++)
            {
                var cost = source[i - 1] == target[j - 1] ? 0 : 1;
                matrix[i, j] = Math.Min(
                    Math.Min(matrix[i - 1, j] + 1, matrix[i, j - 1] + 1),
                    matrix[i - 1, j - 1] + cost);
            }
        }
        return matrix[source.Length, target.Length];
    }
}
