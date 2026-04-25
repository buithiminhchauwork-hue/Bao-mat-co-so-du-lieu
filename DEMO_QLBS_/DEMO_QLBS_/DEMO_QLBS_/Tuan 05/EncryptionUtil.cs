using System.Security.Cryptography;
using System.Text;
using System;

public class EncryptionUtil
{
    private static string key = "1234567891234567"; // 16 bytes
    private static string iv = "1111222233334444"; // 16 bytes

    public static string EncryptAES(string plainText)
    {
        byte[] byteKey = Encoding.UTF8.GetBytes(key);
        byte[] byteIV = Encoding.UTF8.GetBytes(iv);

        using (Aes aes = Aes.Create())
        {
            // SỬA: Đảm bảo KeySize là 128 bit
            aes.KeySize = 128;

            aes.Key = byteKey;
            aes.IV = byteIV;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using (var encryptor = aes.CreateEncryptor())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] encryptedBytes = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);

                return Convert.ToBase64String(encryptedBytes);
            }
        }
    }

    public static string DecryptAES(string cipherText)
    {
        byte[] byteKey = Encoding.UTF8.GetBytes(key);
        byte[] byteIV = Encoding.UTF8.GetBytes(iv);

        using (Aes aes = Aes.Create())
        {
            // SỬA: Đảm bảo KeySize là 128 bit
            aes.KeySize = 128;

            aes.Key = byteKey;
            aes.IV = byteIV;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using (var decryptor = aes.CreateDecryptor())
            {
                byte[] encryptedBytes = Convert.FromBase64String(cipherText);
                byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);

                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }
    }
}