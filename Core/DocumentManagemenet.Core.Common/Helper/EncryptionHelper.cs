using System.Text;
using System.Security.Cryptography;

namespace DocumentManagemenet.Core.Common.Helper;

public static class EncryptionHelper
{
    public static string EncryptString(string key, string plainText)
    {
        byte[] iv = new byte[32];
        byte[] array;

        using (Aes aes = Aes.Create())
        {
            aes.BlockSize = 128;
            aes.KeySize = 256;

            aes.Key = Encoding.UTF8.GetBytes(key);
            aes.IV = iv;

            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

            using MemoryStream memoryStream = new();
            using CryptoStream cryptoStream = new(memoryStream, encryptor, CryptoStreamMode.Write);
            using (StreamWriter streamWriter = new(cryptoStream))
                streamWriter.Write(plainText);

            array = memoryStream.ToArray();
        }
        var returnData = Convert.ToBase64String(array);
        return returnData.ReplaceData();
    }

    private static string ReplaceData(this string data)
    {
        if (data.Contains("+"))
            data = data.Replace("+", "-");
        if (data.Contains("/"))
            data = data.Replace("/", "_");
        if (data.Contains("="))
            data = data.Replace("=", ".");
        return data;
    }

    public static string DecryptString(string key, string cipherText)
    {
        string decryptedText = string.Empty;
        byte[] iv = new byte[32];
        byte[] buffer = Convert.FromBase64String(cipherText);

        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(key);
            aes.IV = iv;
            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

            using MemoryStream memoryStream = new(buffer);
            using CryptoStream cryptoStream = new(memoryStream, decryptor, CryptoStreamMode.Read);
            using StreamReader streamReader = new(cryptoStream);
            decryptedText = streamReader.ReadToEnd();
        }

        return decryptedText;
    }
}