using System;
using System.Security.Cryptography;
using System.IO;
using System.Text;
using System.Linq;

namespace DEMO_QLBS_.Tuan_07
{
    public static class EncryptionManager
    {
        private const int RsaKeySize = 2048;
        public static string RsaPublicKey = "<RSAKeyValue><Modulus>zYbrWMsW0uJ8uE7gUoRRC7BvqnFD2lT6gxzwJDSLWLdN7i/WwYN7nNge16vYufnIsNgQg9pIOtI4fPDPyciyG5opnWzJdjYl5b2F4P2X2S6fBpBiFc8a3JZAiVVVLb0BNoUFRbAWlVzZ9AWtyU8GZ/WIyRx3WXCIKKkY9ibEu0Vo5FG/TqPA1i+xTS6ic94ywUR4r/HNFMIGiMnMqfcq0DMaV2o3/WbIgoOnTz8bm6l1oB8G8Idf94hBP0pszuVCZI4pBQnUR0JDgPVAyEbRjy8JM2n81B6GU5KOQU97sW+2ULfQHbgreYY0QUF0R8lm+Vy/stAMWl/s7uM0dky2Gw==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        public static string RsaPrivateKey = "<RSAKeyValue><Modulus>zYbrWMsW0uJ8uE7gUoRRC7BvqnFD2lT6gxzwJDSLWLdN7i/WwYN7nNge16vYufnIsNgQg9pIOtI4fPDPyciyG5opnWzJdjYl5b2F4P2X2S6fBpBiFc8a3JZAiVVVLb0BNoUFRbAWlVzZ9AWtyU8GZ/WIyRx3WXCIKKkY9ibEu0Vo5FG/TqPA1i+xTS6ic94ywUR4r/HNFMIGiMnMqfcq0DMaV2o3/WbIgoOnTz8bm6l1oB8G8Idf94hBP0pszuVCZI4pBQnUR0JDgPVAyEbRjy8JM2n81B6GU5KOQU97sW+2ULfQHbgreYY0QUF0R8lm+Vy/stAMWl/s7uM0dky2Gw==</Modulus><Exponent>AQAB</Exponent><P>4b644nR4Al45ARYg5XD4gsrk1KpWqc8MHosRoHTplVCIer7AvEkQwhNjocaWAoZy5XVKOTwXlS84lXz8bvlJD3CUr4o9LscDLcfdpikCNtscbCHIWtscl2JOa+F8fZ5HN2HCHPh9+VcCyU1aHQe7/yxx1zQgGSe9nBqL3v1eYx8=</P><Q>6RKFbq2vH+7jCUy0A9pHFdlOCzad+KA1spnc5IbgRRN9tIkcXoY8WXZA1CV7cPFmpbV2q5fDvJDKMpB76aO2z9bKG7ULNClGbXydGS9/1GOEiPRrPOCu1IXvdjsvjlzWsjHp71Clp5aYfBBoHIOCMjpcEgP3CwWmgBWFVr506YU=</Q><DP>BWzW9qJD7BKlnhARFFKFtmb33uCFGqmeKfG/p7KHlo4L6Z9B9IRxAakDoPSr0D247yjFcuCt1GkBHB6X1nbpOZTEDf/tfn1L50LBYefkZLsZUMPzE7PmWQEEz3To0AAIyBzyVE3ogSCFMZ9JRh9Udkp0Je7bwp8A4IqGyAIgzZM=</DP><DQ>RdUazZKUigjVVY/5z72y1sUJMSroIfo+nIilOoN+5rN0UodSTLADnPplairg1XI+wx+fssICD5mCO6w2tEYtHBDK9YpFFRfY1i0kFMu6jTRUHYS+LLtVJrAKk24gTZNbcICsCtwrBg+FGIcB6qksdUgvFebCOjczL+VC0j62YNE=</DQ><InverseQ>ZCBFDHePD7wJqOvcBpMYI0aoZRhb/soY2rdjvAKuqJWCFyPPUbOtGnFB+uw57BxNUjERUu5Wl/iYRKn0arcHPpxMSUk5C4Pq11SNUqcRv/ZU5DqvnTPRhQP/5cHDnU/VwYr/LLS1Un/PKJoGsMGjXJYzL97yO4F/B9zimtkHjAU=</InverseQ><D>FTZTm/p6BJHzpWIerOWTJ82x+Llv81zJ7jZSYqo5p5JjrK2rUJWtcGat0DyIRcmN+RKTwcgJpGiGA/8mswDPwSGMIf9UW6sDBk8lPi9uOLAjIZ5NQUr6zsGDL6lq/SmAsovQG30tF4VZyWG8qgZJ9vjUgU061DRVGT06ok0mCN3VtspOmLDT+/nXRGC2R4b3CQED8HkYqbQtznyXTVbH8iJAsH40AMoNnDIM+tt/exK+dBafFq57WSehdo7kHrI6JIz69KoedId9daB/M3Xvsei4ErvGe1g4ZdN7YNytbvfKVcidEZezJPW+aiR7f3IuuU2cvVXQQLRMuyUZUU2uoQ==</D></RSAKeyValue>";
        
