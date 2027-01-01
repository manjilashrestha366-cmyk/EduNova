using EduNova.Models.Forms;
using EduNova.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;

namespace EduNova.Components.Auth;

public partial class AuthScreen
{
    private enum AuthMode { Login, Register, Reset, ShowCode }

    [Inject] private IAuthService Auth { get; set; } = default!;
    [Inject] private ILogger<AuthScreen> Logger { get; set; } = default!;

    private readonly LoginForm _login = new();
    private readonly RegisterForm _register = new();
    private readonly ResetPasswordForm _reset = new();
    private AuthMode _mode = AuthMode.Login;
    private string? _error, _recoveryCode;

    private Task LoginAsync() => RunAsync(async () =>
    {
        if (!await Auth.LoginAsync(_login.Username, _login.Password))
            _error = "Incorrect username or password.";
    });

    private Task RegisterAsync() => RunAsync(async () =>
    {
        _recoveryCode = await Auth.RegisterAsync(_register.Name, _register.Username, _register.Password);
        _mode = AuthMode.ShowCode;
    });

    private Task ResetAsync() => RunAsync(async () =>
    {
        _recoveryCode = await Auth.ResetPasswordAsync(_reset.Username, _reset.RecoveryCode, _reset.Password);
        if (_recoveryCode is null) _error = "Incorrect username or recovery code.";
        else _mode = AuthMode.ShowCode;
    });

    private void Show(AuthMode mode)
    {
        _mode = mode;
        _error = null;
    }

    private async Task RunAsync(Func<Task> action)
    {
        _error = null;
        try
        {
            await action();
        }
        catch (InvalidOperationException ex)
        {
            _error = ex.Message;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Authentication failed");
            _error = "Something went wrong. Please try again.";
        }
    }
}