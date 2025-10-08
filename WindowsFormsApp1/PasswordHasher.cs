using System;
using System.Security.Cryptography;
using System.Text;

public static class PasswordHasher
{
    // Размер соли в байтах
    private const int SaltSize = 16;

    // Размер хеша в байтах (для SHA-256 это 32 байта)
    private const int HashSize = 32;

    // Количество итераций для PBKDF2
    private const int Iterations = 10000;

    public static string HashPassword(string password)
    {
        // Генерируем случайную соль
        byte[] salt;
        new RNGCryptoServiceProvider().GetBytes(salt = new byte[SaltSize]);

        // Создаем хеш пароля с солью
        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations);
        var hash = pbkdf2.GetBytes(HashSize);

        // Комбинируем соль и хеш
        var hashBytes = new byte[SaltSize + HashSize];
        Array.Copy(salt, 0, hashBytes, 0, SaltSize);
        Array.Copy(hash, 0, hashBytes, SaltSize, HashSize);

        // Конвертируем в base64 для хранения
        var hashedPassword = Convert.ToBase64String(hashBytes);

        return hashedPassword;
    }

    public static bool VerifyPassword(string password, string hashedPassword)
    {
        // Конвертируем обратно в байты
        var hashBytes = Convert.FromBase64String(hashedPassword);

        // Извлекаем соль
        var salt = new byte[SaltSize];
        Array.Copy(hashBytes, 0, salt, 0, SaltSize);

        // Создаем хеш введенного пароля с извлеченной солью
        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations);
        var hash = pbkdf2.GetBytes(HashSize);

        // Сравниваем хеши
        for (int i = 0; i < HashSize; i++)
        {
            if (hashBytes[i + SaltSize] != hash[i])
            {
                return false;
            }
        }
        return true;
    }
}