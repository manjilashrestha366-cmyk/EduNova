using System.Security.Cryptography;
using EduNova.Data;
using EduNova.Models;

namespace EduNova.Services;

public class AuthService(AppDatabase database) : IAuthService
{
    private Teacher? _pending;

    public Teacher? CurrentTeacher { get; private set; }
    public bool IsLoggedIn => CurrentTeacher is not null;
    public event Action? StateChanged;

    public async Task<string> RegisterAsync(string name, string username, string password)
    {
        if (await FindAsync(username) is not null)
            throw new InvalidOperationException("This username is already taken.");

        var teacher = new Teacher { Name = name.Trim(), Username = Normalize(username) };
        var code = await SetCredentialsAsync(teacher, password);
        var db = await database.GetConnectionAsync();
        await db.InsertAsync(teacher);
        _pending = teacher;
        return code;
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        var teacher = await FindAsync(username);
        if (teacher is null || !await VerifyAsync(password, teacher.PasswordSalt, teacher.PasswordHash))
            return false;

        _pending = teacher;
        CompleteSetup();
        return true;
    }

    public async Task<bool> ChangePasswordAsync(string current, string newPassword)
    {
        var teacher = CurrentTeacher;
        if (teacher is null || !await VerifyAsync(current, teacher.PasswordSalt, teacher.PasswordHash))
            return false;

        teacher.PasswordHash = await HashAsync(newPassword, teacher.PasswordSalt);
        var db = await database.GetConnectionAsync();
        await db.UpdateAsync(teacher);
        return true;
    }

    public async Task<string?> ResetPasswordAsync(string username, string code, string newPassword)
    {
        var teacher = await FindAsync(username);
        var entered = code.Trim().ToUpperInvariant();
        if (teacher is null || !await VerifyAsync(entered, teacher.PasswordSalt, teacher.RecoveryCodeHash))
            return null;

        var newCode = await SetCredentialsAsync(teacher, newPassword);
        var db = await database.GetConnectionAsync();
        await db.UpdateAsync(teacher);
        _pending = teacher;
        return newCode;
    }

    public void CompleteSetup()
    {
        CurrentTeacher = _pending;
        _pending = null;
        StateChanged?.Invoke();
    }

    public void Logout()
    {
        CurrentTeacher = null;
        StateChanged?.Invoke();
    }

    private static string Normalize(string username) => username.Trim().ToLowerInvariant();

    private async Task<Teacher?> FindAsync(string username)
    {
        var name = Normalize(username);
        var db = await database.GetConnectionAsync();
        return await db.Table<Teacher>().Where(t => t.Username == name).FirstOrDefaultAsync();
    }

    private static async Task<string> SetCredentialsAsync(Teacher teacher, string password)
    {
        var code = Convert.ToHexString(RandomNumberGenerator.GetBytes(6));
        teacher.PasswordSalt = PasswordHasher.CreateSalt();
        teacher.PasswordHash = await HashAsync(password, teacher.PasswordSalt);
        teacher.RecoveryCodeHash = await HashAsync(code, teacher.PasswordSalt);
        return code;
    }

    private static Task<string> HashAsync(string value, string salt) =>
        Task.Run(() => PasswordHasher.Hash(value, salt));

    private static Task<bool> VerifyAsync(string value, string salt, string hash) =>
        Task.Run(() => PasswordHasher.Verify(value, salt, hash));
}