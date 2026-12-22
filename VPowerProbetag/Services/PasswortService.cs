using Microsoft.AspNetCore.Identity;
using VPowerProbetag.EntityFramework.Entities;

namespace VPowerProbetag.Services
{
    public class PasswortService
    {
        private readonly PasswordHasher<User> _hasher = new();

        public string Hash(User user, string passwort)
        {
            return _hasher.HashPassword(user, passwort);
        }

        public bool Check(User user, string input)
        {
            return _hasher.VerifyHashedPassword(user, user.PasswordHash, input)
                != PasswordVerificationResult.Failed;
        }
    }
}
