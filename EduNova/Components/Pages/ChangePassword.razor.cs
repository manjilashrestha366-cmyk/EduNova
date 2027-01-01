using EduNova.Models.Forms;
using EduNova.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using MudBlazor;

namespace EduNova.Components.Pages;

public partial class ChangePassword
{
    [Inject] private IAuthService Auth { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;
    [Inject] private ILogger<ChangePassword> Logger { get; set; } = default!;

    private ChangePasswordForm _form = new();

    private async Task SaveAsync()
    {
        try
        {
            if (!await Auth.ChangePasswordAsync(_form.CurrentPassword, _form.Password))
            {
                Snackbar.Add("Current password is incorrect.", Severity.Error);
                return;
            }

            _form = new();
            Snackbar.Add("Password changed.", Severity.Success);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Password change failed");
            Snackbar.Add("Could not change the password.", Severity.Error);
        }
    }
}