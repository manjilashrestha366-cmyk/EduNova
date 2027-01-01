using System.Security.Cryptography;

namespace EduNova.Services;

public static class PasswordHasher
{
    public static string CreateSalt() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));

    public static string Hash(string value, string salt) =>
        Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(
            value, Convert.FromBase64String(salt), 600_000,
            HashAlgorithmName.SHA256, 32));

    public static bool Verify(string value, string salt, string hash) =>
        CryptographicOperations.FixedTimeEquals(
            Convert.FromBase64String(Hash(value, salt)),
            Convert.FromBase64String(hash));
}