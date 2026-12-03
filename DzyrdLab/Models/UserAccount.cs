namespace DzyrdLab.Models
{
    public class UserAccount
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "teacher";
        public string About { get; set; } = string.Empty;
        public string Location { get; set; } = "Владикавказ";
        public int SinceYear { get; set; } = DateTime.Now.Year;

        public string Initials
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Name)) return "ПЛ";
                var parts = Name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2)
                    return $"{char.ToUpper(parts[0][0])}{char.ToUpper(parts[1][0])}";
                return parts[0].Length >= 2 ? parts[0][..2].ToUpper() : parts[0].ToUpper();
            }
        }

        public string RoleDisplayName => Role switch
        {
            "teacher" => "Учитель осетинского языка",
            "primary" => "Учитель начальных классов",
            "educator" => "Воспитатель детского сада",
            "methodist" => "Методист / рецензент",
            "parent" => "Родитель",
            "student" => "Студент",
            _ => "Педагог"
        };
    }
}