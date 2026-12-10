namespace WorkSync.Models
{
    public class UserAccount
    {
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "Employee";
    }
}