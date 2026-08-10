using Syncortex.EdTech.Services.User.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Syncortex.EdTech.Services.User
{
    public class PasswordHasherService : IPasswordHasherService
    {
        //public string HashPassword(string password)
        //{
        //    // Generate a random salt
        //    string salt = BCrypt.Net.BCrypt.GenerateSalt();

        //    // Hash the password with the salt
        //    string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password, salt);

        //    return hashedPassword;
        //}

        //public bool VerifyPassword(string password, string hashedPassword)
        //{
        //    // Verify the password against the stored hash
        //    return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        //}

        private static readonly byte[] EncryptionKey = new byte[16] { 0x01, 0x23, 0x45, 0x67, 0x89, 0xAB, 0xCD, 0xEF, 0xFE, 0xDC, 0xBA, 0x98, 0x76, 0x54, 0x32, 0x10 };
        private static readonly byte[] EncryptionIV = new byte[16] { 0x11, 0x22, 0x33, 0x44, 0x55, 0x66, 0x77, 0x88, 0x99, 0xAA, 0xBB, 0xCC, 0xDD, 0xEE, 0xFF, 0x00 };

        public  string EncryptPassword(string password)
        {
            byte[] encryptedBytes;

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = EncryptionKey;
                aesAlg.IV = EncryptionIV;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        byte[] plainBytes = Encoding.UTF8.GetBytes(password);
                        cryptoStream.Write(plainBytes, 0, plainBytes.Length);
                    }

                    encryptedBytes = memoryStream.ToArray();
                }
            }

            return Convert.ToBase64String(encryptedBytes);
        }

        public  string DecryptPassword(string encryptedPassword)
        {
            byte[] encryptedBytes = Convert.FromBase64String(encryptedPassword);
            byte[] decryptedBytes;

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = EncryptionKey;
                aesAlg.IV = EncryptionIV;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream memoryStream = new MemoryStream(encryptedBytes))
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader streamReader = new StreamReader(cryptoStream))
                        {
                            decryptedBytes = Encoding.UTF8.GetBytes(streamReader.ReadToEnd());
                        }
                    }
                }
            }

            return Encoding.UTF8.GetString(decryptedBytes);
        }


    }
}
