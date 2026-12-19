using MiniSchool.Application.Interfaces;
using System.Security.Cryptography;

namespace MiniSchool.Infrastructure.Services;


// Password ko database mein seedha nahi, hash bana kar rakhta hai (PBKDF2).
// Format: iterations.salt.hash

public class PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;      // 16 bytes ka random salt
    private const int KeySize = 32;       // 32 bytes ka hash
    private const int Iterations = 100_000;

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var key = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);

        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
    }

    public bool Verify(string password, string passwordHash)
    {
        var parts = passwordHash.Split('.');
        if (parts.Length != 3)
            return false;

        var iterations = int.Parse(parts[0]);
        var salt = Convert.FromBase64String(parts[1]);
        var expected = Convert.FromBase64String(parts[2]);

        var actual = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);

        // Time-safe comparison: timing attack se bachav
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
