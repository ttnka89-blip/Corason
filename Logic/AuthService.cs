using Corason.DataAccess;
using Corason.Models;

namespace Corason.Logic;

public class AuthService
{
    private readonly UserRepository _userRepository;
    private readonly LogRepository _logRepository;

    public AuthService(UserRepository userRepository, LogRepository logRepository)
    {
        _userRepository = userRepository;
        _logRepository = logRepository;
    }

    public User? Login(string username, string password)
    {
        var users = _userRepository.GetAll();
        var credentials = new Dictionary<string, User>(StringComparer.OrdinalIgnoreCase);

        foreach (var user in users)
        {
            credentials[user.Username] = user;
        }

        if (!credentials.TryGetValue(username, out var foundUser))
        {
            _logRepository.Write(new LogEntry { Username = username, Action = "Failed login: unknown user" });
            return null;
        }

        if (foundUser.Password != password)
        {
            foundUser.FailedAttempts++;
            _userRepository.SaveAll(users);
            _logRepository.Write(new LogEntry { Username = username, Action = "Failed login: wrong password" });
            return null;
        }

        foundUser.FailedAttempts = 0;
        _userRepository.SaveAll(users);
        _logRepository.Write(new LogEntry { Username = username, Action = "Successful login" });
        return foundUser;
    }
}
