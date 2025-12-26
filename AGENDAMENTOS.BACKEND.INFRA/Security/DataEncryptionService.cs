using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
//using System.Runtime.Intrinsics.Arm;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using AGENDAMENTOS.BACKEND.APPLICATION.Services.Security;


namespace AGENDAMENTOS.BACKEND.INFRA.Security
{
    public class DataEncryptionService : IDataEncryptionService
    {
        private readonly
        string _key;

        public DataEncryptionService(string key)
        {
            _key = key.PadRight(32).Substring(0, 32);
        }

        public string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
            {
                return plainText;
            }
            using var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(_key);
            aes.GenerateIV();
            var iv = aes.IV;

            using var encryptor = aes.CreateEncryptor(aes.Key, iv);
            var plainBytes = Encoding.UTF8.GetBytes(plainText);

            var encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            var combined = new byte[iv.Length + encryptedBytes.Length];
            Buffer.BlockCopy(iv, 0, combined, 0, iv.Length);
            Buffer.BlockCopy(encryptedBytes, 0, combined, iv.Length, encryptedBytes.Length);

            return Convert.ToBase64String(combined);
        }

        public string Decrypt(string encryptedText)
        {
            if (string.IsNullOrEmpty(encryptedText))
            {
                return encryptedText;
            }

            var fullCipher = Convert.FromBase64String(encryptedText);
            using var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(_key);

            var iv = new byte[aes.BlockSize / 8];
            var cipher = new byte[fullCipher.Length - iv.Length];
            
            Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length);
            Buffer.BlockCopy(fullCipher, iv.Length, cipher, 0, cipher.Length);
            aes.IV = iv;

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            var decryptedBytes = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);
            return Encoding.UTF8.GetString(decryptedBytes);

        
        }
    }
}