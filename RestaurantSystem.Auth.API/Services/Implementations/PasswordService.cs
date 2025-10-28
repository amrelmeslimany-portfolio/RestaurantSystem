using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace RestaurantSystem.Auth.API.Services
{
    public class PasswordService : IPasswordService
    {
        private const int SaltSize = 16; // 128 bits
        private const int KeySize = 64;  // 512 bits
        private const int Iterations = 100_000; // Strong iteration count

        public string HashPassword(string password)
        {
            // Generate a 128-bit salt using a cryptographically strong random sequence of nonzero values.
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            // Derive a 256-bit subkey (use HMACSHA256 with 100,000 iterations)
            byte[] subkey = KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: Iterations,
                numBytesRequested: KeySize);

            // Combine salt + subkey into a single string
            var outputBytes = new byte[1 + salt.Length + subkey.Length];
            outputBytes[0] = 0x01; // version
            Buffer.BlockCopy(salt, 0, outputBytes, 1, salt.Length);
            Buffer.BlockCopy(subkey, 0, outputBytes, 1 + salt.Length, subkey.Length);

            return Convert.ToBase64String(outputBytes);
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            var decodedHashedPassword = Convert.FromBase64String(hashedPassword);

            if (decodedHashedPassword[0] != 0x01)
            {
                throw new InvalidOperationException("Unsupported hash version");
            }

            var salt = new byte[SaltSize];
            Buffer.BlockCopy(decodedHashedPassword, 1, salt, 0, salt.Length);
            var storedSubkey = new byte[KeySize];
            Buffer.BlockCopy(decodedHashedPassword, 1 + salt.Length, storedSubkey, 0, storedSubkey.Length);

            // Hash the incoming password
            var generatedSubkey = KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: Iterations,
                numBytesRequested: KeySize);

            return CryptographicOperations.FixedTimeEquals(generatedSubkey, storedSubkey);
        }
    }
}