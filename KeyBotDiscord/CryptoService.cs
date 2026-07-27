using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace KeyBotDiscord.Services
{
    public static class CryptoService
    {
        private static readonly string senha = "MinhaSenhaSecreta123";

        public static string Criptografar(string texto)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(texto);

            using (Aes aes = Aes.Create())
            {
                using (Rfc2898DeriveBytes chave = new Rfc2898DeriveBytes(
                    senha,
                    Encoding.UTF8.GetBytes("salt12345"),
                    10000,
                    HashAlgorithmName.SHA256))
                {
                    aes.Key = chave.GetBytes(32);
                    aes.IV = chave.GetBytes(16);

                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(
                            ms,
                            aes.CreateEncryptor(),
                            CryptoStreamMode.Write))
                        {
                            cs.Write(bytes, 0, bytes.Length);
                            cs.FlushFinalBlock();

                            return Convert.ToBase64String(ms.ToArray());
                        }
                    }
                }
            }
        }


        public static string Descriptografar(string texto)
        {
            byte[] bytes = Convert.FromBase64String(texto);

            using (Aes aes = Aes.Create())
            {
                using (Rfc2898DeriveBytes chave = new Rfc2898DeriveBytes(
                    senha,
                    Encoding.UTF8.GetBytes("salt12345"),
                    10000,
                    HashAlgorithmName.SHA256))
                {
                    aes.Key = chave.GetBytes(32);
                    aes.IV = chave.GetBytes(16);

                    using (MemoryStream ms = new MemoryStream(bytes))
                    {
                        using (CryptoStream cs = new CryptoStream(
                            ms,
                            aes.CreateDecryptor(),
                            CryptoStreamMode.Read))
                        {
                            using (StreamReader sr = new StreamReader(cs))
                            {
                                return sr.ReadToEnd();
                            }
                        }
                    }
                }
            }
        }
    }
}