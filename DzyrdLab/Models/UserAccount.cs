namespace DzyrdLab.Models
{
    public class UserAccount
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "teacher";
        public string About { get; set; } = "";
    }
}