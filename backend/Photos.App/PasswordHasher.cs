using System.Text;
using System.Security.Cryptography;

namespace Photos.App;

public static class PasswordHasher
{
    private const int DefaultIteration = 100;

    public static string ComputeHash(string password)
    {
        return ComputeHash(password, DefaultIteration);
    }

    private static string ComputeHash(string password, int iteration)
    {
        if (iteration <= 0) return password;
        var byteValue = Encoding.UTF8.GetBytes(password);
        var byteHash = SHA256.HashData(byteValue);
        var hash = Convert.ToBase64String(byteHash);
        return ComputeHash(hash, iteration - 1);
    }
}

