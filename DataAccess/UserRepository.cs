using System.Text.Json;
using Corason.Models;

namespace Corason.DataAccess;

public class UserRepository
{
    private readonly string _filePath;

    public UserRepository(string filePath) => _filePath = filePath;

    public List<User> GetAll()
    {
        try
        {
            if (!File.Exists(_filePath)) return new List<User>();
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }
        catch
        {
            return new List<User>();
        }
    }

    public void SaveAll(List<User> users)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }

    public void EnsureDefaultUsers()
    {
        if (File.Exists(_filePath)) return;
        SaveAll(new List<User>
        {
            new() { Id = 1, Username = "admin", Password = "admin123", Role = UserRole.Admin },
            new() { Id = 2, Username = "user", Password = "user123", Role = UserRole.User }
        });
    }
}