        public static string RsaEncrypt(byte[] dataToEncrypt)
        {
            using (var rsa = new RSACryptoServiceProvider(RsaKeySize))
            {
                try
                {
                    rsa.FromXmlString(RsaPublicKey);
                    byte[] encryptedData = rsa.Encrypt(dataToEncrypt, true);
                    return Convert.ToBase64String(encryptedData);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("RSA Encrypt Error: " + ex.Message);
                    return null;
                }
            }
        }

        // Giải mã data (Khóa AES + IV) bằng Khóa Bí mật RSA
        public static byte[] RsaDecrypt(string base64EncryptedData)
        {
            using (var rsa = new RSACryptoServiceProvider(RsaKeySize))
            {
                try
                {
                    rsa.FromXmlString(RsaPrivateKey);
                    byte[] encryptedData = Convert.FromBase64String(base64EncryptedData);
                    byte[] decryptedData = rsa.Decrypt(encryptedData, true);
                    return decryptedData; // Kết quả: Khóa AES và IV gốc (32 bytes)
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("RSA Decrypt Error: " + ex.Message);
                    return null;
                }
            }
        }
        #region 2.
        // 2. MÃ HÓA ĐỐI XỨNG (AES) ------------------------------------------

        // Mã hóa Lương. Trả về: Tuple<Bản mã Base64, Khóa AES gốc, IV gốc>
        public static Tuple<string, byte[], byte[]> AesEncrypt(string plainText)
        {
            using (Aes aesAlg = Aes.Create())
            {
                // Cấu hình AES128-CBC-PKCS7 (tương thích với Oracle)
                aesAlg.KeySize = 128;
                aesAlg.Mode = CipherMode.CBC;
                aesAlg.Padding = PaddingMode.PKCS7;

                byte[] key = aesAlg.Key;
                byte[] iv = aesAlg.IV;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(key, iv);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(plainText);
                        }
                        string cipherBase64 = Convert.ToBase64String(msEncrypt.ToArray());

                        return new Tuple<string, byte[], byte[]>(cipherBase64, key, iv);
                    }
                }
            }
        }
        #endregion

        #region 3.
        public static string AesDecryptWithKeyAndIV(string cipherTextBase64, byte[] key, byte[] iv)
        {
            using (Aes aesAlg = Aes.Create())
            {
                try
                {
                    // Cấu hình AES128-CBC-PKCS7 (PHẢI KHỚP với Encrypt và Oracle)
                    aesAlg.KeySize = 128;
                    aesAlg.Mode = CipherMode.CBC;
                    aesAlg.Padding = PaddingMode.PKCS7;
                    aesAlg.Key = key;
                    aesAlg.IV = iv;

                    ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                    using (MemoryStream msDecrypt = new MemoryStream(Convert.FromBase64String(cipherTextBase64)))
                    {
                        using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                            {
                                return srDecrypt.ReadToEnd();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("AES Decrypt Error (Hybrid): " + ex.Message);
                    return "LỖI GIẢI MÃ: " + ex.Message;
                }
            }
        }
        #endregion
    }
}