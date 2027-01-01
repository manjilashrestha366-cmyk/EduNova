using System.Security.Cryptography;
using System.Text.Json;

namespace EduNova.Services;

/// <summary>Keeps the teacher's hashed login in secure storage.</summary>
public class AuthService : IAuthService
{
    private const string StorageKey = "edunova_credentials";

    private sealed record Credentials(string Salt, string PasswordHash, string CodeHash);

    public bool IsLoggedIn { get; private set; }
    public event Action? StateChanged;

    public async Task<bool> HasPasswordAsync() => await LoadAsync() is not null;

    public async Task<string> CreatePasswordAsync(string password)
    {
        var code = Convert.ToHexString(RandomNumberGenerator.GetBytes(6));
        var salt = PasswordHasher.CreateSalt();
        await SaveAsync(new Credentials(salt,
            await HashAsync(password, salt), await HashAsync(code, salt)));
        return code;
    }

    public async Task<bool> LoginAsync(string password)
    {
        var saved = await LoadAsync();
        if (saved is null || !await VerifyAsync(password, saved.Salt, saved.PasswordHash))
            return false;

        CompleteSetup();
        return true;
    }

    public async Task<bool> ChangePasswordAsync(string current, string newPassword)
    {
        var saved = await LoadAsync();
        if (saved is null || !await VerifyAsync(current, saved.Salt, saved.PasswordHash))
            return false;

        await SaveAsync(saved with { PasswordHash = await HashAsync(newPassword, saved.Salt) });
        return true;
    }

    public async Task<string?> ResetPasswordAsync(string code, string newPassword)
    {
        var saved = await LoadAsync();
        var entered = code.Trim().ToUpperInvariant();
        if (saved is null || !await VerifyAsync(entered, saved.Salt, saved.CodeHash))
            return null;

        return await CreatePasswordAsync(newPassword);
    }

    public void CompleteSetup() => SetLoggedIn(true);

    public void Logout() => SetLoggedIn(false);

    private void SetLoggedIn(bool value)
    {
        IsLoggedIn = value;
        StateChanged?.Invoke();
    }

    private static async Task<Credentials?> LoadAsync()
    {
        var json = await SecureStorage.Default.GetAsync(StorageKey);
        return json is null ? null : JsonSerializer.Deserialize<Credentials>(json);
    }

    private static Task SaveAsync(Credentials credentials) =>
        SecureStorage.Default.SetAsync(StorageKey, JsonSerializer.Serialize(credentials));

    private static Task<string> HashAsync(string value, string salt) =>
        Task.Run(() => PasswordHasher.Hash(value, salt));

    private static Task<bool> VerifyAsync(string value, string salt, string hash) =>
        Task.Run(() => PasswordHasher.Verify(value, salt, hash));
}