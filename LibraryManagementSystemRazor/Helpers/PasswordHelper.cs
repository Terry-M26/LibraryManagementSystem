using System.Security.Cryptography;
using System.Text;

namespace LibraryManagementSystemRazor.Helpers
{
    public static class PasswordHelper
    {
        private const int SaltSize = 16;

        public static string HashPassword(string password)
        {
            byte[] salt = new byte[SaltSize];
            RandomNumberGenerator.Fill(salt);
            byte[] hash = ComputeHash(password, salt);
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash) || !storedHash.Contains(':'))
                return false;

            string[] parts = storedHash.Split(':');
            if (parts.Length != 2) return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expectedHash = Convert.FromBase64String(parts[1]);
            byte[] actualHash = ComputeHash(password, salt);

            if (expectedHash.Length != actualHash.Length) return false;
            for (int i = 0; i < expectedHash.Length; i++)
                if (expectedHash[i] != actualHash[i]) return false;

            return true;
        }

        private static byte[] ComputeHash(string password, byte[] salt)
        {
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[] saltedPassword = new byte[passwordBytes.Length + salt.Length];
            Buffer.BlockCopy(passwordBytes, 0, saltedPassword, 0, passwordBytes.Length);
            Buffer.BlockCopy(salt, 0, saltedPassword, passwordBytes.Length, salt.Length);
            return SHA256.HashData(saltedPassword);
        }
    }
}
