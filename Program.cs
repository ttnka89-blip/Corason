using Corason.DataAccess;
using Corason.Logic;
using Corason.UI;

namespace Corason;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        Directory.CreateDirectory("DataFiles");
        Directory.CreateDirectory("Logs");

        var userRepository = new UserRepository("DataFiles/users.json");
        var documentRepository = new JsonDocumentRepository("DataFiles/data.json");
        var logRepository = new LogRepository("Logs/log.txt");

        userRepository.EnsureDefaultUsers();
        documentRepository.EnsureDefaultData();

        var authService = new AuthService(userRepository, logRepository);

        using var loginForm = new LoginForm(authService);
        if (loginForm.ShowDialog() == DialogResult.OK && loginForm.CurrentUser is not null)
        {
            Application.Run(new MainForm(loginForm.CurrentUser, documentRepository, logRepository));
        }
    }
}
