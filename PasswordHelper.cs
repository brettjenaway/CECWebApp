using System.Security.Cryptography;
using System.Text;

namespace CECWebApp.API.Helpers
{
    public static class PasswordHelper
    {
        public static (byte[] Salt, string HashedPassword) HashPassword(string password, byte[] salt = null)
        {
            // create salt if not provided
            if (salt == null)
            {
                salt = GenerateSalt();
            }

            // create hashed password to be stored in CECWebApp database
            var passwordSaltCombo = Encoding.UTF8.GetBytes(password).Concat(salt).ToArray();
            using var sha256 = SHA256.Create();
            var hashedPasswordBytes = sha256.ComputeHash(passwordSaltCombo);
            var hashedPassword = BitConverter.ToString(hashedPasswordBytes).Replace("-", "").ToLower();

            return (salt, hashedPassword);
        }

        // create unique hash by using random number generator
        public static byte[] GenerateSalt(int saltSize = 16)
        {
            using var rng = RandomNumberGenerator.Create();
            var salt = new byte[saltSize];
            rng.GetBytes(salt);

            return salt;
        }
    }
}
