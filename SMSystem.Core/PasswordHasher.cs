// PasswordHasher.cs
using System;
using System.Security.Cryptography;
using System.Text;

namespace SMSystem.Core
{
    public class PasswordHasher
    {
        private const int SaltSize = 16; // 128 bits

        public string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty");

            // Generate salt
            byte[] salt = GenerateSalt();

            // Combine password + salt and hash
            byte[] hash = ComputeSHA256Hash(password, salt);

            // Combine salt + hash for storage
            byte[] combinedBytes = new byte[SaltSize + hash.Length];
            Array.Copy(salt, 0, combinedBytes, 0, SaltSize);
            Array.Copy(hash, 0, combinedBytes, SaltSize, hash.Length);

            return Convert.ToBase64String(combinedBytes);
        }

        public bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedHash))
                return false;

            try
            {
                // Extract bytes from stored hash
                byte[] combinedBytes = Convert.FromBase64String(storedHash);

                // Extract salt (first 16 bytes)
                byte[] salt = new byte[SaltSize];
                Array.Copy(combinedBytes, 0, salt, 0, SaltSize);

                // Extract original hash (remaining bytes)
                byte[] originalHash = new byte[combinedBytes.Length - SaltSize];
                Array.Copy(combinedBytes, SaltSize, originalHash, 0, originalHash.Length);

                // Compute hash of provided password with the same salt
                byte[] computedHash = ComputeSHA256Hash(password, salt);

                // Compare hashes
                return CompareByteArrays(originalHash, computedHash);
            }
            catch
            {
                return false;
            }
        }

        private byte[] GenerateSalt()
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        private byte[] ComputeSHA256Hash(string password, byte[] salt)
        {
            // Convert password to bytes
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

            // Combine password + salt
            byte[] combinedBytes = new byte[passwordBytes.Length + salt.Length];
            Array.Copy(passwordBytes, 0, combinedBytes, 0, passwordBytes.Length);
            Array.Copy(salt, 0, combinedBytes, passwordBytes.Length, salt.Length);

            // Compute SHA-256 hash
            using (var sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(combinedBytes);
            }
        }

        private bool CompareByteArrays(byte[] array1, byte[] array2)
        {
            if (array1.Length != array2.Length)
                return false;

            for (int i = 0; i < array1.Length; i++)
            {
                if (array1[i] != array2[i])
                    return false;
            }
            return true;
        }
    }
}