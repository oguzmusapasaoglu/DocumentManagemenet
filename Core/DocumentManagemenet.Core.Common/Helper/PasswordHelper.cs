using Microsoft.AspNetCore.Cryptography.KeyDerivation;

using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace DocumentManagemenet.Core.Common.Helper;
public class PasswordHelper
{
    // Define character sets.
    const string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    const string lowercase = "abcdefghijklmnopqrstuvwxyz";
    const string digits = "0123456789";
    const string special = "! @ # $ % ^ & * ( ) _ - +";
    public const int PasswordExpirationDay = 90;
    public static string GeneratePassword(int passwordSize = 12)
    {
        if (passwordSize < 8)
            throw new ArgumentException("Password length must be at least 8 characters.");

        // Ensure at least one character from each category is included.
        char[] password = new char[passwordSize];
        using (var rng = RandomNumberGenerator.Create())
        {
            password[0] = GetRandomChar(uppercase.ToCharArray(), rng);
            password[1] = GetRandomChar(lowercase.ToCharArray(), rng);
            password[2] = GetRandomChar(digits.ToCharArray(), rng);
            password[3] = GetRandomChar(special.ToCharArray(), rng);

            // Fill the remaining characters with random selections from all character sets.
            string allChars = uppercase + lowercase + digits + special;
            for (int i = 4; i < passwordSize; i++)
                password[i] = GetRandomChar(allChars.ToCharArray(), rng);

            // Shuffle the password to ensure randomness.
            Shuffle(password, rng);
        }
        return password.ToString();
    }

    public static string GenerateApprovalCode(int length = 8)
    {
        if (length < 8)
            return string.Empty;

        // Ensure at least one character from each category is included.
        char[] approvalCode = new char[length];
        using (var rng = RandomNumberGenerator.Create())
        {
            approvalCode[0] = GetRandomChar(uppercase.ToCharArray(), rng);
            approvalCode[1] = GetRandomChar(lowercase.ToCharArray(), rng);
            approvalCode[2] = GetRandomChar(digits.ToCharArray(), rng);

            // Fill the remaining characters with random selections from all character sets.
            string allChars = uppercase + lowercase + digits;
            for (int i = 4; i < length; i++)
            {
                approvalCode[i] = GetRandomChar(allChars.ToCharArray(), rng);
            }

            // Shuffle the password to ensure randomness.
            Shuffle(approvalCode, rng);
        }
        return new string(approvalCode);
    }

    private static char GetRandomChar(char[] chars, RandomNumberGenerator rng)
    {
        var data = new byte[4];
        rng.GetBytes(data);
        var randomValue = BitConverter.ToUInt32(data, 0) % chars.Length;
        return chars[randomValue];
    }

    private static void Shuffle(char[] array, RandomNumberGenerator rng)
    {
        int n = array.Length;
        while (n > 1)
        {
            byte[] box = new byte[4];
            do rng.GetBytes(box);
            while (!(BitConverter.ToUInt32(box, 0) < n * (uint.MaxValue / n)));
            int k = (int)(BitConverter.ToUInt32(box, 0) % n);
            n--;
            (array[n], array[k]) = (array[k], array[n]);
        }
    }

    public static string HashPassword(string password)
    {
        var valueBytes = KeyDerivation.Pbkdf2(
                                 password: password,
                                 salt: Encoding.UTF8.GetBytes(password),
                                 prf: KeyDerivationPrf.HMACSHA512,
                                 iterationCount: 10000,
                                 numBytesRequested: 256 / 8);

        return Convert.ToBase64String(valueBytes);
    }

    public static bool PasswordValidator(string password)
    {
        if (password.Length < 10 || password.Length > 30)
            return false;

        if (!new Regex(@".*[-._!#%&,:;<>=@~`{|}\/'\$\*\+\?\^]").Match(password).Success
            && !new Regex(@".*[0-9]").Match(password).Success
            && !new Regex(@".*[A-Z]").Match(password).Success
            && !new Regex(@".*[a-z]").Match(password).Success)
            return false;
        return true;
    }

    public static bool IsPasswordStrong(string password) =>
      password.Length >= 8 &&
      Regex.IsMatch(password, @"[A-Z]") &&
      Regex.IsMatch(password, @"[a-z]") &&
      Regex.IsMatch(password, @"[0-9]") &&
      Regex.IsMatch(password, @"[\W_]");

    public static bool VerifyPassword(string password, string storedHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
            return false;

        var computedHash = HashPassword(password);

        return CryptographicOperations.FixedTimeEquals(
            Convert.FromBase64String(computedHash),
            Convert.FromBase64String(storedHash)
        );
    }
}