using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public static class EncryptionHelper
{
    private static readonly string EncryptionKey = "EV-Diag$2025SecureKey#Encrypt!";
    private static readonly byte[] Salt = Encoding.UTF8.GetBytes("EV-Diag-Salt");

    public static string EncryptString(string plainText)
    {
        using var aes = Aes.Create();
        var key = new Rfc2898DeriveBytes(EncryptionKey, Salt, 10000);
        aes.Key = key.GetBytes(32);
        aes.IV = key.GetBytes(16);

        using var encryptor = aes.CreateEncryptor();
        using var ms = new MemoryStream();
        using var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
        using (var sw = new StreamWriter(cs))
            sw.Write(plainText);

        return Convert.ToBase64String(ms.ToArray());
    }

    public static string DecryptString(string encryptedText)
    {
        using var aes = Aes.Create();
        var key = new Rfc2898DeriveBytes(EncryptionKey, Salt, 10000);
        aes.Key = key.GetBytes(32);
        aes.IV = key.GetBytes(16);

        using var decryptor = aes.CreateDecryptor();
        using var ms = new MemoryStream(Convert.FromBase64String(encryptedText));
        using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
        using var sr = new StreamReader(cs);

        return sr.ReadToEnd();
    }
}
