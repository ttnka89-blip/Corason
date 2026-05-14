using Corason.Logic;
using Corason.Models;

namespace Corason.UI;

public class LoginForm : Form
{
    private readonly AuthService _authService;
    private readonly TextBox _usernameBox = new() { Left = 120, Top = 25, Width = 180 };
    private readonly TextBox _passwordBox = new() { Left = 120, Top = 65, Width = 180, PasswordChar = '*' };
    private readonly Label _messageLabel = new() { Left = 20, Top = 145, Width = 300, ForeColor = Color.DarkRed };

    public User? CurrentUser { get; private set; }

    public LoginForm(AuthService authService)
    {
        _authService = authService;
        Text = "Corason - Login";
        Width = 360;
        Height = 240;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Controls.Add(new Label { Text = "Username:", Left = 20, Top = 28, Width = 90 });
        Controls.Add(_usernameBox);
        Controls.Add(new Label { Text = "Password:", Left = 20, Top = 68, Width = 90 });
        Controls.Add(_passwordBox);

        var loginButton = new Button { Text = "Login", Left = 120, Top = 105, Width = 90 };
        loginButton.Click += LoginButton_Click;
        Controls.Add(loginButton);
        Controls.Add(_messageLabel);
    }

    private void LoginButton_Click(object? sender, EventArgs e)
    {
        CurrentUser = _authService.Login(_usernameBox.Text.Trim(), _passwordBox.Text);
        if (CurrentUser is null)
        {
            _messageLabel.Text = "Invalid username or password.";
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
