namespace EduNova.Services;

public interface IAuthService
{
    bool IsLoggedIn { get; }
    event Action? StateChanged;
    Task<bool> HasPasswordAsync();
    Task<string> CreatePasswordAsync(string password);
    Task<bool> LoginAsync(string password);
    Task<bool> ChangePasswordAsync(string current, string newPassword);
    Task<string?> ResetPasswordAsync(string code, string newPassword);
    void CompleteSetup();
    void Logout();
}