using System;
using System.Security.Cryptography;

namespace AgroManagerERP.Helpers
{
    /// <summary>
    /// Хешування паролів PBKDF2 (HMAC-SHA256) з випадковою сіллю.
    /// Формат у базі: PBKDF2$ітерації$сіль(Base64)$хеш(Base64)
    /// </summary>
    public static class PasswordHasher
    {
        private const int Iterations = 120000;

        public static string CreateHash(string password)
        {
            byte[] salt = new byte[16];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }
            byte[] hash = Derive(password, salt, Iterations);
            return "PBKDF2$" + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        public static bool Check(string password, string stored)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(stored))
                return false;

            string[] parts = stored.Split('$');
            int iterations;
            if (parts.Length != 4 || parts[0] != "PBKDF2" || !int.TryParse(parts[1], out iterations))
                return false;

            try
            {
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);
                byte[] actual = Derive(password, salt, iterations);

                // Порівняння за сталий час
                int difference = expected.Length ^ actual.Length;
                for (int i = 0; i < Math.Min(expected.Length, actual.Length); i++)
                    difference |= expected[i] ^ actual[i];
                return difference == 0;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static byte[] Derive(string password, byte[] salt, int iterations)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(32);
            }
        }
    }
}
