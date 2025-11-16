using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace Core.Authorization;

public static class PasswordUtils
{
    private static readonly string AllowedChars = "0123456789abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ";
    private static readonly byte[] Salt = new byte[] { 0xFF, 0xA5, 0xB5, 0x19,
                                                           0xFE, 0xA6, 0xB6, 0x28,
                                                           0xFD, 0xA1, 0xB1, 0x37,
                                                           0xFC, 0xA2, 0xB2, 0x46 };

    public static string HashPassword(string password) =>
        Convert.ToBase64String(KeyDerivation.Pbkdf2(password, Salt, KeyDerivationPrf.HMACSHA256, 1000, 256 / 8));

    public static string GeneratePassword(int length)
    {
        Random randNum = new Random();
        char[] chars = new char[length];

        for (int i = 0; i < length; i++)
        {
            chars[i] = AllowedChars[(int)(AllowedChars.Length * randNum.NextDouble())];
        }

        return new string(chars);
    }
}