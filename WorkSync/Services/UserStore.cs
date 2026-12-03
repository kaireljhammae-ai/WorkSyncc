using System.Collections.Concurrent;
using Microsoft.AspNetCore.Identity;
using WorkSync.Models;

namespace WorkSync.Services
{
    public class UserStore
    {
        private readonly ConcurrentDictionary<string, UserAccount> users =
            new(StringComparer.OrdinalIgnoreCase);

        private readonly PasswordHasher<UserAccount> hasher = new();

        public UserStore()
        {
            var manager = new UserAccount
            {
                FullName = "System Manager",
                Email = "manager@worksync.com",
                Role = "Manager"
            };

            manager.PasswordHash =
                hasher.HashPassword(manager, "Manager123!");

            users.TryAdd(manager.Email, manager);
        }

        public bool Register(string fullName, string email, string password)
        {
            var account = new UserAccount
            {
                FullName = fullName,
                Email = email,
                Role = "Employee"
            };

            account.PasswordHash =
                hasher.HashPassword(account, password);

            return users.TryAdd(email, account);
        }

        public UserAccount? Login(string email, string password, string role)
        {
            if (!users.TryGetValue(email, out var account))
                return null;

            if (!string.Equals(account.Role, role,
                StringComparison.OrdinalIgnoreCase))
                return null;

            var result = hasher.VerifyHashedPassword(
                account, account.PasswordHash, password);

            return result == PasswordVerificationResult.Failed
                ? null
                : account;
        }
    }
}