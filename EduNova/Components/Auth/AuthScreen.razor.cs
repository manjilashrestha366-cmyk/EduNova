using EduNova.Models.Forms;
using EduNova.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using MudBlazor;

namespace EduNova.Components.Auth;

public partial class AuthScreen
{
    private enum AuthMode { Setup, Login, Reset, ShowCode }

    [Inject] private IAuthService Auth { get; set; } = default!;
    [Inject] private ILogger<AuthScreen> Logger { get; set; } = default!;

    private readonly NewPasswordForm _setup = new();
    private readonly LoginForm _login = new();
    private readonly ResetPasswordForm _reset = new();
    private AuthMode _mode = AuthMode.Login;
    private string? _error, _recoveryCode;
    
    private bool _isVisible;

    private InputType PasswordType => _isVisible ? InputType.Text : InputType.Password;

    private string EyeIcon => _isVisible
        ? Icons.Material.Filled.VisibilityOff
        : Icons.Material.Filled.Visibility;

    private void ToggleVisibility() => _isVisible = !_isVisible;

    protected override Task OnInitializedAsync() => RunAsync(async () =>
    {
        if (!await Auth.HasPasswordAsync()) _mode = AuthMode.Setup;
    });

    private Task CreateAsync() => RunAsync(async () =>
    {
        _recoveryCode = await Auth.CreatePasswordAsync(_setup.Password);
        _mode = AuthMode.ShowCode;
    });

    private Task LoginAsync() => RunAsync(async () =>
    {
        if (!await Auth.LoginAsync(_login.Password)) _error = "Incorrect password.";
    });

    private Task ResetAsync() => RunAsync(async () =>
    {
        _recoveryCode = await Auth.ResetPasswordAsync(_reset.RecoveryCode, _reset.Password);
        if (_recoveryCode is null) _error = "Incorrect recovery code.";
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
        catch (Exception ex)
        {
            Logger.LogError(ex, "Authentication failed");
            _error = "Something went wrong. Please try again.";
        }
    }
}