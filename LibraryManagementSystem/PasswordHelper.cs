using System;
using System.Security.Cryptography;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Provides password hashing and verification using SHA256 with a random salt.
    /// </summary>
    public static class PasswordHelper
    {
        private const int SaltSize = 16; // 128-bit salt

        /// <summary>
        /// Hashes a plain-text password with a random salt.
        /// Returns a string in the format: base64(salt):base64(hash)
        /// </summary>
        public static string HashPassword(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            byte[] hash = ComputeHash(password, salt);

            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Verifies a plain-text password against a stored hash string.
        /// </summary>
        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash) || !storedHash.Contains(":"))
                return false;

            string[] parts = storedHash.Split(':');
            if (parts.Length != 2)
                return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expectedHash = Convert.FromBase64String(parts[1]);
            byte[] actualHash = ComputeHash(password, salt);

            if (expectedHash.Length != actualHash.Length)
                return false;

            for (int i = 0; i < expectedHash.Length; i++)
            {
                if (expectedHash[i] != actualHash[i])
                    return false;
            }

            return true;
        }

        private static byte[] ComputeHash(string password, byte[] salt)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] passwordBytes = System.Text.Encoding.UTF8.GetBytes(password);
                byte[] saltedPassword = new byte[passwordBytes.Length + salt.Length];
                Buffer.BlockCopy(passwordBytes, 0, saltedPassword, 0, passwordBytes.Length);
                Buffer.BlockCopy(salt, 0, saltedPassword, passwordBytes.Length, salt.Length);
                return sha256.ComputeHash(saltedPassword);
            }
        }
    }
}
