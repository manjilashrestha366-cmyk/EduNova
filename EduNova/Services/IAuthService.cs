using EduNova.Models;

namespace EduNova.Services;

public interface IAuthService
{
    Teacher? CurrentTeacher { get; }
    bool IsLoggedIn { get; }
    event Action? StateChanged;
    Task<string> RegisterAsync(string name, string username, string password);
    Task<bool> LoginAsync(string username, string password);
    Task<bool> ChangePasswordAsync(string current, string newPassword);
    Task<string?> ResetPasswordAsync(string username, string code, string newPassword);
    void CompleteSetup();
    void Logout();
}