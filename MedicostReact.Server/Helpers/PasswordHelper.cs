using System.Security.Cryptography;
using System.Text;

namespace MedicostReact.Server.Helpers
{
    public class PasswordHelper
    {
        private readonly string _pepper;

        public PasswordHelper(IConfiguration configuration)
        {
            _pepper = configuration["Security:Pepper"]
                ?? throw new InvalidOperationException("Security:Pepper missing.");
        }

        public string GenerateSalt()
        {
            var saltBytes = new byte[32];
            RandomNumberGenerator.Fill(saltBytes);
            return Convert.ToBase64String(saltBytes);
        }

        public string HashPassword(string password, string salt)
        {
            var saltBytes = Convert.FromBase64String(salt);
            var passwordBytes = Encoding.UTF8.GetBytes(password + _pepper);

            using var pbkdf2 = new Rfc2898DeriveBytes(
                passwordBytes,
                saltBytes,
                iterations: 100_000,
                HashAlgorithmName.SHA256
            );

            return Convert.ToBase64String(pbkdf2.GetBytes(32));
        }

        // ✅ Naya method — timing attack safe
        public bool VerifyPassword(string inputPassword, string storedHash, string storedSalt)
        {
            var inputHash = HashPassword(inputPassword, storedSalt);
            return CryptographicOperations.FixedTimeEquals(
                Convert.FromBase64String(inputHash),
                Convert.FromBase64String(storedHash)
            );
        }
    }
}