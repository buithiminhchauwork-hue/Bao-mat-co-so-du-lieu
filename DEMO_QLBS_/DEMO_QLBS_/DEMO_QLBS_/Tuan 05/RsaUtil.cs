using System;
using System.IO;
using System.Text;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;

namespace DEMO_QLBS_.Tuan_05
{
    /// <summary>
    /// Hỗ trợ mã hóa RSA & Chữ ký số (dùng BouncyCastle).
    /// - EncryptWithPublic  : Mã hóa (RSA) bằng khóa công khai → Base64
    /// - DecryptWithPrivate : Giải mã (RSA) bằng khóa bí mật
    /// - SignData           : Ký dữ liệu (SHA256withRSA) → Base64
    /// - VerifySignature    : Xác minh chữ ký số
    /// </summary>
    public static class RsaUtil
    {
        //  CẶP KHÓA RSA MẪU (2048 bit) – nhóm có thể thay bằng key riêng
        private const string PUBLIC_KEY_PEM = @"-----BEGIN PUBLIC KEY-----
MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA2bbB9LEA3zK+2T8t0vS6
NsPRvw7QPfQno0xsM18KKY6SMP1Way81h5/53SZkq8DRvWXpwpkSPZVwT6ncNaEo
r9sTwNt6eMdTyotzdNFBMlhciQLmH48C2ylb8BsiATNZaqBs3QdUm9R69N9aLGDr
+ZpQSs+Ne17YUU53VNttQLEakGLaD9jj24VwlUopVk76BQ/l4NwoAMwkmmCo2xEP
SIEy7lxUEN5lc9cwqoG0+5eougza2MEpTtHRp0mv1JatfnwjczxM1p3tbXSZOR0Y
JEtPx2mYAmH8QGheui+5d2A/K1nHuK57Qyoliq4kZSAG054fUog5JHiJ3BBJE+N1
hwIDAQAB
-----END PUBLIC KEY-----";

        private const string PRIVATE_KEY_PEM = @"-----BEGIN RSA PRIVATE KEY-----
MIIEowIBAAKCAQEA2bbB9LEA3zK+2T8t0vS6NsPRvw7QPfQno0xsM18KKY6SMP1W
ay81h5/53SZkq8DRvWXpwpkSPZVwT6ncNaEor9sTwNt6eMdTyotzdNFBMlhciQLm
H48C2ylb8BsiATNZaqBs3QdUm9R69N9aLGDr+ZpQSs+Ne17YUU53VNttQLEakGLa
D9jj24VwlUopVk76BQ/l4NwoAMwkmmCo2xEPSIEy7lxUEN5lc9cwqoG0+5eougza
2MEpTtHRp0mv1JatfnwjczxM1p3tbXSZOR0YJEtPx2mYAmH8QGheui+5d2A/K1nH
uK57Qyoliq4kZSAG054fUog5JHiJ3BBJE+N1hwIDAQABAoIBAEqUMmjR4YyT45Cj
9dyX/NoZxlX+ixNN+e4UldQbMG3/6tBhWCMrbtjg0kURi9bSHIcWzDbfHMJ/2JNR
ip/MbxWepGuiQ5fwICH4FzrjG8RVRI2ispYI9V+CEX50rPdgUbcW8XPduPwQk3Yi
tM8S/ILqe6rE4qBqYwunJ3WoHQrVfn3KB9U3j2rGiJaBKLvpoBSJkv+UnKihv/o3
o8uj0u24aC8tfxXPBNVVtMdztYcKtOp9fFCyKD4RMO29lhSGq0UIEZDtRLrNixHg
1edreNcwpPUaP/tnxax3XPWhclCO40UC7/AT8mJJ0pCDcT4OsNXMt2Y4JAnq16Hq
pubcPYECgYEA4+oVktbHO6KxiBMAloqQFNZuXygSeSKz+N7/RYuneoekROMdcXCG
mocTxd46z3qwYBRJsi/zZ1Mcy4mya32yId1Le6wz+NrMAvHqReyPxXS1MB0w7whR
3ML9sLL6PucoH3W6aw8zZBuhUi4cNnejgdGOrVxvpObvYKPClERgLCECgYEA9Iri
AIJl35GixJ91nvZSIeP3oAYJeCn9KUrEgPGXh3ZogU772s/NMR2V2VlxJTFaRfct
D9JClVlPdNRJKFraPUVVhrhKSaD6yUKveq63mlAOlaT8JIuAS2l45QaFJD3gAKYF
S4XhsMByq8n4snRoqv9lqXAu25m1Yy9KtZdxLKcCgYBF/37gulY2WqFryWpE0gmu
XK1JTGVgDuh3ZwW/tkSZvU8WWSqRzJ2KmDHac4ZccrH40EJSF6gJ89zEJmZF3TT4
cZ7dPOY5Z/mAbgwlraH6Yv3C6TQ+Na/uvXRs8IsrBpOsFdxLRT/jXxkMxFyl3di5
5kKLu/gODV83rxPztYxUAQKBgC2zpvkhZZiaxyioBHto3YCn8idd+XcTodSNvJu8
iu0uG+nOsRL7swVy2gZ8yMCCsLRStYE3cmom/sp+wg1grVi2FH3RA1EvXK8wX0s2
S+ny/EbLRrQtvhRZ6dYjmc5kIfD9FhA/PSajUMr6PBhd2RHcGUvJQ3iXCWc392Zo
nyYRAoGBAISKJBYm7NxOrh2V4omuidiRP7v+cAgONMKPajY2J7VgRclunjDMI8Li
ZVmzIwONbiMg+qpw+vbQcKRG9fbzIudjVHsjlzEcgpE956Q1uMYZuikMugny6ljs
WINT9TTlW9tw/i8AkpWkLBLy8FVdUapBzxh1Frqzeul6GUQdgpM0
-----END RSA PRIVATE KEY-----";

