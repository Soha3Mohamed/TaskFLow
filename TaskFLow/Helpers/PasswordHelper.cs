using Microsoft.AspNetCore.Identity;

namespace TaskFLow.Helpers
{
    //the algorithm used here is PBKDF2 which adds random value called salt to the password before hashing it which makes it more secure
    //also it stores the salt with the hashed password in the database so that it uses the same salt when user enters inputPassword
    // and wants to compare it with the hashed password

    public static class PasswordHelper
    {
        private static PasswordHasher<string> _hasher = new();

        public static string Hash(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return "Password cannot be null or empty";
            }
            return _hasher.HashPassword(null, password);
        }

        public static bool VerifyPassword(string hashedPassword, string inputPassword)
        {
            if (string.IsNullOrEmpty(hashedPassword) || string.IsNullOrEmpty(hashedPassword))
            {
                return false;
            }
            var result = _hasher.VerifyHashedPassword(null, hashedPassword, inputPassword);
            return result == PasswordVerificationResult.Success;
        }
    }
}