        private static readonly AsymmetricKeyParameter PublicKey;
        private static readonly AsymmetricKeyParameter PrivateKey;

        static RsaUtil()
        {
            // Load public key
            using (var reader = new StringReader(PUBLIC_KEY_PEM))
            {
                var pemReader = new PemReader(reader);
                PublicKey = (AsymmetricKeyParameter)pemReader.ReadObject();
            }

            // Load private key
            using (var reader = new StringReader(PRIVATE_KEY_PEM))
            {
                var pemReader = new PemReader(reader);
                var keyObject = pemReader.ReadObject();

                if (keyObject is AsymmetricCipherKeyPair kp)
                    PrivateKey = kp.Private;
                else
                    PrivateKey = (AsymmetricKeyParameter)keyObject;
            }
        }

        /// <summary>
        /// Mã hóa RSA bằng khóa công khai → Base64
        /// </summary>
        public static string EncryptWithPublic(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return null;

            var data = Encoding.UTF8.GetBytes(plainText);

            var cipher = CipherUtilities.GetCipher("RSA/ECB/PKCS1Padding");
            cipher.Init(true, PublicKey); // true = Encrypt

            var encrypted = cipher.DoFinal(data);
            return Convert.ToBase64String(encrypted);
        }

        /// <summary>
        /// Giải mã RSA bằng khóa bí mật (dùng cho ADMIN)
        /// </summary>
        public static string DecryptWithPrivate(string cipherBase64)
        {
            if (string.IsNullOrEmpty(cipherBase64))
                return null;

            var cipherBytes = Convert.FromBase64String(cipherBase64);

            var cipher = CipherUtilities.GetCipher("RSA/ECB/PKCS1Padding");
            cipher.Init(false, PrivateKey); // false = Decrypt

            var decrypted = cipher.DoFinal(cipherBytes);
            return Encoding.UTF8.GetString(decrypted);
        }

        /// <summary>
        /// Ký dữ liệu bằng SHA256withRSA → trả về chữ ký (Base64)
        /// Dùng cho: SV2 ký MaSach|GiaBan|GiaVon
        /// </summary>
        public static string SignData(string data)
        {
            var bytes = Encoding.UTF8.GetBytes(data);

            var signer = SignerUtilities.GetSigner("SHA256withRSA");
            signer.Init(true, PrivateKey); // true = sign
            signer.BlockUpdate(bytes, 0, bytes.Length);
            var sig = signer.GenerateSignature();

            return Convert.ToBase64String(sig);
        }

        /// <summary>
        /// Xác minh chữ ký số bằng khóa công khai
        /// </summary>
        public static bool VerifySignature(string data, string signatureBase64)
        {
            if (string.IsNullOrEmpty(signatureBase64))
                return false;

            var dataBytes = Encoding.UTF8.GetBytes(data);
            var sigBytes = Convert.FromBase64String(signatureBase64);

            var verifier = SignerUtilities.GetSigner("SHA256withRSA");
            verifier.Init(false, PublicKey); // false = verify
            verifier.BlockUpdate(dataBytes, 0, dataBytes.Length);

            return verifier.VerifySignature(sigBytes);
        }
    }
}

